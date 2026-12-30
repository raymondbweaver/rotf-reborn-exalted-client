using System.Runtime.InteropServices;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// The Modern interface as one list of quads: letters, icons, panels and pictures in the order they were drawn, sent to the graphics card in one buffer when
    /// the interface is done (GameApp.OnGUI) and drawn with one shader. A new draw begins only where another picture is needed.
    /// </summary>
    internal static class UiBatch
    {
        [StructLayout(LayoutKind.Sequential)] private struct Vertex { public Vector3 At; public Color32 Color; public Vector4 A, B, C, D; }
        private struct Part { public int From; public Texture Picture; }
        private const int Most = 16384;
        private static Vertex[] list = new Vertex[4096]; private static int count; private static readonly System.Collections.Generic.List<Part> parts = new System.Collections.Generic.List<Part>();
        private static readonly GraphicsBuffer[] buffers = new GraphicsBuffer[6]; private static int turn; private static Material material;
        private static readonly int picId = Shader.PropertyToID("_Pic"), clockId = Shader.PropertyToID("_Clock"), glassId = Shader.PropertyToID("_Glass"), glassOnId = Shader.PropertyToID("_GlassOn"), iconsId = Shader.PropertyToID("_Icons"), artId = Shader.PropertyToID("_Art"), cornersId = Shader.PropertyToID("_Corners"), firstId = Shader.PropertyToID("_First"), itemsId = Shader.PropertyToID("_Items");
        internal static readonly int[] PageIds = { Shader.PropertyToID("_P0"), Shader.PropertyToID("_P1"), Shader.PropertyToID("_P2"), Shader.PropertyToID("_P3"), Shader.PropertyToID("_P4"), Shader.PropertyToID("_P5"), Shader.PropertyToID("_P6"), Shader.PropertyToID("_P7") };
        /// <summary>Of the last whole picture, for -stats.</summary>
        public static int Quads, Draws;

        public static float Pack(uint rgb) => rgb & 0xFFFFFF;

        /// <summary>
        /// One quad in screen pixels. a.xy runs from (ax0, ay0) to (ax1, ay1) and c.xy from uv.min to uv.max when moving is set; the clip cuts both. Everything else is the same at all corners.
        /// </summary>
        public static void Add(float x0, float y0, float x1, float y1, Color color, float ax0, float ay0, float ax1, float ay1, float az, float aw, Vector4 b, Vector4 c, Vector4 d, Rect moving = default)
        {
            var clip = Ui.PixelClip; float w = x1 - x0, h = y1 - y0; if (w <= 0 || h <= 0 || color.a <= 0) return;
            float l = Mathf.Max(0, clip.xMin - x0) / w, t = Mathf.Max(0, clip.yMin - y0) / h, r = 1 - Mathf.Max(0, x1 - clip.xMax) / w, u = 1 - Mathf.Max(0, y1 - clip.yMax) / h; if (l >= r || t >= u) return;
            if (parts.Count == 0) parts.Add(new Part());
            if (count + 4 > list.Length) { if (count >= Most * 4) { Flush(); parts.Add(new Part()); } else System.Array.Resize(ref list, list.Length * 2); }
            bool uv = moving.width != 0; Color32 ink = color; var v = new Vertex { Color = ink, B = b, C = c, D = d }; v.A.z = az; v.A.w = aw;
            for (int i = 0; i < 4; i++)
            {
                float fx = i == 0 || i == 3 ? l : r, fy = i < 2 ? t : u; v.At.x = x0 + w * fx; v.At.y = y0 + h * fy; v.A.x = ax0 + (ax1 - ax0) * fx; v.A.y = ay0 + (ay1 - ay0) * fy;
                if (uv) { v.C.x = moving.x + moving.width * fx; v.C.y = moving.y + moving.height * fy; }
                list[count++] = v;
            }
        }

        /// <summary>The picture the next quads show. Quads without one go on in the same draw.</summary>
        public static void Picture(Texture t)
        {
            if (parts.Count == 0) { parts.Add(new Part { Picture = t }); return; }
            var last = parts[parts.Count - 1]; if (last.Picture == t) return;
            if (last.Picture == null) { last.Picture = t; parts[parts.Count - 1] = last; return; }
            parts.Add(new Part { From = count, Picture = t });
        }

        /// <summary>The buffers go with the game.</summary>
        public static void Dispose() { IconStore.Quit(); for (int i = 0; i < buffers.Length; i++) { buffers[i]?.Dispose(); buffers[i] = null; } }

        public static void Flush()
        {
            if (count == 0) { parts.Clear(); return; }
            if (material == null) material = new Material(Resources.Load<Shader>("UiModern")) { hideFlags = HideFlags.HideAndDontSave };
            UiAtlas.Bind(material); material.SetTexture(iconsId, UiIcons.Atlas != null ? UiIcons.Atlas : (Texture)Texture2D.blackTexture); material.SetFloat(clockId, Time.unscaledTime % 1000);
            material.SetTexture(itemsId, IconStore.Atlas != null ? IconStore.Atlas : Texture2D.blackTexture); if (Ui.ArtSheet != null) material.SetTexture(artId, Ui.ArtSheet); var glass = UiGlass.Blurred; material.SetTexture(glassId, glass != null ? glass : (Texture)Texture2D.blackTexture); material.SetFloat(glassOnId, glass != null ? 1 : 0);
            ref var buffer = ref buffers[turn = (turn + 1) % buffers.Length]; // several, so that none is written while the card still reads it
            if (buffer == null || buffer.count < count) { buffer?.Dispose(); buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.Max(4096, Mathf.NextPowerOfTwo(count)), Marshal.SizeOf<Vertex>()); }
            buffer.SetData(list, 0, 0, count); material.SetBuffer(cornersId, buffer);
            GL.PushMatrix(); GL.LoadPixelMatrix(0, UnityEngine.Screen.width, UnityEngine.Screen.height, 0);
            for (int i = 0; i < parts.Count; i++)
            {
                int from = parts[i].From, n = (i + 1 < parts.Count ? parts[i + 1].From : count) - from; if (n == 0) continue;
                material.SetTexture(picId, parts[i].Picture != null ? parts[i].Picture : Texture2D.whiteTexture); material.SetInteger(firstId, from); material.SetPass(0); Graphics.DrawProceduralNow(MeshTopology.Triangles, n / 4 * 6);
            }
            GL.PopMatrix(); Quads = count / 4; Draws = parts.Count; count = 0; parts.Clear();
        }
    }
}
