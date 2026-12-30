using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace RotfReborn.Protocol
{
    /// <summary>
    /// One TCP connection to a world server. Frames are [int32 length including itself][byte id][payload], unencrypted.
    /// Reading happens on its own thread; the game takes packets with TryReceive on the main thread, in order.
    /// </summary>
    public sealed class GameConnection : IDisposable
    {
        private const int MaxFrame = 16 * 1024 * 1024;
        private readonly ConcurrentQueue<InPacket> received = new ConcurrentQueue<InPacket>();
        private readonly BlockingCollection<byte[]> outgoing = new BlockingCollection<byte[]>();
        private readonly WireWriter body = new WireWriter();
        private TcpClient tcp;
        private volatile bool connected, closed;
        private volatile string closeReason;

        public bool Connected => connected && !closed;
        public bool Closed => closed;
        /// <summary>Why it closed, or null while open or when we closed it.</summary>
        public string CloseReason => closeReason;
        /// <summary>A packet that could not be read or is not known. Raised on the reader thread.</summary>
        public event Action<byte, Exception> Unreadable;

        public void Connect(string host, int port, int timeoutMs = 10000)
        {
            if (tcp != null) throw new InvalidOperationException("Already used");
            tcp = new TcpClient { NoDelay = true };
            new Thread(() => Run(host, port, timeoutMs)) { IsBackground = true, Name = "Game reader" }.Start();
        }

        public bool TryReceive(out InPacket packet) => received.TryDequeue(out packet);

        /// <summary>Main thread only. May be called before the connection is up: it is sent once it is.</summary>
        public void Send(OutPacket packet)
        {
            if (closed) return;
            body.Clear(); body.I32(0); body.U8((byte)packet.Id); packet.Write(body);
            byte[] frame = body.ToArray();
            int n = frame.Length;
            frame[0] = (byte)(n >> 24); frame[1] = (byte)(n >> 16); frame[2] = (byte)(n >> 8); frame[3] = (byte)n;
            try { outgoing.Add(frame); } catch (InvalidOperationException) { /* closed meanwhile */ }
        }

        public void Dispose() => Close(null);

        private void Close(string reason)
        {
            if (closed) return;
            closeReason = reason; closed = true;
            outgoing.CompleteAdding();
            try { tcp?.Close(); } catch (SocketException) { }
        }

        private void Run(string host, int port, int timeoutMs)
        {
            try
            {
                if (!tcp.ConnectAsync(host, port).Wait(timeoutMs)) { Close("The server did not answer"); return; }
                connected = true;
                NetworkStream stream = tcp.GetStream();
                new Thread(() => Write(stream)) { IsBackground = true, Name = "Game writer" }.Start();
                var head = new byte[4];
                while (!closed)
                {
                    Fill(stream, head, 4);
                    int length = head[0] << 24 | head[1] << 16 | head[2] << 8 | head[3];
                    if (length < 5 || length > MaxFrame) throw new InvalidDataException("Bad frame length " + length);
                    var frame = new byte[length - 4];
                    Fill(stream, frame, frame.Length);
                    InPacket p = Decode(frame);
                    if (p != null) received.Enqueue(p);
                }
            }
            catch (Exception e) when (e is IOException || e is SocketException || e is ObjectDisposedException || e is InvalidDataException || e is AggregateException)
            {
                Close((e.GetBaseException() ?? e).Message);
            }
        }

        private InPacket Decode(byte[] frame)
        {
            InPacket p = PacketFactory.Incoming(frame[0]);
            try
            {
                if (p == null) throw new InvalidDataException("Unknown packet");
                p.Read(new WireReader(frame, 1, frame.Length - 1));
                return p;
            }
            catch (Exception e) when (e is IOException || e is InvalidDataException || e is OverflowException)
            {
                // As the AIR client: a bad packet is logged and skipped, the stream goes on.
                Unreadable?.Invoke(frame[0], e);
                return null;
            }
        }

        private void Write(NetworkStream stream)
        {
            try { foreach (byte[] f in outgoing.GetConsumingEnumerable()) stream.Write(f, 0, f.Length); }
            catch (Exception e) when (e is IOException || e is ObjectDisposedException) { Close(e.Message); }
        }

        private static void Fill(Stream s, byte[] b, int n)
        {
            for (int at = 0; at < n;)
            {
                int got = s.Read(b, at, n - at);
                if (got == 0) throw new IOException("The server closed the connection");
                at += got;
            }
        }
    }
}
