using System.IO;
using PageTurn.Demo;
using TMPro;
using UnityEditor;
using UnityEngine;
using static PageTurn.EditorTools.Kit;

namespace PageTurn.EditorTools
{
    static class Maker
    {
        static readonly string[][] skies = { new[] { "FFD9A0", "F2726F", "7A3B69", "2E1F47" }, new[] { "CDEFF2", "7CC6D6", "3E8E9E", "1D4E5F" }, new[] { "1B2A5B", "4059AD", "6B7FD7", "0C1230" }, new[] { "FFF1C9", "B8D98B", "5FA777", "2D5D4B" }, new[] { "FFC8DD", "C77DBA", "7B4B94", "3C2A57" }, new[] { "E9EEF4", "A9BCD0", "6C88A8", "344966" }, new[] { "FFE08A", "F29E4C", "C8553D", "5B2333" }, new[] { "D6F6DD", "8AC6B8", "4D8B94", "22394F" } };
        /// Placeholder pictures: layered hills under a sun or moon, with a white border.
        static Texture Picture(int n)
        {
            string p = Root + "Demo/Art/page_" + (n + 1) + ".png"; const int W = 768, Ht = 998;
            if (!File.Exists(p))
            {
                var c = System.Array.ConvertAll(skies[n], s => Hex(s)); var t = new Texture2D(W, Ht, TextureFormat.RGBA32, false); var sun = new Vector2(W * (0.3f + 0.4f * (n * 0.37f % 1)), Ht * (0.62f + 0.12f * (n % 3)));
                for (int y = 0; y < Ht; y++) for (int x = 0; x < W; x++)
                {
                    Color o = Color.Lerp(c[1], c[0], (float)y / Ht); float d = (new Vector2(x, y) - sun).magnitude; o = Color.Lerp(o, Color.Lerp(c[0], Color.white, 0.6f), Mathf.Clamp01(86 - d)); o = Color.Lerp(o, Color.Lerp(c[0], Color.white, 0.4f), Mathf.Clamp01(1 - d / 330) * 0.35f);
                    for (int l = 0; l < 5; l++) { float hill = Ht * (0.60f - l * 0.115f) + (Mathf.PerlinNoise(x * (0.004f + l * 0.0014f) + n * 7.3f, l * 3.1f) - 0.5f) * (330 - l * 34); if (l > 2) { float tr = Mathf.PingPong(x + n * 31 + l * 17, 21); hill += Mathf.Max(0, 26 - tr * 2.6f) * Mathf.PerlinNoise(Mathf.Floor((x + n * 31 + l * 17) / 42f) * 3.7f, l) * 2.2f; } o = Color.Lerp(o, Color.Lerp(c[1], l < 3 ? c[2] : c[3], (l + 1) / 5f), Mathf.Clamp01(hill - y)); }
                    int m = Mathf.Min(Mathf.Min(x, W - x), Mathf.Min(y, Ht - y)); t.SetPixel(x, y, Color.Lerp(Hex("FBF7EE"), o, Mathf.Clamp01(m - 44)));
                }
                File.WriteAllBytes(p, t.EncodeToPNG()); Object.DestroyImmediate(t); AssetDatabase.ImportAsset(p); var im = (TextureImporter)AssetImporter.GetAtPath(p); im.anisoLevel = 8; im.wrapMode = TextureWrapMode.Clamp; im.npotScale = TextureImporterNPOTScale.None; im.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture>(p);
        }
        public static void Make()
        {
            var c = UI; Color dark = Hex("22333B"), light = Hex("FFF6E5"); Cam.transform.position = new Vector3(0, -1.0f, -3.5f); Cam.transform.LookAt(new Vector3(0, -0.02f, 0)); Cam.fieldOfView = 39; Cam.backgroundColor = Hex("6B9080");
            var book = new GameObject("Book").AddComponent<PageBook>(); book.Material = AssetDatabase.LoadAssetAtPath<Material>(Root + "Runtime/Resources/PageTurn.mat"); book.Pages = new Texture[8]; for (int i = 0; i < 8; i++) book.Pages[i] = Picture(i); book.Cover = Hex("8C2F39");
            var pad = Box(c, "drag area", 0, 0, 4000, 3000, Color.clear); pad.raycastTarget = true; var demo = pad.gameObject.AddComponent<PortfolioBook>(); demo.Book = book; demo.Cam = Cam;
            demo.Walls = new[] { Hex("6B9080"), Hex("E8E4DC"), Hex("3B2A20"), Hex("F9C22E"), Hex("060814") }; demo.Covers = new[] { Hex("8C2F39"), Hex("20242C"), Hex("5A3820"), Hex("1F5FBF"), Hex("1B2350") };
            demo.Prev = Btn(c, "Back", -790, -455, 220, 96, light, dark, 48); demo.Next = Btn(c, "Next", 790, -455, 220, 96, light, dark, 48); Box(c, "where back", -180, -455, 360, 96, dark, Round, true); demo.Where = Label(c, "Pages 1 - 2", -180, -455, 360, 96, 48, light); demo.Look = Btn(c, "Look: Paper", 220, -455, 400, 96, light, dark, 48); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>();
        }
    }
}
