using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>What Unity has to give the sculpted people: their book of heads, and the pictures of skin, brows and lashes as two stacks the figures' shader reads.</summary>
    public static class People
    {
        /// <summary>Where finished models and icons are kept; "-store folder" keeps a test's apart from the player's.</summary>
        public static string Shelf { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-store"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : Application.persistentDataPath; } }
        private static Texture2DArray skins, cards, hairs;
        public static void Ready()
        {
            if (skins != null) return; try { HeadBook.Load(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "World3D", "heads.bin"))); } catch (IOException) { return; } try { MoveBook.Load(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "World3D", "moves.bin"))); } catch (IOException) { }
            var cloth = Resources.Load<Texture2D>("World3D/People/cloth"); if (cloth != null) { Shader.SetGlobalTexture("_Cloth", cloth); Shader.SetGlobalTexture("_ClothDeep", Resources.Load<Texture2D>("World3D/People/clothdeep")); } skins = Stack("skin", 6); cards = Stack("card", 2); hairs = Stack("hair", 9); if (hairs != null) { Shader.SetGlobalTexture("_Hairs", hairs); try { HairBook.Load(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "World3D", "hair.bin"))); } catch (IOException) { } } if (skins == null || cards == null) { HeadBook.Book = null; return; } Shader.SetGlobalTexture("_Skins", skins); Shader.SetGlobalTexture("_Cards", cards);
        }
        private static Texture2DArray Stack(string name, int many)
        {
            Texture2DArray o = null; for (int i = 0; i < many; i++) { var t = Resources.Load<Texture2D>("World3D/People/" + name + i); if (t == null) return null; if (o == null) o = new Texture2DArray(t.width, t.height, many, t.format, t.mipmapCount > 1, true) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 }; Graphics.CopyTexture(t, 0, o, i); Resources.UnloadAsset(t); } return o;
        }
    }
}
