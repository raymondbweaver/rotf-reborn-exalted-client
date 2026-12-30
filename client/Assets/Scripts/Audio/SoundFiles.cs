using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace RotfReborn.Audio
{
    /// <summary>
    /// The AIR client's sound files: GET {app engine}/sfx/{name}.mp3 and /music/{name}.mp3, each once, then from the disk
    /// (persistentDataPath/sounds). "-sounds url" or "-sounds folder;folder" on the command line takes them from elsewhere: a test folder may hold the files flat.
    /// </summary>
    public sealed class SoundFiles
    {
        private readonly Func<string> baseUrl; private readonly string cache, other;
        private readonly List<Action> running = new List<Action>(); // polled each frame; no coroutine host needed

        public SoundFiles(Func<string> baseUrl)
        {
            this.baseUrl = baseUrl; cache = Path.Combine(Application.persistentDataPath, "sounds");
            string[] args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-sounds"); if (i >= 0 && i + 1 < args.Length) other = args[i + 1];
        }

        public void Tick() { for (int i = running.Count - 1; i >= 0; i--) running[i](); }

        /// <summary>kind is "sfx" or "music". done(null) when there is no such file or no server; it is not asked for again this session.</summary>
        public void Load(string kind, string name, Action<AudioClip> done)
        {
            // A name comes from the server or the XML: it must stay a path below the kind's folder.
            if (string.IsNullOrEmpty(name) || name.Contains("..") || name.Contains(":") || name.Contains("\\") || name.IndexOfAny(Path.GetInvalidPathChars()) >= 0) { done(null); return; }
            string file = Path.Combine(cache, kind, name.TrimStart('/').Replace('/', Path.DirectorySeparatorChar) + ".mp3");
            if (other != null && !other.StartsWith("http"))
            {
                foreach (string dir in other.Split(';'))
                    foreach (string f in new[] { Path.Combine(dir, kind, name + ".mp3"), Path.Combine(dir, name + ".mp3"), Path.Combine(dir, Path.GetFileName(name) + ".mp3") })
                        if (File.Exists(f)) { Decode(f, done); return; }
                done(null); return;
            }
            if (File.Exists(file)) { Decode(file, done); return; }
            string root = other ?? baseUrl(); if (string.IsNullOrEmpty(root)) { done(null); return; }
            var get = UnityWebRequest.Get(root.TrimEnd('/') + "/" + kind + "/" + Uri.EscapeDataString(name).Replace("%2F", "/") + ".mp3");
            Run(get, ok =>
            {
                byte[] mp3 = ok ? get.downloadHandler.data : null; get.Dispose();
                if (mp3 == null || !IsMp3(mp3)) { done(null); return; }
                try { Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllBytes(file + ".part", mp3); if (File.Exists(file)) File.Delete(file); File.Move(file + ".part", file); }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Sound cache: " + e.Message); done(null); return; }
                Decode(file, done);
            });
        }

        /// <summary>An ID3 tag or an MPEG frame. The app engine answers a missing sound with a page, which must not be kept.</summary>
        private static bool IsMp3(byte[] b) => b.Length > 128 && (b[0] == 'I' && b[1] == 'D' && b[2] == '3' || b[0] == 0xff && (b[1] & 0xe0) == 0xe0);

        private void Decode(string file, Action<AudioClip> done)
        {
            var get = UnityWebRequestMultimedia.GetAudioClip(new Uri(file).AbsoluteUri, AudioType.MPEG);
            Run(get, ok => { AudioClip clip = null; if (ok) try { clip = DownloadHandlerAudioClip.GetContent(get); } catch (InvalidOperationException) { } get.Dispose(); if (clip != null) clip.name = Path.GetFileNameWithoutExtension(file); done(clip); });
        }

        private bool refused;
        private void Run(UnityWebRequest get, Action<bool> done)
        {
            // It throws when Unity refuses the address. Sounds are asked for in the middle of a shot, so that must only mean no sound.
            UnityWebRequestAsyncOperation op;
            try { op = get.SendWebRequest(); }
            catch (InvalidOperationException e) { if (!refused) Debug.LogWarning("Sounds: " + e.Message); refused = true; done(false); return; }
            Action poll = null;
            poll = () => { if (!op.isDone) return; running.Remove(poll); done(get.result == UnityWebRequest.Result.Success); };
            running.Add(poll);
        }
    }
}
