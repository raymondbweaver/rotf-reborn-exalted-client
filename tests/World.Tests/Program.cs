using System;
using RotfReborn.WorldView;
using UnityEngine;

// Checks the world part's maths against numbers worked out from docs/air (map/Camera, partyoverlay/GameObjectArrow, util/redrawers).
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static bool Near(float a, float b, float by = 0.001f) => Math.Abs(a - b) <= by;
    static bool Near(Vector2 a, float x, float y, float by = 0.001f) => Near(a.x, x, by) && Near(a.y, y, by);

    static int Main()
    {
        Camera(); Tilted(); Arrows(); Filters(); Shapes();
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    /// <summary>Exalted's cameras: what is under the cursor is where a shot goes, from above and in first person, whatever the angle, zoom and window.</summary>
    static void Tilted()
    {
        var r = new System.Random(5); double worst = 0, off = 0, aim = 0; int seen = 0;
        for (int n = 0; n < 20000; n++)
        {
            var c = new WorldCamera(); double x = 300 + r.NextDouble() * 900, y = 300 + r.NextDouble() * 900; float angle = (float)(r.NextDouble() * 6.3), ppu = 0.6f + (float)r.NextDouble() * 3; bool eyes = n % 2 == 1;
            c.Configure(x, y, angle, 1024 + r.Next(1800), 720 + r.Next(900), ppu, r.Next(2) == 0, 300); if (eyes) c.Eyes((float)(r.NextDouble() * 0.9 - 0.2), 0.86f, 1.08f); else c.Orbit(0.977f, 21);
            // a target on the plane shots fly in, in front of us
            double far = 0.8 + r.NextDouble() * 9, turn = angle - Math.PI / 2 + (eyes ? (r.NextDouble() - 0.5) * 0.7 : r.NextDouble() * 6.3), tx = x + Math.Cos(turn) * far, ty = y + Math.Sin(turn) * far; const double z = 0.5;
            var p = c.Project(tx, ty, z); if (Math.Abs(p.x) > 2000 || Math.Abs(p.y) > 2000 || p.y < -c.Focal * 0.9 && eyes) continue; var back = c.Unproject(p, z); if (eyes && far > 15) continue; seen++;
            worst = Math.Max(worst, Math.Max(Math.Abs(back.x - tx), Math.Abs(back.y - ty)));
            // the shot's line from our place toward the aimed spot passes under the cursor again
            double a = Math.Atan2(back.y - y, back.x - x), hx = x + Math.Cos(a) * far, hy = y + Math.Sin(a) * far; var q = c.Project(hx, hy, z); off = Math.Max(off, Math.Sqrt((q.x - p.x) * (q.x - p.x) + (q.y - p.y) * (q.y - p.y))); aim = Math.Max(aim, Math.Abs(Math.IEEERemainder(a - turn, 2 * Math.PI)));
        }
        Check($"tilted and first person: pointing and shooting agree ({seen} aims, worst {worst:F4} tiles, {off:F3} units on screen, {aim * 180 / Math.PI:F3} degrees)", seen > 15000 && worst < 0.01 && off < 0.6 && aim < 0.002);
        var d = new WorldCamera(); d.Configure(100, 100, 0, 1600, 900, 1.5f, true, 300); d.Orbit(0.977f, 21); var o = d.Project(100, 100); var e = d.Project(100.5, 100) - d.Project(99.5, 100); Check("a tile where we stand keeps its size", Math.Abs(o.x) < 1e-3 && Math.Abs(o.y) < 1e-3 && Math.Abs(e.x - 50) < 0.2);
    }

    static void Camera()
    {
        var c = new WorldCamera();
        // The original 800 x 600 stage: CENTER_SCREEN_RECT is (-300, -325) and the view 800 wide; the player stands at 300, 325 beside the panel
        c.Configure(100, 50, 0, 800, 600, 1, true);
        Check("centred view", Near(c.Left, -300) && Near(c.Top, -325) && Near(c.Right, 500) && Near(c.Bottom, 275), $"{c.Left} {c.Top}");
        Check("player on the stage", Near(c.ToStage(Vector2.zero, 600), 300, 325));
        c.Configure(100, 50, 0, 800, 600, 1, false);
        Check("off-centre view", Near(c.Top, -450) && Near(c.ToStage(Vector2.zero, 600), 300, 450));

        c.Configure(0, 0, 0, 800, 1000, 1, true, 200); Check("a window narrower than 4:3 keeps the player clear of the panel", Near(-c.Left, 300) && Near(c.Right, 500));
        c.Configure(100, 50, 0, 800, 600, 1, true);

        // No turn: east is right, south is down, up is up, 50 to a tile
        Check("axes", Near(c.Project(101, 50), 50, 0) && Near(c.Project(100, 51), 0, 50) && Near(c.Project(100, 50, 1), 0, -50));
        // rd_ of Camera.configure at a quarter turn: x' = y, y' = -x
        c.Configure(0, 0, Mathf.PI / 2, 800, 600, 1, true);
        Check("quarter turn", Near(c.Project(1, 0), 0, -50) && Near(c.Project(0, 1), 50, 0));
        // The default angle, 7 pi / 4: north-east is up... (1, 0) goes right and down
        c.Configure(0, 0, 7 * Mathf.PI / 4, 800, 600, 1, true); float d = 50 * (float)Math.Sqrt(0.5);
        Check("default angle", Near(c.Project(1, 0), d, d, 0.01f) && Near(c.Project(0, 1), -d, d, 0.01f));

        // The user's window: 2375 x 1332 pixels at 150 %; a tile was 75 px and the player at x 965, y 721
        c.Configure(0, 0, 0, 2375, 1332, 1.5f, true);
        var px = new Vector2(-c.Left, -c.Top) * 1.5f; Check("the recorded window", Near(px, 965.5f, 721.5f, 0.6f), px.ToString());

        // Both ways round, everywhere on a 2048 map, any angle, window and scale
        var r = new System.Random(5); float worst = 0, back = 0;
        for (int i = 0; i < 20000; i++)
        {
            float h = 400 + r.Next(1800), w = 500 + r.Next(3400); double x = r.NextDouble() * 2048, y = r.NextDouble() * 2048;
            c.Configure(x, y, (float)(r.NextDouble() * 14 - 7), w, h, 0.5f + (float)r.NextDouble() * 4, r.Next(2) == 0);
            float wx = (float)(x + r.NextDouble() * 30 - 15), wy = (float)(y + r.NextDouble() * 30 - 15);
            var there = c.Unproject(c.FromStage(c.ToStage(c.Project(wx, wy), h), h)); worst = Math.Max(worst, Math.Max(Math.Abs(there.x - wx), Math.Abs(there.y - wy)));
            var s = new Vector2((float)r.NextDouble() * 1000, (float)r.NextDouble() * 600); var g = c.Unproject(c.FromStage(s, h)); var again = c.ToStage(c.Project(g.x, g.y), h);
            back = Math.Max(back, (again - s).magnitude);
        }
        Check("world to stage and back", worst < 0.0006f, worst + " tiles"); Check("stage to world and back", back < 0.05f, back + " stage units");
        c.Configure(10, 10, 0, 1600, 900, 1, true); Check("stage units per map unit", Near(c.StagePerUnit(900), 600f / 900));
    }

    static void Arrows()
    {
        bool Leaves(float x, float y, out Vector2 at) => WorldCamera.Leaves(-300, -325, 300, 275, x, y, out at);
        Check("inside needs no arrow", !Leaves(100, 100, out _));
        Check("right edge", Leaves(600, 0, out var a) && Near(a, 300, 0)); Check("top edge", Leaves(0, -650, out a) && Near(a, 0, -325));
        Check("corner way", Leaves(-600, 300, out a) && Near(a, -300, 150)); Check("bottom", Leaves(100, 550, out a) && Near(a, 50, 275));
        // the triangle is drawn from its tip to the right, so an arrow on the right edge is turned right round
        float Turn(float x, float y) { Leaves(x, y, out var p); return WorldCamera.ArrowTurn(-300, -325, 300, 275, p, x, y); }
        Check("points right", Near(Math.Abs(Turn(600, 0)), 180)); Check("points left", Near(Turn(-600, 0.0001f), 0, 0.01f)); Check("points up", Near(Turn(0, -650), 90)); Check("points down", Near(Turn(0, 550), -90));
    }

    static void Filters()
    {
        var b = new Bitmap(); b.Reset(7, 7); b.Put(3, 3, 1, 0, 0, 1); b.Glow(0, 0.8f, 1.4f, 255); int ring = 0, far = 0;
        for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++) { int reach = Math.Max(Math.Abs(x - 3), Math.Abs(y - 3)); byte alpha = b.At(x, y).a; if (reach == 1 && alpha == 204) ring++; if (reach > 1 && alpha > 0) far++; }
        Check("the outline is one pixel at 80 %", ring == 8 && far == 0 && b.At(3, 3).r == 255, ring + " " + far);
        b.Reset(9, 1); b.Put(4, 0, 1, 1, 1, 1); b.Glow(0xFF0000, 1, 3, 1); // three wide box in a row one high: a third at each side
        Check("a blur of 3", Near(b.Px[3 * 4 + 3], 1 / 9f, 0.01f) && b.At(2, 0).a == 0, b.Px[3 * 4 + 3].ToString());
        b.Reset(1, 1); b.Put(0, 0, 1, 1, 1, 0.5f); b.Put(0, 0, 0, 0, 0, 0.5f); Check("one over another", b.At(0, 0).a == 191 && b.At(0, 0).r == 64);
    }

    static void Shapes()
    {
        var s = new VectorShape(); var b = new Bitmap();
        float Area(params float[] p) { b.Reset(20, 20); s.Begin(20, 20); for (int i = 0; i < p.Length; i += 2) s.Point(p[i], p[i + 1]); s.Close(); s.Fill(b, 0xFFFFFF); float sum = 0; for (int i = 3; i < 1600; i += 4) sum += b.Px[i]; return sum; }
        Check("a square's area", Near(Area(2.5f, 2.5f, 10.5f, 2.5f, 10.5f, 10.5f, 2.5f, 10.5f), 64, 0.05f)); Check("half covered pixels", b.At(2, 5).a == 128, b.At(2, 5).a.ToString());
        Check("a triangle's area", Near(Area(1, 1, 17, 4, 6, 18), 128.5f, 0.2f), Area(1, 1, 17, 4, 6, 18).ToString());
        Check("a flat triangle", Near(Area(0, 0, 20, 3, 0, 6), 60, 0.2f), Area(0, 0, 20, 3, 0, 6).ToString());
    }
}
