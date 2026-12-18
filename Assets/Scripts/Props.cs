using System.Collections.Generic;
using UnityEngine;

namespace Maletin
{
    /// <summary>Fábrica de la calle, los obstáculos, las joyas y los power-ups.</summary>
    public static class Props
    {
        public const float LaneWidth = 2.45f;
        public const float SegmentLength = 26f;

        public static float LaneX(int lane)
        {
            return (lane - 1) * LaneWidth;
        }

        static readonly Color[] Facades =
        {
            Palette.Cream, Palette.Ochre, Palette.Salmon, Palette.Terracotta,
            Palette.Lilac, Palette.Teal, Palette.WarmWhite, Palette.Salmon
        };

        static readonly Color[] Awnings =
        {
            Palette.Red, Palette.Teal, Palette.Gold, Palette.Green, Palette.Salmon
        };

        // ------------------------------------------------------------------
        // Calle
        // ------------------------------------------------------------------

        public static void City(Transform seg, int index)
        {
            Prim.Box(seg, "Asfalto", new Vector3(0f, -0.5f, SegmentLength * 0.5f), new Vector3(8.1f, 1f, SegmentLength), Palette.Road);
            Prim.Box(seg, "AceraL", new Vector3(-5.35f, 0.12f, SegmentLength * 0.5f), new Vector3(2.7f, 0.24f, SegmentLength), Palette.Sidewalk);
            Prim.Box(seg, "AceraR", new Vector3(5.35f, 0.12f, SegmentLength * 0.5f), new Vector3(2.7f, 0.24f, SegmentLength), Palette.Sidewalk);
            Prim.Box(seg, "BordeL", new Vector3(-4.02f, 0.14f, SegmentLength * 0.5f), new Vector3(0.2f, 0.28f, SegmentLength), Palette.Curb);
            Prim.Box(seg, "BordeR", new Vector3(4.02f, 0.14f, SegmentLength * 0.5f), new Vector3(0.2f, 0.28f, SegmentLength), Palette.Curb);
            Prim.Box(seg, "SueloL", new Vector3(-9.5f, 0.02f, SegmentLength * 0.5f), new Vector3(8f, 0.22f, SegmentLength), Palette.Dark);
            Prim.Box(seg, "SueloR", new Vector3(9.5f, 0.02f, SegmentLength * 0.5f), new Vector3(8f, 0.22f, SegmentLength), Palette.Dark);

            // Líneas discontinuas y bordes continuos.
            for (int i = 0; i < 9; i++)
            {
                float dz = 0.9f + i * 2.8f;
                Prim.Box(seg, "LineaL", new Vector3(-1.225f, 0.012f, dz), new Vector3(0.1f, 0.02f, 1.35f), Palette.RoadLine);
                Prim.Box(seg, "LineaR", new Vector3(1.225f, 0.012f, dz), new Vector3(0.1f, 0.02f, 1.35f), Palette.RoadLine);
            }
            Prim.Box(seg, "BordeLineaL", new Vector3(-3.62f, 0.012f, SegmentLength * 0.5f), new Vector3(0.12f, 0.02f, SegmentLength), Palette.RoadLine);
            Prim.Box(seg, "BordeLineaR", new Vector3(3.62f, 0.012f, SegmentLength * 0.5f), new Vector3(0.12f, 0.02f, SegmentLength), Palette.RoadLine);

            if (index % 3 == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    Prim.Box(seg, "PasoCebra", new Vector3(0f, 0.014f, 1.6f + i * 1.15f), new Vector3(7.4f, 0.02f, 0.55f), Palette.RoadLine);
                }
            }

            // Edificios a ambos lados, con locales, balcones y ventanas encendidas.
            for (int s = -1; s <= 1; s += 2)
            {
                float side = s;
                float h1 = Random.Range(8.5f, 15f);
                float h2 = Random.Range(9f, 16.5f);
                Building(seg, side, 4.2f, 6.4f, 9.5f, h1, Facades[Random.Range(0, Facades.Length)]);
                Building(seg, side, 17.2f, 6.8f, 8.6f, h2, Facades[Random.Range(0, Facades.Length)]);

                // Segunda fila, más alta y apagada, para dar fondo.
                float th = Random.Range(16f, 24f);
                Prim.Box(seg, "TorreFondo", new Vector3(side * 14.5f, th * 0.5f, 10f), new Vector3(6.5f, th, 9f), Palette.Lilac * 0.72f, 0.02f);
                Prim.Box(seg, "PretilTorre", new Vector3(side * 14.5f, th + 0.25f, 10f), new Vector3(6.8f, 0.5f, 9.3f), Palette.Dark, 0.05f);
                for (int w = 0; w < 3; w++)
                {
                    Prim.Glow(
                        PrimitiveType.Cube,
                        seg,
                        "VentanaTorre",
                        new Vector3(side * 11.28f, 5.5f + w * 3.1f + Random.Range(0f, 1.2f), 7.2f + Random.Range(0f, 5.5f)),
                        new Vector3(0.1f, 1.05f, 0.75f),
                        Palette.WindowLit,
                        1.1f);
                }

                StreetLamp(seg, side, 7.5f);
                StreetLamp(seg, side, 20.5f);
                if (index % 2 == 0)
                {
                    Palm(seg, side, 13.2f);
                }
                if (Random.value < 0.65f)
                {
                    Pot(seg, side, Random.Range(2.5f, 23f));
                }
                if (Random.value < 0.35f)
                {
                    Bench(seg, side, Random.Range(4f, 22f));
                }
            }
        }

