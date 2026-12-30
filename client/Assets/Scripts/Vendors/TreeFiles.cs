using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>
    /// Windows' own "Save as" and "Open" windows for MyTree.RotF (the AIR client's FileReference). They run on their own thread, for the game must go on
    /// answering the server; Poll hands the result over on the main thread.
    /// </summary>
    internal sealed class TreeFiles
    {
        private volatile bool done; private volatile bool busy; private byte[] loaded;

        public void Save(byte[] data) => Run(true, data);
        public void Load() => Run(false, null);
        /// <summary>True once, when a file was read.</summary>
        public bool Poll(out byte[] file) { file = null; if (!done) return false; done = false; file = loaded; loaded = null; return file != null; }

        private void Run(bool save, byte[] data)
        {
            if (busy) return; busy = true;
            var t = new Thread(() =>
            {
                try
                {
                    string path = Ask(save);
                    if (path != null) { if (save) System.IO.File.WriteAllBytes(path, data); else if (new FileInfo(path).Length <= 4096) loaded = System.IO.File.ReadAllBytes(path); }
                }
                catch (Exception e) { Debug.LogWarning("Skill tree file: " + e.Message); }
                finally { busy = false; done = true; }
            }) { IsBackground = true };
            t.SetApartmentState(ApartmentState.STA); t.Start();
        }

#if UNITY_STANDALONE_WIN
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct OpenFileName
        {
            public int Size; public IntPtr Owner, Instance; public string Filter, CustomFilter; public int MaxCustomFilter, FilterIndex; public IntPtr File; public int MaxFile; public IntPtr FileTitle; public int MaxFileTitle;
            public string InitialDir, Title; public int Flags; public short FileOffset, FileExtension; public string DefExt; public IntPtr CustData, Hook; public string TemplateName; public IntPtr Reserved; public int Reserved2, FlagsEx;
        }
        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)] private static extern bool GetOpenFileNameW(ref OpenFileName o);
        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)] private static extern bool GetSaveFileNameW(ref OpenFileName o);

        private static string Ask(bool save)
        {
            const int Max = 1024; IntPtr buffer = Marshal.AllocHGlobal(Max * 2);
            try
            {
                var name = new char[Max]; if (save) "MyTree.RotF".CopyTo(0, name, 0, 11); Marshal.Copy(name, 0, buffer, Max);
                var o = new OpenFileName { Size = Marshal.SizeOf<OpenFileName>(), Filter = "ROT Files\0*.rotf\0", FilterIndex = 1, File = buffer, MaxFile = Max, DefExt = "RotF" };
                o.Flags = 0x8 | (save ? 0x2 : 0x1800); // keep the working folder; ask before overwriting; the file must exist
                return (save ? GetSaveFileNameW(ref o) : GetOpenFileNameW(ref o)) ? Marshal.PtrToStringUni(buffer) : null;
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }
#else
        private static string Ask(bool save) => null;
#endif
    }
}
