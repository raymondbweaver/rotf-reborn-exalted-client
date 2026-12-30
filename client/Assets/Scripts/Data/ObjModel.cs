using System;
using System.Collections.Generic;

namespace RotfReborn.Data
{
    /// <summary>Reads the .obj files as Model3D.parseFromOBJ does.</summary>
    public static class ObjModel
    {
        public static ModelDef Parse(string name, string text)
        {
            var v = new List<float[]>(); var vt = new List<float[]>(); var faces = new List<ModelDef.Face>(); bool solid = false;
            foreach (string raw in text.Split('\n'))
            {
                var t = raw.Split(new[] { ' ', '\t', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                if (t.Length == 0 || t[0][0] == '#') continue;
                switch (t[0])
                {
                    case "v": v.Add(new[] { F(t[1]), F(t[2]), F(t[3]) }); break;
                    case "vt": vt.Add(new[] { F(t[1]), F(t[2]) }); break;
                    case "usemtl": solid = t.Length > 1 && t[1].StartsWith("Solid", StringComparison.Ordinal); break;
                    case "f":
                        var f = new ModelDef.Face { Corners = new float[(t.Length - 1) * 3], Uv = new float[(t.Length - 1) * 2], Solid = solid };
                        for (int i = 1; i < t.Length; i++)
                        {
                            var p = t[i].Split('/');
                            Array.Copy(v[int.Parse(p[0]) - 1], 0, f.Corners, (i - 1) * 3, 3);
                            if (p.Length > 1 && p[1].Length > 0) Array.Copy(vt[int.Parse(p[1]) - 1], 0, f.Uv, (i - 1) * 2, 2);
                        }
                        faces.Add(f); break;
                }
            }
            return new ModelDef { Name = name, Faces = faces.ToArray() };
        }

        private static float F(string s) => (float)Xml.ToNumber(s);
    }
}