        static void Building(Transform seg, float side, float z, float width, float depth, float height, Color facade)
        {
            float inner = side * 6.6f;
            float cx = inner + side * width * 0.5f;
            Prim.Box(seg, "Edificio", new Vector3(cx, height * 0.5f, z), new Vector3(width, height, depth), facade, 0.05f);
            Prim.Box(seg, "Cornisa", new Vector3(cx, height + 0.1f, z), new Vector3(width + 0.35f, 0.28f, depth + 0.35f), Palette.Cream, 0.1f);
            Prim.Box(seg, "Bajos", new Vector3(inner - side * 0.04f, 1.45f, z), new Vector3(0.12f, 2.5f, depth * 0.94f), Palette.Dark * 0.94f);
            // Local con puerta y escaparate.
            Prim.Box(seg, "Escaparate", new Vector3(inner - side * 0.1f, 1.4f, z - depth * 0.16f), new Vector3(0.08f, 1.5f, depth * 0.38f), Palette.WindowDark, 0.35f);
            Prim.Box(seg, "Puerta", new Vector3(inner - side * 0.1f, 1.05f, z + depth * 0.24f), new Vector3(0.08f, 2.1f, 1.1f), Palette.Wood, 0.2f);
            Prim.Box(seg, "Toldo", new Vector3(inner - side * 0.6f, 2.72f, z + depth * 0.1f), new Vector3(1.2f, 0.09f, depth * 0.6f), Awnings[Random.Range(0, Awnings.Length)], 0.15f)
                .transform.localRotation = Quaternion.Euler(0f, 0f, side * -11f);

            int rows = Mathf.Clamp(Mathf.FloorToInt((height - 3.4f) / 2.35f), 1, 4);
            int cols = Mathf.Clamp(Mathf.FloorToInt(depth / 2.1f), 2, 4);
            for (int r = 0; r < rows; r++)
            {
                float wy = 4.0f + r * 2.35f;
                if (wy > height - 1.1f) break;
                for (int c = 0; c < cols; c++)
                {
                    float wz = z - depth * 0.5f + depth * (c + 0.5f) / cols;
                    Prim.Box(seg, "MarcoVentana", new Vector3(inner - side * 0.055f, wy, wz), new Vector3(0.07f, 1.3f, 1.02f), Palette.Cream, 0.15f);
                    bool lit = Random.value < 0.4f;
                    if (lit)
                    {
                        Prim.Glow(PrimitiveType.Cube, seg, "VentanaLit", new Vector3(inner - side * 0.085f, wy, wz), new Vector3(0.08f, 1.05f, 0.8f), Palette.WindowLit, 1.5f);
                    }
                    else
                    {
                        Prim.Box(seg, "Ventana", new Vector3(inner - side * 0.085f, wy, wz), new Vector3(0.08f, 1.05f, 0.8f), Palette.WindowDark, 0.35f);
                    }
                }
                if (r == 0 && Random.value < 0.55f)
                {
                    Balcony(seg, side, inner, z, depth, wy);
                }
            }
        }

        static void Balcony(Transform seg, float side, float inner, float z, float depth, float wy)
        {
            float wz = z + Random.Range(-depth * 0.18f, depth * 0.18f);
            Prim.Box(seg, "Balcon", new Vector3(inner - side * 0.48f, wy - 0.75f, wz), new Vector3(0.95f, 0.09f, 1.7f), Palette.Cream, 0.1f);
            for (int i = 0; i < 4; i++)
            {
                Prim.Box(seg, "Barrote", new Vector3(inner - side * 0.92f, wy - 0.5f, wz - 0.7f + i * 0.47f), new Vector3(0.05f, 0.48f, 0.05f), Palette.Black);
            }
            Prim.Box(seg, "Pasamanos", new Vector3(inner - side * 0.92f, wy - 0.26f, wz), new Vector3(0.06f, 0.06f, 1.7f), Palette.Black);
        }

        static void StreetLamp(Transform seg, float side, float z)
        {
            var root = Prim.Root(seg, "Farola", new Vector3(side * 4.75f, 0f, z));
            Prim.Cyl(root.transform, "Poste", new Vector3(0f, 1.85f, 0f), 0.07f, 3.7f, Palette.Black, 0.3f);
            Prim.Box(root.transform, "Brazo", new Vector3(-side * 0.36f, 3.6f, 0f), new Vector3(0.78f, 0.07f, 0.07f), Palette.Black);
            Prim.Glow(PrimitiveType.Sphere, root.transform, "Bombilla", new Vector3(-side * 0.72f, 3.5f, 0f), new Vector3(0.3f, 0.26f, 0.3f), Palette.WarmWhite, 2.2f);
            Prim.Box(root.transform, "Sombrero", new Vector3(-side * 0.72f, 3.62f, 0f), new Vector3(0.36f, 0.07f, 0.36f), Palette.Black);
        }

