using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace RotfReborn.Session
{
    /// <summary>
    /// The remembered login: one file, encrypted by Windows (DPAPI) so that only this Windows user on this PC can read it.
    /// P/Invoke because Unity's Mono has no ProtectedData. Neither value may ever reach a log.
    /// </summary>
    public static class LoginStore
    {
        [StructLayout(LayoutKind.Sequential)] private struct Blob { public int Size; public IntPtr Data; }
        private const int NoUi = 1; // CRYPTPROTECT_UI_FORBIDDEN

        [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool CryptProtectData(ref Blob input, string description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob output);
        [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob output);
        [DllImport("kernel32.dll")] private static extern IntPtr LocalFree(IntPtr memory);

        public static void Save(string path, string email, string password)
        {
            byte[] plain;
            using (var m = new MemoryStream()) { using (var w = new BinaryWriter(m)) { w.Write((byte)1); w.Write(email); w.Write(password); } plain = m.ToArray(); }
            byte[] secret;
            try { secret = Protect(plain); } finally { Array.Clear(plain, 0, plain.Length); }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string part = path + ".new";
            File.WriteAllBytes(part, secret);
            if (File.Exists(path)) File.Delete(path);
            File.Move(part, path);
        }

        /// <summary>False when there is none, or when it is not ours to read (another user or PC, or a damaged file).</summary>
        public static bool TryLoad(string path, out string email, out string password)
        {
            email = password = null;
            byte[] plain = null;
            try
            {
                if (!File.Exists(path)) return false;
                plain = Unprotect(File.ReadAllBytes(path));
                using (var r = new BinaryReader(new MemoryStream(plain))) { if (r.ReadByte() != 1) return false; email = r.ReadString(); password = r.ReadString(); }
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is CryptographicException) { email = password = null; return false; }
            finally { if (plain != null) Array.Clear(plain, 0, plain.Length); }
        }

        public static void Delete(string path) { if (File.Exists(path)) File.Delete(path); }

        private static byte[] Protect(byte[] b) => Run(b, true);
        private static byte[] Unprotect(byte[] b) => Run(b, false);

        private static byte[] Run(byte[] bytes, bool protect)
        {
            var input = new Blob { Size = bytes.Length, Data = Marshal.AllocHGlobal(Math.Max(1, bytes.Length)) };
            Blob output = default;
            try
            {
                Marshal.Copy(bytes, 0, input.Data, bytes.Length);
                bool ok = protect ? CryptProtectData(ref input, "RotF Reborn login", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, NoUi, out output)
                                  : CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, NoUi, out output);
                if (!ok) throw new CryptographicException(new Win32Exception(Marshal.GetLastWin32Error()).Message);
                var result = new byte[output.Size];
                Marshal.Copy(output.Data, result, 0, result.Length);
                return result;
            }
            finally
            {
                Wipe(input); Marshal.FreeHGlobal(input.Data);
                if (output.Data != IntPtr.Zero) { Wipe(output); LocalFree(output.Data); }
            }
        }

        private static void Wipe(Blob b) { for (int i = 0; i < b.Size; i++) Marshal.WriteByte(b.Data, i, 0); }
    }
}
