using System.Collections.Generic;
using UnityEngine;

namespace Maletin
{
    /// <summary>Paleta y fábrica de materiales del juego.</summary>
    public static class Palette
    {
        public static readonly Color Road = Hex("34343E");
        public static readonly Color RoadLine = Hex("D9D2BF");
        public static readonly Color Sidewalk = Hex("8E8478");
        public static readonly Color Curb = Hex("B9AE9C");
        public static readonly Color Dark = Hex("211E26");
        public static readonly Color Black = Hex("16151A");
        public static readonly Color White = Hex("F2EFE7");
        public static readonly Color WarmWhite = Hex("FFE9C4");
        public static readonly Color Beige = Hex("C9C0AE");
        public static readonly Color Skin = Hex("E4B18C");
        public static readonly Color SkinDark = Hex("C8926F");
        public static readonly Color Hair = Hex("C8C2BA");
        public static readonly Color HairLight = Hex("E2DED8");
        public static readonly Color Beard = Hex("D9D4CC");
        public static readonly Color Brow = Hex("6A6259");
        public static readonly Color Suit = Hex("2C3D63");
        public static readonly Color SuitDark = Hex("22304F");
        public static readonly Color Shirt = Hex("F1EDE2");
        public static readonly Color Tie = Hex("2F5FA8");
        public static readonly Color TieLight = Hex("9BC7F2");
        public static readonly Color Leather = Hex("6E4A2E");
        public static readonly Color Gold = Hex("E8B44A");
        public static readonly Color GoldLight = Hex("FFD980");
        public static readonly Color Purple = Hex("9B6BD6");
        public static readonly Color Police = Hex("26364D");
        public static readonly Color PoliceDark = Hex("1A2536");
        public static readonly Color Neon = Hex("DFF25A");
        public static readonly Color Red = Hex("C64B4B");
        public static readonly Color Blue = Hex("4AA8FF");
        public static readonly Color Green = Hex("5E9E5A");
        public static readonly Color Wood = Hex("7A5230");
        public static readonly Color Terracotta = Hex("B4654A");
        public static readonly Color Cream = Hex("E8D8B0");
        public static readonly Color Ochre = Hex("D9A05B");
        public static readonly Color Salmon = Hex("C97C6A");
        public static readonly Color Teal = Hex("5E8C8A");
        public static readonly Color Lilac = Hex("9A7FA6");
        public static readonly Color WindowDark = Hex("2B3A46");
        public static readonly Color WindowLit = Hex("F2C46D");
        public static readonly Color Trash = Hex("3E4A35");
        public static readonly Color Orange = Hex("E07B3C");

        static readonly Dictionary<Color, Material> Cache = new Dictionary<Color, Material>();
        static Material baseLit;
        static Material baseGlow;
        static bool basesLoaded;
        static Shader lit;

        static void LoadBases()
        {
            if (basesLoaded) return;
            basesLoaded = true;
            baseLit = Resources.Load<Material>("MaletinLit");
            baseGlow = Resources.Load<Material>("MaletinGlow");
        }

        public static Shader Lit
        {
            get
            {
                if (lit == null)
                {
                    LoadBases();
                    if (baseLit != null) lit = baseLit.shader;
                }
                if (lit == null) lit = Shader.Find("Universal Render Pipeline/Lit");
                if (lit == null) lit = Shader.Find("Universal Render Pipeline/Simple Lit");
                if (lit == null) lit = Shader.Find("Standard");
                if (lit == null) lit = Shader.Find("Sprites/Default");
                if (lit == null)
                {
                    Debug.LogError("MALETIN: no se encontro ningun shader utilizable");
                }
                return lit;
            }
        }

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        public static Material Mat(Color c, float smooth = 0.12f)
        {
            if (Cache.TryGetValue(c, out var m)) return m;
            LoadBases();
            m = baseLit != null ? new Material(baseLit) : new Material(Lit);
            m.name = "M_" + ColorUtility.ToHtmlStringRGB(c);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            Cache[c] = m;
            return m;
        }

        static readonly Dictionary<Color, Material> GlowCache = new Dictionary<Color, Material>();

        public static Material Glow(Color c, float power = 2.4f)
        {
            if (GlowCache.TryGetValue(c, out var cached)) return cached;
            LoadBases();
            var m = baseGlow != null ? new Material(baseGlow) : new Material(Lit);
            m.name = "Glow_" + ColorUtility.ToHtmlStringRGB(c);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * Mathf.Max(1.4f, power));
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            GlowCache[c] = m;
            return m;
        }
    }
}
