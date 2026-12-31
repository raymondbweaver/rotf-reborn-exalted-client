using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using RotfReborn.Protocol;

// Replays the real AIR client's capture through our protocol code. Files come from _local (tools/export_frames.py, tools/unswf.py).
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }

    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : FindRoot();
        // the captures are logins of 2.7.0; what we ship must say the same version as the client.swf of today
        string swf = Path.Combine(root, "_local", "client.swf"), then = Path.Combine(root, "_local", "client-2.7.0.swf");
        var today = System.IO.File.ReadAllBytes(swf); var said = System.Text.RegularExpressions.Regex.Match(Encoding.Latin1.GetString(today), @"release:</font> (\d+\.\d+\.\d+)");
        Check("our version is client.swf's", said.Success && said.Groups[1].Value == Hello.Build, said.Groups[1].Value + ", ours " + Hello.Build); new ClientSignature(today);
        var sig = new ClientSignature(System.IO.File.Exists(then) ? System.IO.File.ReadAllBytes(then) : today);
        foreach (string frames in Directory.GetFiles(Path.Combine(root, "_local"), "*.frames")) { Console.WriteLine(Path.GetFileName(frames)); Replay(frames, sig); }
        Check("login cipher gives a 1024-bit block", Convert.FromBase64String(LoginCipher.Encrypt("test@example.com")).Length == 128);
        Loopback();
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static void Replay(string frames, ClientSignature sig)
    {
        int read = 0, left = 0, unknown = 0, moves = 0, movesOk = 0, batched = 0, sent = 0, sentOk = 0; uint seed = 0; var bad = new SortedDictionary<string, int>();
        var r = new BinaryReader(System.IO.File.OpenRead(frames));
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32()); var id = (PacketId)f[0];
            var w = new WireReader(f, 1, f.Length - 1);
            if (dir == 'S')
            {
                InPacket p = PacketFactory.Incoming(f[0]);
                if (p == null) { unknown++; bad["unknown " + f[0]] = 1; continue; }
                try { p.Read(w); read++; if (w.BytesAvailable != 0) { left++; bad.TryGetValue("left " + id, out int n); bad["left " + id] = n + 1; } }
                catch (Exception e) { left++; bad[$"{id}: {e.Message}"] = 1; }
                if (p is MapInfo m) seed = m.Seed;
                continue;
            }
            if (id == PacketId.Create) { int t = w.I16(), k = w.I16(); string s = w.Utf(); Check("Create signature", s == sig.For(seed)); Same(new Create { ClassType = t, SkinType = k, Signature = s }, f, ref sent, ref sentOk); }
            else if (id == PacketId.Load) { int c = w.I32(); string s = w.Utf(); Check("Load signature", s == sig.For(seed)); Same(new Load { CharId = c, Signature = s }, f, ref sent, ref sentOk); }
            else if (id == PacketId.Hello)
            {
                var h = new Hello { BuildVersion = w.Utf(), GameId = w.I32(), Guid = w.Utf(), Password = w.Utf(), Signature = w.Utf(), ClientSize = w.I32(), KeyTime = w.I32(), Key = w.Bytes(w.I16()), AllyShots = w.Bool(), OtherPlayerParticles = w.Bool(), MapJson = w.UtfBytes(w.I32()) };
                Check("Hello client size", h.ClientSize == sig.ClientSize, h.ClientSize.ToString()); Same(h, f, ref sent, ref sentOk);
            }
            else if (id == PacketId.Move)
            {
                moves++; var m = new Move { TickId = w.I32(), Time = w.I32(), NewPosition = WorldPos.Read(w) };
                for (int n = w.I16(); n > 0; n--) m.Records.Add(new MoveRecord { Time = w.I32(), X = w.F32(), Y = w.F32() });
                m.Batch = new BatchQueue(); bool known = true;
                for (int n = w.I16(); n > 0 && known; n--) { OutPacket q = ReadOut((PacketId)w.U8(), w); if (q == null) known = false; else { m.Batch.Enqueue(q); batched++; } }
                if (!known) { bad["batch id"] = 1; continue; }
                m.Input = w.U8(); m.CameraAngle = w.U8(); m.MouseX = w.U8(); m.MouseY = w.U8(); Same(m, f, ref moves, ref movesOk); moves--;
            }
            else { OutPacket q = ReadOut(id, w); if (q == null) bad["out " + id] = 1; else Same(q, f, ref sent, ref sentOk); }
        }
        Check("server packets read to their last byte", left == 0 && unknown == 0, $"{read} read; {string.Join(", ", bad.Select(b => b.Key + " x" + b.Value))}");
        Check("Move packets rebuilt byte for byte", moves == movesOk && moves > 0, $"{movesOk}/{moves}, {batched} batched packets");
        Check("other client packets rebuilt byte for byte", sent == sentOk, $"{sentOk}/{sent}");
    }

    static OutPacket ReadOut(PacketId id, WireReader w)
    {
        switch (id)
        {
            case PacketId.PlayerShoot: return new PlayerShoot { Time = w.I32(), BulletId = w.I32(), ContainerType = w.I32(), StartingPos = WorldPos.Read(w), Angle = w.F32(), CameraAngle = w.U8(), MouseX = w.U8(), MouseY = w.U8() };
            case PacketId.Pong: return new Pong { Serial = w.I32(), Time = w.I32() };
            case PacketId.UseItem: return new UseItem { Time = w.I32(), Slot = SlotObject.Read(w), UsePos = WorldPos.Read(w), UseType = w.U8(), Angle = w.F32() };
            case PacketId.UsePortal: return new UsePortal { ObjectId = w.I32() };
            case PacketId.InvSwap: return new InvSwap { Slot1 = SlotObject.Read(w), Slot2 = SlotObject.Read(w) };
            case PacketId.Buy: return new Buy { ObjectId = w.I32() };
            case PacketId.EditAccountList: return new EditAccountList { ListId = w.I32(), Add = w.Bool(), ObjectId = w.I32() };
            case PacketId.Teleport: return new Teleport { ObjectId = w.I32() };
            case PacketId.GotoAck: return new GotoAck { Time = w.I32() };
            case PacketId.SquareHit: return new SquareHit { Time = w.I32(), BulletId = w.I32(), ObjectId = w.I32() };
            case PacketId.OtherHit: return new OtherHit { Time = w.I32(), BulletId = w.I32(), ObjectId = w.I32(), TargetId = w.I32() };
            case PacketId.PlayerHit: return new PlayerHit { BulletId = w.I32(), ObjectId = w.I32() };
            case PacketId.EnemyHit: return new EnemyHit { Time = w.I32(), BulletId = w.I32(), TargetId = w.I32() };
            case PacketId.GroundDamage: return new GroundDamage { Time = w.I32(), Position = WorldPos.Read(w) };
            case PacketId.AoeAck: return new AoeAck { Time = w.I32(), Position = WorldPos.Read(w) };
            case PacketId.ShootAck: return new ShootAck { Time = w.I32() };
            case PacketId.MarketSearch: return new MarketSearch { ItemType = w.I32() };
            case PacketId.MarketMyOffers: return new MarketMyOffers();
            case PacketId.PotionStorageInteraction: return new PotionStorageInteraction { Type = w.U8(), Action = w.U8() };
            case PacketId.Reskin: return new Reskin { SkinId = w.I32(), PetId = w.I32() };
            case PacketId.SaveSelectedRunes: { var all = new int[w.BytesAvailable / 4]; for (int i = 0; i < all.Length; i++) all[i] = w.I32(); return new SaveSelectedRunes { CoreRuneIds = all, MiniRuneIds = new int[0] }; }
            case PacketId.UpdateAck: return new UpdateAck();
            case PacketId.Escape: return new Escape();
            default: return null;
        }
    }

    static void Same(OutPacket p, byte[] frame, ref int all, ref int ok)
    {
        var w = new WireWriter(); w.U8((byte)p.Id); p.Write(w); all++;
        if (w.ToArray().AsSpan().SequenceEqual(frame)) ok++;
    }

    // Our connection against a local socket: queued send before connect, framing both ways, split reads, an unknown id.
    static void Loopback()
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        using var c = new GameConnection(); int odd = 0; c.Unreadable += (id, e) => odd++;
        c.Send(new Pong { Serial = 7, Time = 9 }); c.Connect("127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port);
        using var s = l.AcceptTcpClient(); var st = s.GetStream(); var got = new byte[13]; st.ReadExactly(got);
        Check("loopback send", got.SequenceEqual(new byte[] { 0, 0, 0, 13, 22, 0, 0, 0, 7, 0, 0, 0, 9 }));
        foreach (byte b in new byte[] { 0, 0, 0, 5, 200, 0, 0, 0, 13, 21, 0, 0, 0, 3, 0, 0, 0, 4 }) { st.WriteByte(b); }
        InPacket p = null; for (int i = 0; i < 200 && !c.TryReceive(out p); i++) Thread.Sleep(10);
        Check("loopback receive", p is Ping g && g.Serial == 3 && g.RoundTripTime == 4 && odd == 1);
        s.Close(); for (int i = 0; i < 200 && !c.Closed; i++) Thread.Sleep(10); Check("loopback close seen", c.Closed && c.CloseReason != null); l.Stop();
    }

    static string FindRoot() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !Directory.Exists(Path.Combine(d.FullName, "_local"))) d = d.Parent; return d?.FullName ?? throw new Exception("No _local folder; pass the root"); }
}
