using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Hud;

// dotnet run --project tests/Hud.Tests [C:\temp\rotf-reborn-port]
static partial class Tests
{
    static int failed, passed;
    static void Is(string what, object want, object got) { if (Equals(want, got)) passed++; else { failed++; Console.WriteLine("FAIL " + what + ": want " + want + ", got " + got); } }
    static void Near(string what, double want, double got, double off = .01) { if (Math.Abs(want - got) <= off) passed++; else { failed++; Console.WriteLine("FAIL " + what + ": want " + want + ", got " + got); } }
    static string Root() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (!File.Exists(Path.Combine(d.FullName, "docs", "PORT-SPEC.md"))) d = d.Parent; return d.FullName; }
    static string Assets => Path.Combine(Root(), "client", "Assets", "StreamingAssets");

    static int Main(string[] args)
    {
        library = RotfReborn.Data.Library.Load(name => File.ReadAllBytes(Path.Combine(Assets, "Data", name + ".xml")));
        Raster(); Text(); Rules(); Tooltips();
        string root = args.Length > 0 ? args[0] : Root(); if (Directory.Exists(Path.Combine(root, "_local")) && Directory.GetFiles(Path.Combine(root, "_local"), "*.frames").Length > 0) Captures(root); else Console.WriteLine("no captures here: pass the folder that holds _local");
        Console.WriteLine(passed + " passed, " + failed + " failed"); return failed == 0 ? 0 : 1;
    }

    static void Raster()
    {
        var a = UiRaster.Fill(new List<float[]> { new[] { 1f, 1, 4.5f, 1, 4.5f, 3, 1, 3 } }, 6, 4);
        Is("inside", (byte)255, a[1 * 6 + 1]); Is("half covered", (byte)128, a[1 * 6 + 4]); Is("outside", (byte)0, a[1 * 6 + 5]); Is("above", (byte)0, a[2]);
        a = UiRaster.Fill(new List<float[]> { new[] { 0f, 0, 4, 0, 0, 4 } }, 4, 4); Is("diagonal", (byte)128, a[1 * 4 + 2]); // the edge x + y = 4 halves it
        Is("below the diagonal", (byte)0, a[3 * 4 + 3]);
        var dot = new byte[81]; dot[40] = 255; var b = UiRaster.Blur(dot, 9, 9, 3, 1, 9); // a 3 px box spreads a pixel over 3 x 3
        Is("blur corner", (byte)255, b[3 * 9 + 3]); Is("blur outside", (byte)0, b[2 * 9 + 2]);
    }

    static void Text()
    {
        var font = new UiFont(File.ReadAllBytes(Path.Combine(Assets, "Fonts", "MyriadPro.bin"))); var bold = new UiFont(File.ReadAllBytes(Path.Combine(Assets, "Fonts", "MyriadProBold.bin")));
        Near("ascent", .75, bold.Ascent); Near("line of 14", 14, bold.LineHeight(14)); Near("0 wide", .584, bold.Advance('0'), .001);
        UiLayout L(string s, float wrap = 0, bool html = false) => new UiLayout(font, bold, s, 10, false, wrap, html);
        Is("lines", 3, L("a\nb\nc").Lines.Count); Is("empty has a line", 1, L("").Lines.Count); Is("last empty line", 2, L("a\n").Lines.Count);
        float word = L("word").Width; var w = L("word word word", word * 2.6f); Is("wrap", 2, w.Lines.Count); Near("the wrapped space does not count", L("word word").Width, w.Lines[0].Width);
        Is("a long word breaks", true, L("wwwwwwwwwwwwwwww", word).Lines.Count > 1);
        var h = L("a<font color=\"#00FF00\">b</font><b>c</b>&lt;<br/>d", 0, true); Is("html lines", 2, h.Lines.Count);
        var g = h.Lines[0].Glyphs; Is("html text", "abc<", "" + g[0].C + g[1].C + g[2].C + g[3].C); Is("html colour", 0xFF00, g[1].Color); Is("colour ends", -1, g[2].Color); Is("html bold", true, g[2].Bold);
        var p = bold.Draw('H', 40, 0, 0, out int pw, out int ph, out int left, out int top); Is("H stands on the baseline", 0, top + ph); Near("H is a cap high", .674 * 40, ph, 1); Is("H has a stem", (byte)255, p[ph / 4 * pw + 3]);
    }
}
