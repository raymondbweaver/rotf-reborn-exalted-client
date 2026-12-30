using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.WorldView
{
    /// <summary>Development: "-clip folder start seconds fps" writes what is on the screen as numbered JPEGs, start seconds after we stand in a world, then quits. Nothing waits for it: the pictures are read back and packed on the side.</summary>
    public sealed class ClipRecorder : MonoBehaviour
    {
        private string folder; private float start, length, rate, began = -1; private int next, open, wide = 1280; private RenderTexture small; private bool done, th;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-clip"); if (i < 0 || i + 4 >= a.Length || Array.IndexOf(a, "-replay") < 0) return; var go = new GameObject("Clip"); DontDestroyOnLoad(go); var r = go.AddComponent<ClipRecorder>(); var c = System.Globalization.CultureInfo.InvariantCulture;
            r.folder = a[i + 1]; r.start = float.Parse(a[i + 2], c); r.length = float.Parse(a[i + 3], c); r.rate = float.Parse(a[i + 4], c); Directory.CreateDirectory(r.folder); r.StartCoroutine(r.Run());
        }

        // for the theatre: it says itself when the clip begins and how wide it is, and ends the game when ThBusy is over
        private static ClipRecorder thLast; internal static bool ThBusy => thLast != null && !thLast.done;
        internal static void ThRoll(string folder, float seconds, float fps, int width) { var go = new GameObject("Clip"); DontDestroyOnLoad(go); var r = thLast = go.AddComponent<ClipRecorder>(); r.th = true; r.folder = folder; r.length = seconds; r.rate = fps; r.wide = width; r.began = Time.realtimeSinceStartup; Directory.CreateDirectory(folder); r.StartCoroutine(r.Run()); }

        /// <summary>The clip ends earlier than was said at first.</summary>
        internal static void ThCut(float seconds) { if (thLast != null) thLast.length = Mathf.Min(thLast.length, seconds); }
        /// <summary>A still as PNG, from the same shot of the screen as the clip: two captures in one frame turn one of them upside down.</summary>
        internal static void ThStill(string file) { if (thLast == null || thLast.done) ScreenCapture.CaptureScreenshot(file); else thLast.thStills.Enqueue(file); }
        private readonly System.Collections.Generic.Queue<string> thStills = new System.Collections.Generic.Queue<string>();

        /// <summary>Set by ReplayGhost when our character stands there.</summary>
        public static bool Here;
        private IEnumerator Run()
        {
            var end = new WaitForEndOfFrame(); while (true)
            {
                yield return end; if (!Here && !th) continue; if (began < 0) began = Time.realtimeSinceStartup; float t = Time.realtimeSinceStartup - began - start; if (t < 0) continue;
                if (t >= length) { if (open == 0 && !done) { done = true; Debug.Log("clip: " + next + " pictures"); if (!th) Application.Quit(); } continue; } bool due = t * rate >= next; if (!due && thStills.Count == 0) continue; string still = thStills.Count > 0 ? thStills.Dequeue() : null;
                int w = UnityEngine.Screen.width, h = UnityEngine.Screen.height, sw = wide, sh = h * wide / w / 2 * 2; if (small == null) small = new RenderTexture(sw, sh, 0, RenderTextureFormat.ARGB32);
                var full = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32); ScreenCapture.CaptureScreenshotIntoRenderTexture(full); Graphics.Blit(full, small, new Vector2(1, -1), new Vector2(0, 1)); RenderTexture.ReleaseTemporary(full); if (due) next = (int)(t * rate) + 1; int n = next; open++;
                AsyncGPUReadback.Request(small, 0, TextureFormat.RGBA32, q => { if (q.hasError) { open--; return; } var px = q.GetData<byte>().ToArray(); string file = Path.Combine(folder, "f" + n.ToString("0000") + ".jpg"); Task.Run(() => { try { if (still != null) File.WriteAllBytes(still, ImageConversion.EncodeArrayToPNG(px, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, (uint)sw, (uint)sh)); if (due) File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(px, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, (uint)sw, (uint)sh, 0, 88)); } catch (Exception e) { Debug.LogException(e); } finally { System.Threading.Interlocked.Decrement(ref open); } }); });
            }
        }
    }
}