        static void Palm(Transform seg, float side, float z)
        {
            var root = Prim.Root(seg, "Palmera", new Vector3(side * 5.45f, 0f, z));
            Prim.Cyl(root.transform, "Tronco", new Vector3(0f, 1.45f, 0f), 0.13f, 2.9f, Palette.Wood, 0.1f)
                .transform.localRotation = Quaternion.Euler(0f, 0f, side * 5f);
            var top = Prim.Empty(root.transform, "Copa", new Vector3(-side * 0.12f, 2.92f, 0f));
            for (int i = 0; i < 6; i++)
            {
                var frond = Prim.Box(top.transform, "Hoja", new Vector3(0f, 0f, 0f), new Vector3(1.15f, 0.05f, 0.3f), Palette.Green, 0.1f);
                frond.transform.localRotation = Quaternion.Euler(0f, i * 60f + Random.Range(-12f, 12f), -22f);
                frond.transform.localPosition = Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0.5f, 0f, 0f);
            }
            Prim.Ball(top.transform, "Coco", new Vector3(0.1f, -0.1f, 0.08f), new Vector3(0.12f, 0.12f, 0.12f), Palette.Wood);
        }

        static void Pot(Transform seg, float side, float z)
        {
            var root = Prim.Root(seg, "Maceta", new Vector3(side * 5.65f, 0f, z));
            Prim.Cyl(root.transform, "Tarro", new Vector3(0f, 0.22f, 0f), 0.24f, 0.44f, Palette.Terracotta, 0.2f);
            Prim.Ball(root.transform, "Planta", new Vector3(0f, 0.62f, 0f), new Vector3(0.55f, 0.5f, 0.55f), Palette.Green, 0.1f);
            Prim.Ball(root.transform, "Planta2", new Vector3(0.16f, 0.75f, 0.1f), new Vector3(0.34f, 0.32f, 0.34f), Palette.Green, 0.1f);
        }

        static void Bench(Transform seg, float side, float z)
        {
            var root = Prim.Root(seg, "Banco", new Vector3(side * 5.15f, 0f, z));
            Prim.Box(root.transform, "Asiento", new Vector3(0f, 0.48f, 0f), new Vector3(0.55f, 0.08f, 1.7f), Palette.Wood);
            Prim.Box(root.transform, "Respaldo", new Vector3(side * 0.24f, 0.78f, 0f), new Vector3(0.08f, 0.48f, 1.7f), Palette.Wood);
            Prim.Box(root.transform, "PataA", new Vector3(0f, 0.24f, -0.65f), new Vector3(0.5f, 0.48f, 0.07f), Palette.Black);
            Prim.Box(root.transform, "PataB", new Vector3(0f, 0.24f, 0.65f), new Vector3(0.5f, 0.48f, 0.07f), Palette.Black);
        }

        // ------------------------------------------------------------------
        // Obstáculos
        // ------------------------------------------------------------------

        static GameObject HazardRoot(Transform seg, string name, int lane, float z, Vector3 colSize, Vector3 colCenter, Color tint)
        {
            var root = Prim.Root(seg, name, new Vector3(LaneX(lane), 0f, z));
            var hazard = root.AddComponent<Hazard>();
            hazard.tint = tint;
            var box = root.AddComponent<BoxCollider>();
            box.size = colSize;
            box.center = colCenter;
            return root;
        }

        // Tipos de obstáculo: 0 Patrulla, 1 Churrería, 2 Terraza, 3 Turista,
        // 4 Contenedor, 5 Obras, 6 Moto, 7 Pancarta, 8 Tendedero, 9 Palomas.
        public static int SpawnHazard(Transform seg, int lane, float z, int index)
        {
            bool slides = index >= 4;
            int roll = Random.Range(0, 100);
            if (slides && roll >= 70)
            {
                switch (Random.Range(0, 3))
                {
                    case 0: Banner(seg, lane, z); return 7;
                    case 1: Clothesline(seg, lane, z); return 8;
                    default: Pigeons(seg, lane, z); return 9;
                }
            }
            if (roll < 34)
            {
                switch (Random.Range(0, 3))
                {
                    case 0: Container(seg, lane, z); return 4;
                    case 1: Barrier(seg, lane, z); return 5;
                    default: ParkedScooter(seg, lane, z); return 6;
                }
            }
            switch (Random.Range(0, 4))
            {
                case 0: PatrolCar(seg, lane, z); return 0;
                case 1: ChurrosCart(seg, lane, z); return 1;
                case 2: Terrace(seg, lane, z); return 2;
                default: Tourist(seg, lane, z); return 3;
            }
        }

        public static readonly string[] HazardNames =
        {
            "Patrulla", "Churrería", "Terraza", "Turista con selfi",
            "Contenedor", "Obras", "Moto aparcada", "Pancarta", "Tendedero", "Palomas"
        };

        static readonly string[] HazardActions =
        {
            "esquiva con A / D", "esquiva con A / D", "esquiva con A / D", "esquiva con A / D",
            "salta con ESPACIO", "salta con ESPACIO", "salta con ESPACIO",
            "deslízate con S", "deslízate con S", "deslízate con S"
        };

        public static string CoachText(int kind)
        {
            if (kind < 0 || kind >= HazardNames.Length) return "";
            return HazardNames[kind].ToUpperInvariant() + "  ·  " + HazardActions[kind];
        }

        public static Color CoachColor(int kind)
        {
            if (kind >= 7) return new Color(1f, 0.68f, 0.40f);
            if (kind >= 4) return Palette.GoldLight;
            return Palette.White;
        }

        static void PatrolCar(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Patrulla", lane, z, new Vector3(2.0f, 1.55f, 3.5f), new Vector3(0f, 0.78f, 0f), Palette.Police);
            var t = root.transform;
            Prim.Box(t, "Carroceria", new Vector3(0f, 0.62f, 0f), new Vector3(1.92f, 0.62f, 3.25f), Palette.White, 0.3f);
            Prim.Box(t, "Faldon", new Vector3(0f, 0.42f, 0f), new Vector3(1.96f, 0.24f, 3.3f), Palette.Police, 0.25f);
            Prim.Box(t, "Franja", new Vector3(0f, 0.66f, 0f), new Vector3(1.99f, 0.22f, 3.28f), Palette.Police, 0.2f);
            Prim.Box(t, "Cabina", new Vector3(0f, 1.06f, -0.08f), new Vector3(1.55f, 0.56f, 1.7f), Palette.White, 0.3f);
            Prim.Box(t, "Cristales", new Vector3(0f, 1.12f, -0.08f), new Vector3(1.58f, 0.36f, 1.73f), Palette.WindowDark, 0.55f);
            Prim.Box(t, "Techo", new Vector3(0f, 1.36f, -0.08f), new Vector3(1.5f, 0.14f, 1.55f), Palette.White, 0.3f);
            for (int i = 0; i < 4; i++)
            {
                float wx = i % 2 == 0 ? -0.92f : 0.92f;
                float wz = i < 2 ? 1.02f : -1.0f;
                Prim.Cyl(t, "Rueda", new Vector3(wx, 0.3f, wz), 0.3f, 0.22f, Palette.Black, 0.1f)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                Prim.Cyl(t, "Llanta", new Vector3(wx, 0.3f, wz), 0.12f, 0.24f, Palette.White, 0.4f)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
            Prim.Box(t, "BarraBase", new Vector3(0f, 1.48f, -0.1f), new Vector3(0.8f, 0.06f, 0.26f), Palette.Black);
            Prim.Glow(PrimitiveType.Cube, t, "SirenaRoja", new Vector3(-0.2f, 1.55f, -0.1f), new Vector3(0.3f, 0.1f, 0.22f), Palette.Red, 3f);
            Prim.Glow(PrimitiveType.Cube, t, "SirenaAzul", new Vector3(0.2f, 1.55f, -0.1f), new Vector3(0.3f, 0.1f, 0.22f), Palette.Blue, 3f);
            Prim.Glow(PrimitiveType.Cube, t, "FaroDelL", new Vector3(-0.62f, 0.68f, 1.64f), new Vector3(0.4f, 0.16f, 0.06f), Palette.WarmWhite, 2f);
            Prim.Glow(PrimitiveType.Cube, t, "FaroDelR", new Vector3(0.62f, 0.68f, 1.64f), new Vector3(0.4f, 0.16f, 0.06f), Palette.WarmWhite, 2f);
            Prim.Box(t, "Matricula", new Vector3(0f, 0.5f, 1.66f), new Vector3(0.5f, 0.14f, 0.04f), Palette.Cream);
            Prim.Box(t, "Parachoques", new Vector3(0f, 0.38f, 1.7f), new Vector3(1.8f, 0.16f, 0.12f), Palette.Dark);
        }

        static void Container(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Contenedor", lane, z, new Vector3(1.8f, 1.05f, 1.5f), new Vector3(0f, 0.52f, 0f), Palette.Trash);
            var t = root.transform;
            Prim.Box(t, "Cubo", new Vector3(0f, 0.46f, 0f), new Vector3(1.7f, 0.85f, 1.35f), Palette.Trash, 0.2f);
            Prim.Box(t, "Tapa", new Vector3(0f, 0.92f, 0f), new Vector3(1.82f, 0.12f, 1.46f), Palette.Green * 0.75f, 0.2f);
            Prim.Box(t, "Refuerzo", new Vector3(0f, 0.52f, 0f), new Vector3(1.74f, 0.08f, 1.38f), Palette.Green, 0.2f);
            Prim.Box(t, "Boca", new Vector3(0f, 0.78f, 0.69f), new Vector3(0.8f, 0.24f, 0.06f), Palette.Black);
            Prim.Box(t, "RuedaA", new Vector3(-0.6f, 0.12f, 0.4f), new Vector3(0.18f, 0.24f, 0.24f), Palette.Black);
            Prim.Box(t, "RuedaB", new Vector3(0.6f, 0.12f, 0.4f), new Vector3(0.18f, 0.24f, 0.24f), Palette.Black);
        }

        static void Barrier(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Obras", lane, z, new Vector3(1.9f, 0.98f, 0.55f), new Vector3(0f, 0.49f, 0f), Palette.Orange);
            var t = root.transform;
            Prim.Box(t, "Tablon", new Vector3(0f, 0.76f, 0f), new Vector3(1.85f, 0.42f, 0.13f), Palette.White, 0.15f);
            for (int i = 0; i < 4; i++)
            {
                Prim.Box(t, "Franja", new Vector3(-0.69f + i * 0.46f, 0.77f, 0.005f), new Vector3(0.26f, 0.44f, 0.155f), Palette.Red, 0.1f);
            }
            Prim.Box(t, "PataL", new Vector3(-0.78f, 0.36f, 0f), new Vector3(0.1f, 0.78f, 0.5f), Palette.Black);
            Prim.Box(t, "PataR", new Vector3(0.78f, 0.36f, 0f), new Vector3(0.1f, 0.78f, 0.5f), Palette.Black);
            Prim.Cyl(t, "ConoL", new Vector3(-1.05f, 0.2f, 0.1f), 0.2f, 0.4f, Palette.Orange, 0.2f);
            Prim.Cyl(t, "ConoR", new Vector3(1.05f, 0.2f, 0.1f), 0.2f, 0.4f, Palette.Orange, 0.2f);
        }

        static void ParkedScooter(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Moto", lane, z, new Vector3(1.2f, 1.02f, 1.9f), new Vector3(0f, 0.51f, 0f), Palette.Police);
            var t = root.transform;
            Prim.Box(t, "Plataforma", new Vector3(0f, 0.32f, 0f), new Vector3(0.32f, 0.1f, 1.5f), Palette.Police, 0.3f);
            Prim.Box(t, "Faldon", new Vector3(0f, 0.5f, 0.55f), new Vector3(0.38f, 0.4f, 0.4f), Palette.PoliceDark, 0.3f);
            Prim.Box(t, "Columna", new Vector3(0f, 0.75f, 0.62f), new Vector3(0.08f, 0.55f, 0.08f), Palette.Black);
            Prim.Box(t, "Manillar", new Vector3(0f, 1.0f, 0.6f), new Vector3(0.55f, 0.06f, 0.06f), Palette.Black);
            Prim.Cyl(t, "RuedaF", new Vector3(0f, 0.24f, 0.62f), 0.24f, 0.12f, Palette.Black).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Cyl(t, "RuedaT", new Vector3(0f, 0.24f, -0.58f), 0.24f, 0.12f, Palette.Black).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Glow(PrimitiveType.Cube, t, "Luz", new Vector3(0f, 0.78f, 0.82f), new Vector3(0.16f, 0.1f, 0.06f), Palette.WarmWhite, 1.8f);
        }

        static void ChurrosCart(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Churrería", lane, z, new Vector3(1.85f, 2.3f, 1.4f), new Vector3(0f, 1.15f, 0f), Palette.Wood);
            var t = root.transform;
            Prim.Box(t, "Caja", new Vector3(0f, 0.72f, 0f), new Vector3(1.4f, 0.8f, 0.95f), Palette.Wood, 0.15f);
            Prim.Box(t, "Encimera", new Vector3(0f, 1.15f, 0f), new Vector3(1.55f, 0.09f, 1.08f), Palette.Cream, 0.15f);
            Prim.Glow(PrimitiveType.Cube, t, "Vitrina", new Vector3(0f, 1.38f, 0f), new Vector3(1.1f, 0.44f, 0.65f), Palette.WarmWhite, 1.5f);
            Prim.Box(t, "Cajon", new Vector3(0f, 0.42f, 0.49f), new Vector3(1.2f, 0.32f, 0.05f), Palette.Gold * 0.8f);
            Prim.Cyl(t, "RuedaL", new Vector3(-0.62f, 0.26f, 0.15f), 0.24f, 0.12f, Palette.Black).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Cyl(t, "RuedaR", new Vector3(0.62f, 0.26f, 0.15f), 0.24f, 0.12f, Palette.Black).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Cyl(t, "Poste", new Vector3(0.5f, 1.6f, -0.1f), 0.05f, 1.1f, Palette.Black);
            Prim.Cyl(t, "Sombrilla", new Vector3(0.5f, 2.16f, -0.1f), 0.95f, 0.12f, Palette.Red, 0.2f);
            Prim.Cyl(t, "Volante", new Vector3(0.5f, 2.24f, -0.1f), 0.98f, 0.05f, Palette.Cream, 0.2f);
            Prim.Glow(PrimitiveType.Sphere, t, "Vapor1", new Vector3(-0.2f, 1.75f, 0.1f), new Vector3(0.18f, 0.18f, 0.18f), Palette.White, 0.7f);
            Prim.Glow(PrimitiveType.Sphere, t, "Vapor2", new Vector3(-0.05f, 1.92f, 0.12f), new Vector3(0.12f, 0.12f, 0.12f), Palette.White, 0.5f);
        }

        static void Terrace(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Terraza", lane, z, new Vector3(1.95f, 1.9f, 1.75f), new Vector3(0f, 0.95f, 0f), Palette.Terracotta);
            var t = root.transform;
            Prim.Cyl(t, "Mesa", new Vector3(0f, 0.74f, 0f), 0.52f, 0.07f, Palette.Cream, 0.2f);
            Prim.Cyl(t, "Pata", new Vector3(0f, 0.37f, 0f), 0.05f, 0.74f, Palette.Black);
            Prim.Cyl(t, "Plato", new Vector3(0.05f, 0.82f, 0.05f), 0.16f, 0.03f, Palette.White);
            for (int i = 0; i < 2; i++)
            {
                float sx = i == 0 ? -0.62f : 0.62f;
                Prim.Box(t, "Silla", new Vector3(sx, 0.46f, 0.12f), new Vector3(0.42f, 0.07f, 0.42f), Palette.Wood);
                Prim.Box(t, "Respaldo", new Vector3(sx, 0.72f, 0.32f), new Vector3(0.42f, 0.5f, 0.06f), Palette.Wood);
                Prim.Box(t, "PataS", new Vector3(sx, 0.22f, 0.12f), new Vector3(0.34f, 0.44f, 0.34f), Palette.Black);
            }
            Prim.Cyl(t, "Poste", new Vector3(0.55f, 1.35f, -0.25f), 0.05f, 1.7f, Palette.Black);
            Prim.Cyl(t, "Sombrilla", new Vector3(0.55f, 2.12f, -0.25f), 1.0f, 0.12f, Palette.Cream, 0.2f);
            Prim.Cyl(t, "Borde", new Vector3(0.55f, 2.19f, -0.25f), 1.02f, 0.04f, Palette.Red, 0.2f);
        }

        static void Tourist(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Turista", lane, z, new Vector3(0.95f, 1.98f, 0.95f), new Vector3(0f, 0.99f, 0f), Palette.Neon);
            var t = root.transform;
            Prim.Box(t, "PernaL", new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), Palette.Teal);
            Prim.Box(t, "PernaR", new Vector3(0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), Palette.Teal);
            Prim.Box(t, "ZapaL", new Vector3(-0.11f, 0.05f, 0.06f), new Vector3(0.2f, 0.12f, 0.32f), Palette.White);
            Prim.Box(t, "ZapaR", new Vector3(0.11f, 0.05f, 0.06f), new Vector3(0.2f, 0.12f, 0.32f), Palette.White);
            Prim.Box(t, "Camisa", new Vector3(0f, 1.12f, 0f), new Vector3(0.48f, 0.52f, 0.28f), Palette.Neon, 0.2f);
            Prim.Box(t, "BrazolL", new Vector3(-0.3f, 1.08f, 0.04f), new Vector3(0.13f, 0.46f, 0.15f), Palette.Skin);
            Prim.Box(t, "BrazoR", new Vector3(0.3f, 1.3f, 0.04f), new Vector3(0.13f, 0.46f, 0.15f), Palette.Skin)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 30f);
            Prim.Box(t, "Selfie", new Vector3(0.5f, 1.72f, 0.12f), new Vector3(0.04f, 0.7f, 0.04f), Palette.Black);
            Prim.Glow(PrimitiveType.Cube, t, "Movil", new Vector3(0.5f, 2.05f, 0.12f), new Vector3(0.2f, 0.32f, 0.05f), Palette.Blue, 1.4f);
            Prim.Ball(t, "Cabeza", new Vector3(0f, 1.56f, 0f), new Vector3(0.34f, 0.38f, 0.32f), Palette.Skin);
            Prim.Box(t, "Gafas", new Vector3(0f, 1.6f, 0.15f), new Vector3(0.3f, 0.09f, 0.05f), Palette.Black);
            Prim.Box(t, "Gorra", new Vector3(0f, 1.76f, 0.02f), new Vector3(0.36f, 0.1f, 0.34f), Palette.Red);
            Prim.Box(t, "Visera", new Vector3(0f, 1.72f, 0.2f), new Vector3(0.3f, 0.04f, 0.16f), Palette.Red);
        }

        static void Banner(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Pancarta", lane, z, new Vector3(2.05f, 0.66f, 0.4f), new Vector3(0f, 1.46f, 0f), Palette.Red);
            var t = root.transform;
            Prim.Cyl(t, "PosteL", new Vector3(-0.95f, 0.9f, 0f), 0.05f, 1.8f, Palette.Wood);
            Prim.Cyl(t, "PosteR", new Vector3(0.95f, 0.9f, 0f), 0.05f, 1.8f, Palette.Wood);
            Prim.Box(t, "Tela", new Vector3(0f, 1.47f, 0f), new Vector3(2.0f, 0.52f, 0.05f), Palette.Red, 0.05f);
            Prim.Box(t, "Franja", new Vector3(0f, 1.42f, 0.01f), new Vector3(1.9f, 0.11f, 0.07f), Palette.Cream);
            Prim.Box(t, "PunoL", new Vector3(-1.05f, 1.79f, 0f), new Vector3(0.08f, 0.12f, 0.08f), Palette.Gold);
            Prim.Box(t, "PunoR", new Vector3(1.05f, 1.79f, 0f), new Vector3(0.08f, 0.12f, 0.08f), Palette.Gold);
        }

        static void Clothesline(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Tendedero", lane, z, new Vector3(1.95f, 0.64f, 0.5f), new Vector3(0f, 1.44f, 0f), Palette.Cream);
            var t = root.transform;
            Prim.Cyl(t, "PosteL", new Vector3(-0.95f, 1.0f, 0f), 0.05f, 2.0f, Palette.Wood);
            Prim.Cyl(t, "PosteR", new Vector3(0.95f, 1.0f, 0f), 0.05f, 2.0f, Palette.Wood);
            Prim.Box(t, "Cuerda", new Vector3(0f, 1.92f, 0f), new Vector3(1.9f, 0.025f, 0.025f), Palette.Black);
            Prim.Box(t, "SabanaL", new Vector3(-0.6f, 1.62f, 0f), new Vector3(0.42f, 0.54f, 0.04f), Palette.White);
            Prim.Box(t, "SabanaM", new Vector3(-0.1f, 1.58f, 0.01f), new Vector3(0.44f, 0.6f, 0.04f), Palette.Teal);
            Prim.Box(t, "SabanaR", new Vector3(0.45f, 1.63f, 0f), new Vector3(0.4f, 0.5f, 0.04f), Palette.Cream);
            for (int i = 0; i < 6; i++)
            {
                Prim.Box(t, "Pinza", new Vector3(-0.8f + i * 0.32f, 1.88f, 0f), new Vector3(0.04f, 0.08f, 0.05f), Palette.Red);
            }
        }

        static void Pigeons(Transform seg, int lane, float z)
        {
            var root = HazardRoot(seg, "Palomas", lane, z, new Vector3(1.95f, 0.68f, 1.3f), new Vector3(0f, 1.42f, 0f), Palette.Sidewalk);
            var t = root.transform;
            for (int i = 0; i < 5; i++)
            {
                var bird = Prim.Root(t, "Paloma", new Vector3(-0.7f + i * 0.35f, 1.38f + (i % 2) * 0.2f, -0.3f + (i % 3) * 0.28f));
                Prim.Ball(bird.transform, "Cuerpo", Vector3.zero, new Vector3(0.2f, 0.18f, 0.3f), Palette.Sidewalk, 0.2f);
                Prim.Ball(bird.transform, "Cabeza", new Vector3(0f, 0.1f, 0.14f), new Vector3(0.12f, 0.12f, 0.12f), Palette.Curb);
                Prim.Box(bird.transform, "Pico", new Vector3(0f, 0.08f, 0.21f), new Vector3(0.04f, 0.04f, 0.08f), Palette.Orange);
                Prim.Box(bird.transform, "AlaL", new Vector3(-0.13f, 0.03f, 0f), new Vector3(0.08f, 0.14f, 0.22f), Palette.White)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, 24f);
                Prim.Box(bird.transform, "AlaR", new Vector3(0.13f, 0.03f, 0f), new Vector3(0.08f, 0.14f, 0.22f), Palette.White)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
            }
        }

        // ------------------------------------------------------------------
        // Joyas
        // ------------------------------------------------------------------

        static Jewel JewelRoot(Transform seg, string name, Vector3 pos, int value, int euros, float radius)
        {
            var root = Prim.Root(seg, name, pos);
            var jewel = root.AddComponent<Jewel>();
            jewel.value = value;
            jewel.euros = euros;
            jewel.game = GameManager.Instance;
            jewel.player = GameManager.Instance != null ? GameManager.Instance.player : null;
            var trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = radius;
            return jewel;
        }

        public static void JewelLine(Transform seg, int lane, float z, int count, bool high)
        {
            float x = LaneX(lane);
            int kind = Random.Range(0, 10);
            if (kind >= 9)
            {
                Crown(seg, x, z + count * 0.7f, 2.4f);
                return;
            }
            for (int i = 0; i < count; i++)
            {
                float zz = z + i * 1.4f;
                if (kind < 7)
                {
                    Ring(seg, x, zz, high ? 1.35f : 0.95f);
                }
                else
                {
                    Necklace(seg, x, zz, high ? 1.35f : 0.98f);
                }
            }
        }

        public static void Ring(Transform seg, float x, float z, float y)
        {
            var jewel = JewelRoot(seg, "Anillo", new Vector3(x, y, z), 1, 120, 0.5f);
            var t = jewel.transform;
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                Prim.Glow(PrimitiveType.Sphere, t, "Aro", new Vector3(Mathf.Cos(a) * 0.11f, Mathf.Sin(a) * 0.11f, 0f), new Vector3(0.055f, 0.055f, 0.055f), Palette.Gold, 2.2f);
            }
            Prim.Glow(PrimitiveType.Sphere, t, "Brillo", Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), Palette.White, 2.4f);
        }

        public static void Necklace(Transform seg, float x, float z, float y)
        {
            var jewel = JewelRoot(seg, "Collar", new Vector3(x, y, z), 5, 650, 0.55f);
            var t = jewel.transform;
            for (int i = 0; i < 5; i++)
            {
                float a = Mathf.PI * (0.12f + i * 0.19f);
                Prim.Glow(PrimitiveType.Sphere, t, "Cuenta", new Vector3(Mathf.Cos(a) * 0.14f, Mathf.Sin(a) * 0.14f - 0.02f, 0f), new Vector3(0.05f, 0.05f, 0.05f), Palette.Gold, 2.1f);
            }
            Prim.Glow(PrimitiveType.Cube, t, "Colgante", new Vector3(0f, -0.2f, 0f), new Vector3(0.13f, 0.13f, 0.05f), Palette.White, 2.6f)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        }

        public static void Crown(Transform seg, float x, float z, float y)
        {
            var jewel = JewelRoot(seg, "Corona", new Vector3(x, y, z), 20, 2600, 0.6f);
            var t = jewel.transform;
            Prim.Glow(PrimitiveType.Cylinder, t, "Base", Vector3.zero, new Vector3(0.34f, 0.1f, 0.34f), Palette.Gold, 2.2f);
            Prim.Glow(PrimitiveType.Cylinder, t, "Aro", new Vector3(0f, 0.1f, 0f), new Vector3(0.36f, 0.03f, 0.36f), Palette.GoldLight, 2.4f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 2f / 5f;
                var spike = Prim.Glow(PrimitiveType.Cube, t, "Punta", new Vector3(Mathf.Cos(a) * 0.13f, 0.2f, Mathf.Sin(a) * 0.13f), new Vector3(0.07f, 0.16f, 0.07f), Palette.GoldLight, 2.6f);
                spike.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }
            Prim.Glow(PrimitiveType.Sphere, t, "Gema", new Vector3(0f, 0.11f, 0f), new Vector3(0.1f, 0.1f, 0.1f), Palette.Red, 2.6f);
        }

        // ------------------------------------------------------------------
        // Power-ups
        // ------------------------------------------------------------------

        public static void PowerUp(Transform seg, int lane, float z, bool magnet)
        {
            var root = Prim.Root(seg, magnet ? "Iman" : "Indulto", new Vector3(LaneX(lane), 1.05f, z));
            var power = root.AddComponent<PowerUp>();
            power.kind = magnet ? PowerKind.Magnet : PowerKind.Indulto;
            power.game = GameManager.Instance;
            power.player = GameManager.Instance != null ? GameManager.Instance.player : null;
            var trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.7f;
            var t = root.transform;
            if (magnet)
            {
                Prim.Box(t, "BrazoL", new Vector3(-0.19f, 0.06f, 0f), new Vector3(0.16f, 0.46f, 0.18f), Palette.Red, 0.3f);
                Prim.Box(t, "BrazoR", new Vector3(0.19f, 0.06f, 0f), new Vector3(0.16f, 0.46f, 0.18f), Palette.Red, 0.3f);
                Prim.Box(t, "Puente", new Vector3(0f, 0.26f, 0f), new Vector3(0.54f, 0.18f, 0.18f), Palette.Red, 0.3f);
                Prim.Glow(PrimitiveType.Cube, t, "PoloL", new Vector3(-0.19f, -0.2f, 0f), new Vector3(0.17f, 0.12f, 0.19f), Palette.White, 1.6f);
                Prim.Glow(PrimitiveType.Cube, t, "PoloR", new Vector3(0.19f, -0.2f, 0f), new Vector3(0.17f, 0.12f, 0.19f), Palette.White, 1.6f);
            }
            else
            {
                Prim.Cyl(t, "Medalla", new Vector3(0f, 0.04f, 0f), 0.3f, 0.08f, Palette.Gold, 0.5f)
                    .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Prim.Glow(PrimitiveType.Cylinder, t, "Brillo", new Vector3(0f, 0.04f, 0.02f), new Vector3(0.22f, 0.09f, 0.22f), Palette.GoldLight, 2.2f)
                    .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Prim.Box(t, "CintaL", new Vector3(-0.1f, -0.32f, 0f), new Vector3(0.12f, 0.34f, 0.04f), Palette.Blue);
                Prim.Box(t, "CintaR", new Vector3(0.1f, -0.32f, 0f), new Vector3(0.12f, 0.34f, 0.04f), Palette.Blue);
                Prim.Glow(PrimitiveType.Cube, t, "Estrella", new Vector3(0f, 0.05f, 0.07f), new Vector3(0.14f, 0.14f, 0.03f), Palette.White, 2.4f)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
        }
    }

    // ------------------------------------------------------------------
    // Componentes de juego
    // ------------------------------------------------------------------

    public class Hazard : MonoBehaviour
    {
        public Color tint = Palette.Sidewalk;
        public bool Broken { get; private set; }

        public void Smash()
        {
            if (Broken) return;
            Broken = true;
            var root = GameManager.Instance != null ? GameManager.Instance.transform : null;
            for (int i = 0; i < 7; i++)
            {
                var chunk = Prim.Box(
                    root,
                    "Restos",
                    transform.position + Random.insideUnitSphere * 0.45f + Vector3.up * 0.6f,
                    Vector3.one * Random.Range(0.12f, 0.3f),
                    tint,
                    0.3f);
                var rb = chunk.AddComponent<Rigidbody>();
                rb.useGravity = true;
                rb.mass = 0.4f;
                rb.linearVelocity = new Vector3(Random.Range(-3.5f, 3.5f), Random.Range(2.5f, 7f), Random.Range(-7f, -1f));
                rb.angularVelocity = Random.insideUnitSphere * 9f;
                chunk.AddComponent<TimedDestroy>().life = Random.Range(0.9f, 1.5f);
            }
            gameObject.SetActive(false);
            Destroy(gameObject, 0.02f);
        }
    }

    public class TimedDestroy : MonoBehaviour
    {
        public float life = 1.2f;
        float age;

        void Update()
        {
            age += Time.deltaTime;
            if (age >= life) Destroy(gameObject);
        }
    }

    public class Jewel : MonoBehaviour
    {
        public int value = 1;
        public int euros = 120;
        public PlayerController player;
        public GameManager game;

        Vector3 anchor;
        float phase;
        bool taken;
        bool magnetized;

        void Start()
        {
            anchor = transform.localPosition;
            phase = Random.Range(0f, 10f);
        }

        void Update()
        {
            if (taken) return;
            float dt = Time.deltaTime;
            if (player != null && player.MagnetOn && transform.parent != null)
            {
                Vector3 target = transform.parent.InverseTransformPoint(player.transform.position + Vector3.up * 0.9f);
                if ((target - transform.localPosition).sqrMagnitude < 60f)
                {
                    magnetized = true;
                    transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, 14f * dt);
                }
            }
            if (!magnetized)
            {
                Vector3 p = anchor;
                p.y += Mathf.Sin(Time.time * 2.3f + phase) * 0.075f;
                transform.localPosition = p;
            }
            transform.Rotate(0f, 130f * dt, 0f, Space.Self);
        }

        void OnTriggerEnter(Collider other)
        {
            if (taken) return;
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            taken = true;
            game.AddLoot(euros, transform.position);
            if (value >= 20) game.Toast("¡CORONA!  " + euros + " €", Palette.GoldLight);
            Destroy(gameObject);
        }
    }

    public enum PowerKind
    {
        Magnet,
        Indulto
    }

    public class PowerUp : MonoBehaviour
    {
        public PowerKind kind;
        public PlayerController player;
        public GameManager game;

        float phase;

        void Start()
        {
            phase = Random.Range(0f, 5f);
        }

        void Update()
        {
            transform.Rotate(0f, 160f * Time.deltaTime, 0f, Space.Self);
            var p = transform.localPosition;
            p.y = 1.05f + Mathf.Sin(Time.time * 2.6f + phase) * 0.12f;
            transform.localPosition = p;
        }

        void OnTriggerEnter(Collider other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            if (kind == PowerKind.Magnet) pc.GrantMagnet();
            else pc.GrantShield();
            Destroy(gameObject);
        }
    }
}
