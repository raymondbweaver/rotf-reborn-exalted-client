using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RotfReborn.Data
{
    /// <summary>
    /// A check for people: "-contactsheet out.png [list.txt]" shows what the data part gives (classes in every direction and action, and the
    /// objects, players and tiles of the list, which tests/Data.Tests writes from a capture), saves the window as out.png and quits.
    /// Asleep without that argument.
    /// </summary>
    [GameSystem(990)]
    public sealed class ContactSheet : GameSystem
    {
        private string file, listFile; private int frames; private readonly List<(string kind, int[] n, string label)> list = new List<(string, int[], string)>();

        public override void Start()
        {
            var a = Environment.GetCommandLineArgs(); int at = Array.IndexOf(a, "-contactsheet"); if (at < 0 || at + 1 >= a.Length) return;
            file = a[at + 1]; listFile = at + 2 < a.Length && !a[at + 2].StartsWith("-") ? a[at + 2] : null;
            if (listFile == null) return;
            foreach (string line in File.ReadAllLines(listFile))
            {
                var p = line.Split('\t'); if (p.Length < 2) continue;
                list.Add((p[0], Array.ConvertAll(p[1].Split(' '), int.Parse), p.Length > 2 ? p[2] : ""));
            }
        }

        public override void Tick(int now, int dt)
        {
            if (file == null || !Ctx.Get<IGameData>().Ready) return;
            frames++;
            if (frames == 1) CheckAll();
            if (frames == 5) ScreenCapture.CaptureScreenshot(file);
            if (frames == 30) Application.Quit();
        }

        // Every object, model and a dye of every kind through the real textures
        private void CheckAll()
        {
            var data = Ctx.Get<IGameData>(); var art = Ctx.Get<ISprites>(); var clock = System.Diagnostics.Stopwatch.StartNew(); int none = 0, models = 0, dyes = 0;
            foreach (var d in data.Objects) if ((d.Texture.Sheet != null || d.Texture.Random != null) && !art.Of(d).Valid) none++;
            foreach (var d in data.Objects) { var s = art.Of(d); if (s.Valid && (!s.Texture.isReadable || s.Mask != null && !s.Mask.isReadable)) { Debug.LogError("Contact sheet: " + s.Texture.name + " is not readable"); break; } }
            foreach (string m in DataFiles.Models.Keys) if (art.Model(m) != null && art.Model(m).vertexCount > 0) models++;
            long looked = clock.ElapsedMilliseconds;
            var body = art.Character("players", 0, 0, CharAction.Attack, 0.9f, out _);
            for (int tex = 0; tex < 4000; tex++) if (art.Dye(body, 0x01000000 | tex * 4001, 0x04000000 | tex % 16).Width == body.Width) dyes++; // more than all pages hold
            Debug.Log($"Contact sheet: {none} objects without their picture, {models}/{DataFiles.Models.Count} models, {looked} ms; {dyes} dyes in {clock.ElapsedMilliseconds - looked} ms; memory {GC.GetTotalMemory(false) >> 20} MB");
        }

        private static void Draw(SpriteRef s, float x, float y, float size)
        {
            if (!s.Valid) { GUI.Label(new Rect(x, y, 30, 20), "?"); return; }
            // height decides the size, as a wide attack frame is only wider
            float h = size, w = size * s.Width / s.Height; GUI.DrawTextureWithTexCoords(new Rect(x + (size - w) / 2, y, w, h), s.Texture, s.Uv);
        }

        public override void DrawUi()
        {
            if (file == null || Event.current.type != EventType.Repaint) return;
            var data = Ctx.Get<IGameData>(); var art = Ctx.Get<ISprites>();
            GUI.color = new Color(0.35f, 0.4f, 0.35f); GUI.DrawTexture(new Rect(0, 0, StageUi.Width, 600), Texture2D.whiteTexture); GUI.color = Color.white;
            var style = new GUIStyle(GUI.skin.label) { fontSize = 6, alignment = TextAnchor.UpperCenter, wordWrap = false, clipping = TextClipping.Overflow };
            float y = 2, x;
            for (int c = 0; c < 6; c++, y += 22)
            {
                var d = data.Classes[c]; x = 4;
                foreach (float angle in new[] { 0.1f, Mathf.PI, Mathf.PI / 2, -Mathf.PI / 2 })
                    foreach (var (action, phase) in new[] { (CharAction.Stand, 0f), (CharAction.Walk, 0f), (CharAction.Walk, 0.6f), (CharAction.Attack, 0f), (CharAction.Attack, 0.6f) })
                    {
                        // plain for the first three classes, then dyed: a colour and a cloth
                        Draw(c < 3 ? art.Character(d.Sheet, d.SheetIndex, angle, action, phase, out _) : art.Character(d.Sheet, d.SheetIndex, angle, action, phase, 0x01C02020, 0x0A000000 | c), x + (action == CharAction.Attack && phase > 0 ? 10 : 0), y, 20);
                        x += action == CharAction.Attack && phase > 0 ? 46 : 24;
                    }
            }
            x = 4; string last = null;
            foreach (var (kind, n, label) in list)
            {
                float size = kind == "tile" ? 22 : 26;
                if (kind != last && last != null || x + size > StageUi.Width) { x = 4; y += last == "player" || last == "item" && kind != "item" ? 38 : 30; }
                last = kind; if (y > 590) break;
                if (kind == "player")
                {
                    var look = (n[1] > 0 ? data.Object(n[1]) : data.Object(n[0]))?.Texture;
                    if (look != null) Draw(art.Character(look.Sheet, look.Index, 0, CharAction.Stand, 0, n[2], n[3]), x, y, size);
                    GUI.Label(new Rect(x - 4, y + 25, size + 8, 12), label, style); x += 36;
                }
                else { Draw(kind == "tile" ? art.Of(data.Ground(n[0])?.Texture, 0) : art.Of(data.Object(n[0])), x, y, size); x += size + 3; }
            }
        }
    }
}
