using UnityEngine;

namespace Maletin
{
    /// <summary>
    /// Construye a los dos protagonistas con primitivas: El Expresidente
    /// (caricatura inconfundible: cara alargada, barbilla prominente,
    /// frente despejada con entradas, nariz larga, sonrisa amplia, patillas
    /// y pelo canoso, complexión alta y delgada, traje azul y maletín) y el
    /// Agente Bigote (rechoncho, casco blanco, chaleco reflectante y
    /// patinete con sirena).
    /// </summary>
    public static class CharacterBuilder
    {
        public static GameObject BuildPresident(Transform parent)
        {
            var root = Prim.Root(parent, "El Expresidente", Vector3.zero);
            var visual = Prim.Root(root.transform, "Visual", Vector3.zero).transform;
            var rig = root.AddComponent<CharacterRig>();
            rig.visual = visual;

            // Piernas largas y delgadas: pivote en la cadera.
            var legL = Prim.Empty(visual, "PiernaL", new Vector3(-0.12f, 0.74f, 0f));
            Prim.Box(legL.transform, "Muslo", new Vector3(0f, -0.31f, 0f), new Vector3(0.155f, 0.62f, 0.19f), Palette.SuitDark);
            Prim.Box(legL.transform, "Bajo", new Vector3(0f, -0.545f, 0.01f), new Vector3(0.145f, 0.12f, 0.18f), Palette.Black);
            Prim.Box(legL.transform, "Zapato", new Vector3(0f, -0.66f, 0.07f), new Vector3(0.17f, 0.09f, 0.31f), Palette.Black, 0.45f);
            Prim.Box(legL.transform, "Suela", new Vector3(0f, -0.705f, 0.07f), new Vector3(0.18f, 0.025f, 0.32f), Palette.Dark);
            var legR = Prim.Empty(visual, "PiernaR", new Vector3(0.12f, 0.74f, 0f));
            Prim.Box(legR.transform, "Muslo", new Vector3(0f, -0.31f, 0f), new Vector3(0.155f, 0.62f, 0.19f), Palette.SuitDark);
            Prim.Box(legR.transform, "Bajo", new Vector3(0f, -0.545f, 0.01f), new Vector3(0.145f, 0.12f, 0.18f), Palette.Black);
            Prim.Box(legR.transform, "Zapato", new Vector3(0f, -0.66f, 0.07f), new Vector3(0.17f, 0.09f, 0.31f), Palette.Black, 0.45f);
            Prim.Box(legR.transform, "Suela", new Vector3(0f, -0.705f, 0.07f), new Vector3(0.18f, 0.025f, 0.32f), Palette.Dark);
            rig.legL = legL.transform;
            rig.legR = legR.transform;

            // Torso esbelto de persona alta: chaqueta, camisa, corbata y pañuelo.
            var torso = Prim.Empty(visual, "Torso", new Vector3(0f, 1.08f, 0f));
            Prim.Box(torso.transform, "Chaqueta", Vector3.zero, new Vector3(0.46f, 0.64f, 0.31f), Palette.Suit, 0.06f);
            Prim.Box(torso.transform, "Cinturon", new Vector3(0f, -0.3f, 0f), new Vector3(0.48f, 0.055f, 0.33f), Palette.Black);
            Prim.Box(torso.transform, "Camisa", new Vector3(0f, 0.07f, 0.16f), new Vector3(0.17f, 0.44f, 0.02f), Palette.Shirt);
            Prim.Box(torso.transform, "Corbata", new Vector3(0f, 0.02f, 0.177f), new Vector3(0.072f, 0.34f, 0.02f), Palette.Tie);
            Prim.Box(torso.transform, "Nudo", new Vector3(0f, 0.22f, 0.18f), new Vector3(0.09f, 0.07f, 0.025f), Palette.Tie);
            // Estampado de la corbata: pequeños rombos claros en zigzag, como
            // la corbata azul de la foto.
            for (int i = 0; i < 6; i++)
            {
                float py = 0.14f - i * 0.048f;
                float px = (i % 2 == 0) ? -0.014f : 0.014f;
                var dot = Prim.Box(torso.transform, "Estampado" + i, new Vector3(px, py, 0.19f), new Vector3(0.018f, 0.018f, 0.008f), Palette.TieLight);
                dot.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            Prim.Box(torso.transform, "SolapaL", new Vector3(-0.095f, 0.09f, 0.163f), new Vector3(0.055f, 0.38f, 0.02f), Palette.SuitDark).transform.localRotation = Quaternion.Euler(0f, 0f, 11f);
            Prim.Box(torso.transform, "SolapaR", new Vector3(0.095f, 0.09f, 0.163f), new Vector3(0.055f, 0.38f, 0.02f), Palette.SuitDark).transform.localRotation = Quaternion.Euler(0f, 0f, -11f);
            Prim.Box(torso.transform, "Panuelo", new Vector3(0.155f, 0.13f, 0.167f), new Vector3(0.065f, 0.045f, 0.015f), Palette.White);
            Prim.Box(torso.transform, "Boton1", new Vector3(0f, -0.09f, 0.169f), new Vector3(0.032f, 0.032f, 0.02f), Palette.Gold, 0.5f);
            Prim.Box(torso.transform, "Boton2", new Vector3(0f, -0.21f, 0.169f), new Vector3(0.032f, 0.032f, 0.02f), Palette.Gold, 0.5f);
            rig.torso = torso.transform;

            // Hombros estrechos y brazos largos.
            Prim.Box(visual, "HombroL", new Vector3(-0.265f, 1.33f, 0f), new Vector3(0.15f, 0.11f, 0.28f), Palette.Suit);
            Prim.Box(visual, "HombroR", new Vector3(0.265f, 1.33f, 0f), new Vector3(0.15f, 0.11f, 0.28f), Palette.Suit);

            var armL = Prim.Empty(visual, "BrazoL", new Vector3(-0.29f, 1.29f, 0f));
            Prim.Box(armL.transform, "MangaL", new Vector3(0f, -0.23f, 0f), new Vector3(0.13f, 0.48f, 0.15f), Palette.Suit);
            Prim.Box(armL.transform, "PunoL", new Vector3(0f, -0.46f, 0f), new Vector3(0.115f, 0.06f, 0.14f), Palette.Shirt);
            Prim.Ball(armL.transform, "ManoL", new Vector3(0f, -0.53f, 0.005f), new Vector3(0.125f, 0.14f, 0.125f), Palette.Skin, 0.3f);
            var armR = Prim.Empty(visual, "BrazoR", new Vector3(0.29f, 1.29f, 0f));
            Prim.Box(armR.transform, "MangaR", new Vector3(0f, -0.23f, 0f), new Vector3(0.13f, 0.48f, 0.15f), Palette.Suit);
            Prim.Box(armR.transform, "PunoR", new Vector3(0f, -0.46f, 0f), new Vector3(0.115f, 0.06f, 0.14f), Palette.Shirt);
            Prim.Ball(armR.transform, "ManoR", new Vector3(0f, -0.53f, 0.005f), new Vector3(0.125f, 0.14f, 0.125f), Palette.Skin, 0.3f);
            rig.armL = armL.transform;
            rig.armR = armR.transform;

            // Maletín entreabierto con joyas asomando.
            var brief = Prim.Empty(armR.transform, "Maletin", new Vector3(0.03f, -0.6f, 0.02f));
            Prim.Box(brief.transform, "Cuerpo", Vector3.zero, new Vector3(0.34f, 0.24f, 0.13f), Palette.Leather, 0.3f);
            Prim.Box(brief.transform, "Banda", Vector3.zero, new Vector3(0.35f, 0.04f, 0.14f), Palette.Gold, 0.5f);
            Prim.Box(brief.transform, "Asa", new Vector3(0f, 0.14f, 0f), new Vector3(0.14f, 0.05f, 0.05f), Palette.Black);
            Prim.Box(brief.transform, "Cierre", new Vector3(0f, 0.02f, 0.075f), new Vector3(0.06f, 0.06f, 0.02f), Palette.GoldLight, 0.6f);
            Prim.Glow(PrimitiveType.Sphere, brief.transform, "Joya1", new Vector3(-0.09f, 0.13f, 0.01f), new Vector3(0.07f, 0.07f, 0.07f), Palette.GoldLight, 1.6f);
            Prim.Glow(PrimitiveType.Sphere, brief.transform, "Joya2", new Vector3(0.03f, 0.15f, -0.01f), new Vector3(0.055f, 0.055f, 0.055f), Palette.White, 1.2f);
            var crown = Prim.Empty(brief.transform, "Corona", new Vector3(0.11f, 0.14f, 0f));
            Prim.Glow(PrimitiveType.Cylinder, crown.transform, "Aro", Vector3.zero, new Vector3(0.12f, 0.02f, 0.12f), Palette.Gold, 1.8f);
            for (int i = 0; i < 3; i++)
            {
                var spike = Prim.Glow(PrimitiveType.Cube, crown.transform, "Punta" + i, Vector3.zero, new Vector3(0.025f, 0.06f, 0.025f), Palette.GoldLight, 2f);
                spike.transform.localPosition = new Vector3(Mathf.Cos(i * 2.09f) * 0.05f, 0.055f, Mathf.Sin(i * 2.09f) * 0.05f);
            }
            rig.briefcase = brief.transform;

            // ------------------------------------------------------------------
            // Cabeza: la caricatura se juega aquí.
            // Cara alargada, frente alta, cejas pobladas, nariz larga, sonrisa
            // ancha con surcos nasogenianos y pelo canoso peinado hacia atrás.
            // ------------------------------------------------------------------
            var head = Prim.Empty(visual, "Cabeza", new Vector3(0f, 1.54f, 0f));
            Prim.Cyl(head.transform, "Cuello", new Vector3(0f, -0.06f, 0f), 0.06f, 0.24f, Palette.SkinDark, 0.3f);

            // Cara: un solo óvalo alargado; mandíbula y barbilla dentro de la
            // silueta para que no parezca un muñeco de bolas pegadas.
            Prim.Ball(head.transform, "Cara", new Vector3(0f, 0.18f, 0.02f), new Vector3(0.31f, 0.4f, 0.31f), Palette.Skin, 0.38f);
            Prim.Ball(head.transform, "Mandibula", new Vector3(0f, 0.06f, 0.03f), new Vector3(0.28f, 0.24f, 0.27f), Palette.Skin, 0.38f);
            Prim.Ball(head.transform, "Barbilla", new Vector3(0f, 0.005f, 0.11f), new Vector3(0.15f, 0.1f, 0.1f), Palette.Skin, 0.4f);
            Prim.Ball(head.transform, "PomuloL", new Vector3(-0.12f, 0.155f, 0.11f), new Vector3(0.06f, 0.05f, 0.055f), Palette.Skin, 0.38f);
            Prim.Ball(head.transform, "PomuloR", new Vector3(0.12f, 0.155f, 0.11f), new Vector3(0.06f, 0.05f, 0.055f), Palette.Skin, 0.38f);

            // Orejas.
            Prim.Ball(head.transform, "OreL", new Vector3(-0.168f, 0.145f, 0.02f), new Vector3(0.05f, 0.09f, 0.06f), Palette.Skin, 0.35f);
            Prim.Ball(head.transform, "OreR", new Vector3(0.168f, 0.145f, 0.02f), new Vector3(0.05f, 0.09f, 0.06f), Palette.Skin, 0.35f);
            Prim.Ball(head.transform, "OidoL", new Vector3(-0.182f, 0.145f, 0.04f), new Vector3(0.02f, 0.045f, 0.02f), Palette.SkinDark, 0.3f);
            Prim.Ball(head.transform, "OidoR", new Vector3(0.182f, 0.145f, 0.04f), new Vector3(0.02f, 0.045f, 0.02f), Palette.SkinDark, 0.3f);

            // Nariz larga: puente fino, punta redonda y aletas pequeñas.
            var bridge = Prim.Box(head.transform, "PuenteNariz", new Vector3(0f, 0.17f, 0.165f), new Vector3(0.045f, 0.13f, 0.05f), Palette.Skin, 0.35f);
            bridge.transform.localRotation = Quaternion.Euler(-8f, 0f, 0f);
            Prim.Ball(head.transform, "PuntaNariz", new Vector3(0f, 0.1f, 0.19f), new Vector3(0.07f, 0.055f, 0.06f), Palette.Skin, 0.4f);
            Prim.Ball(head.transform, "AletaL", new Vector3(-0.035f, 0.09f, 0.175f), new Vector3(0.028f, 0.025f, 0.03f), Palette.Skin, 0.35f);
            Prim.Ball(head.transform, "AletaR", new Vector3(0.035f, 0.09f, 0.175f), new Vector3(0.028f, 0.025f, 0.03f), Palette.Skin, 0.35f);
            Prim.Box(head.transform, "Tabique", new Vector3(0f, 0.073f, 0.197f), new Vector3(0.026f, 0.012f, 0.018f), Palette.SkinDark, 0.3f);

            // Ojos pequeños, párpado caído, bolsas y cejas pobladas.
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                Prim.Box(head.transform, "Esclerotica" + side, new Vector3(s * 0.075f, 0.215f, 0.174f), new Vector3(0.078f, 0.032f, 0.012f), Palette.White);
                Prim.Box(head.transform, "Iris" + side, new Vector3(s * 0.07f, 0.214f, 0.181f), new Vector3(0.028f, 0.028f, 0.008f), Palette.Wood);
                Prim.Box(head.transform, "Pupila" + side, new Vector3(s * 0.07f, 0.214f, 0.186f), new Vector3(0.013f, 0.019f, 0.006f), Palette.Black);
                var lid = Prim.Box(head.transform, "Parpado" + side, new Vector3(s * 0.075f, 0.229f, 0.177f), new Vector3(0.082f, 0.012f, 0.018f), Palette.Skin, 0.35f);
                lid.transform.localRotation = Quaternion.Euler(0f, 0f, s * -6f);
                Prim.Box(head.transform, "Bolsa" + side, new Vector3(s * 0.075f, 0.196f, 0.178f), new Vector3(0.068f, 0.008f, 0.01f), Palette.SkinDark, 0.3f);
                var crow = Prim.Box(head.transform, "PataGallo" + side, new Vector3(s * 0.118f, 0.217f, 0.163f), new Vector3(0.02f, 0.008f, 0.01f), Palette.SkinDark, 0.3f);
                crow.transform.localRotation = Quaternion.Euler(0f, 0f, s * 25f);
                var brow = Prim.Box(head.transform, "Ceja" + side, new Vector3(s * 0.078f, 0.262f, 0.172f), new Vector3(0.09f, 0.022f, 0.022f), Palette.Brow, 0.25f);
                brow.transform.localRotation = Quaternion.Euler(0f, 0f, s * 6f);
            }

            // Entrecejo y arrugas de la frente.
            Prim.Box(head.transform, "Entrecejo", new Vector3(0f, 0.282f, 0.155f), new Vector3(0.012f, 0.035f, 0.012f), Palette.SkinDark, 0.3f);
            Prim.Box(head.transform, "ArrugaF1", new Vector3(0f, 0.3f, 0.149f), new Vector3(0.12f, 0.007f, 0.01f), Palette.SkinDark, 0.3f);
            Prim.Box(head.transform, "ArrugaF2", new Vector3(0f, 0.318f, 0.14f), new Vector3(0.095f, 0.006f, 0.01f), Palette.SkinDark, 0.3f);

            // Sonrisa ancha: dientes, labios y comisuras levantadas.
            Prim.Box(head.transform, "Dientes", new Vector3(0f, 0.068f, 0.172f), new Vector3(0.12f, 0.02f, 0.012f), Palette.White);
            Prim.Box(head.transform, "Boca", new Vector3(0f, 0.055f, 0.175f), new Vector3(0.128f, 0.012f, 0.01f), Palette.Black);
            Prim.Box(head.transform, "LabioSup", new Vector3(0f, 0.082f, 0.171f), new Vector3(0.11f, 0.008f, 0.012f), Palette.SkinDark, 0.3f);
            Prim.Box(head.transform, "LabioInf", new Vector3(0f, 0.036f, 0.172f), new Vector3(0.09f, 0.016f, 0.012f), Palette.SkinDark, 0.3f);
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                var corner = Prim.Box(head.transform, "Comisura" + side, new Vector3(s * 0.076f, 0.064f, 0.173f), new Vector3(0.034f, 0.011f, 0.01f), Palette.Black);
                corner.transform.localRotation = Quaternion.Euler(0f, 0f, s * 24f);
                var smile = Prim.Box(head.transform, "Pliegue" + side, new Vector3(s * 0.094f, 0.078f, 0.167f), new Vector3(0.03f, 0.008f, 0.01f), Palette.SkinDark, 0.3f);
                smile.transform.localRotation = Quaternion.Euler(0f, 0f, s * 34f);
                // Surco nasogeniano: de la aleta al lado de la boca.
                var fold = Prim.Box(head.transform, "Surco" + side, new Vector3(s * 0.078f, 0.118f, 0.17f), new Vector3(0.012f, 0.08f, 0.012f), Palette.SkinDark, 0.25f);
                fold.transform.localRotation = Quaternion.Euler(0f, 0f, s * -15f);
            }

            // Pelo canoso: casquete sobre la parte alta y trasera, sienes
            // cubiertas y frente despejada.
            Prim.Ball(head.transform, "Pelo", new Vector3(0f, 0.41f, -0.01f), new Vector3(0.34f, 0.22f, 0.34f), Palette.Hair, 0.25f);
            Prim.Ball(head.transform, "PeloAtras", new Vector3(0f, 0.29f, -0.1f), new Vector3(0.32f, 0.3f, 0.2f), Palette.Hair, 0.25f);
            Prim.Box(head.transform, "Nuca", new Vector3(0f, 0.22f, -0.16f), new Vector3(0.26f, 0.18f, 0.07f), Palette.Hair, 0.2f);
            Prim.Ball(head.transform, "SienL", new Vector3(-0.15f, 0.31f, -0.01f), new Vector3(0.08f, 0.24f, 0.18f), Palette.Hair, 0.25f);
            Prim.Ball(head.transform, "SienR", new Vector3(0.15f, 0.31f, -0.01f), new Vector3(0.08f, 0.24f, 0.18f), Palette.Hair, 0.25f);
            Prim.Box(head.transform, "PatillaL", new Vector3(-0.155f, 0.17f, 0.05f), new Vector3(0.022f, 0.1f, 0.05f), Palette.Hair, 0.2f);
            Prim.Box(head.transform, "PatillaR", new Vector3(0.155f, 0.17f, 0.05f), new Vector3(0.022f, 0.1f, 0.05f), Palette.Hair, 0.2f);

            // Gota de sudor: el detalle que vende la caricatura.
            Prim.Glow(PrimitiveType.Sphere, head.transform, "Sudor", new Vector3(0.1f, 0.315f, 0.145f), new Vector3(0.03f, 0.042f, 0.03f), Palette.Blue, 1.2f);
            rig.head = head.transform;

            return root;
        }

        public static GameObject BuildOfficer(Transform parent)
        {
            var root = Prim.Root(parent, "Agente Bigote", Vector3.zero);
            var visual = Prim.Root(root.transform, "Visual", Vector3.zero).transform;
            var rig = root.AddComponent<CharacterRig>();
            rig.visual = visual;
            rig.riding = true;

            // Patinete.
            var scooter = Prim.Root(visual, "Patinete", Vector3.zero).transform;
            Prim.Box(scooter, "Plataforma", new Vector3(0f, 0.33f, 0.02f), new Vector3(0.36f, 0.08f, 0.95f), Palette.White, 0.35f);
            Prim.Box(scooter, "Faldon", new Vector3(0f, 0.44f, 0.42f), new Vector3(0.38f, 0.3f, 0.42f), Palette.Police, 0.3f);
            Prim.Box(scooter, "Trasera", new Vector3(0f, 0.44f, -0.42f), new Vector3(0.36f, 0.24f, 0.3f), Palette.Police, 0.3f);
            Prim.Box(scooter, "Franja", new Vector3(0f, 0.35f, 0.02f), new Vector3(0.37f, 0.03f, 0.96f), Palette.Neon, 0.2f);
            Prim.Box(scooter, "GuardabarrosF", new Vector3(0f, 0.42f, 0.56f), new Vector3(0.3f, 0.05f, 0.28f), Palette.Police, 0.3f);
            var wf = Prim.Empty(scooter, "RuedaF", new Vector3(0f, 0.22f, 0.55f));
            var wfMesh = Prim.Cyl(wf.transform, "GomaF", Vector3.zero, 0.225f, 0.12f, Palette.Black, 0.1f);
            wfMesh.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Cyl(wf.transform, "LlantaF", Vector3.zero, 0.1f, 0.13f, Palette.White, 0.4f).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var wb = Prim.Empty(scooter, "RuedaT", new Vector3(0f, 0.22f, -0.45f));
            var wbMesh = Prim.Cyl(wb.transform, "GomaT", Vector3.zero, 0.225f, 0.12f, Palette.Black, 0.1f);
            wbMesh.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim.Cyl(wb.transform, "LlantaT", Vector3.zero, 0.1f, 0.13f, Palette.White, 0.4f).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            rig.wheelFront = wf.transform;
            rig.wheelBack = wb.transform;

            // Columna, manillar, faro y sirena.
            Prim.Box(scooter, "Columna", new Vector3(0f, 0.72f, 0.5f), new Vector3(0.07f, 0.56f, 0.07f), Palette.Police, 0.35f);
            Prim.Box(scooter, "Manillar", new Vector3(0f, 0.99f, 0.48f), new Vector3(0.56f, 0.06f, 0.06f), Palette.Black);
            Prim.Ball(scooter, "PunoL", new Vector3(-0.27f, 0.99f, 0.48f), new Vector3(0.08f, 0.08f, 0.11f), Palette.Black);
            Prim.Ball(scooter, "PunoR", new Vector3(0.27f, 0.99f, 0.48f), new Vector3(0.08f, 0.08f, 0.11f), Palette.Black);
            Prim.Cyl(scooter, "Espejo", new Vector3(0.24f, 1.1f, 0.5f), 0.05f, 0.02f, Palette.White, 0.5f);
            Prim.Glow(PrimitiveType.Sphere, scooter, "Faro", new Vector3(0f, 0.7f, 0.66f), new Vector3(0.1f, 0.1f, 0.06f), Palette.WarmWhite, 2.6f);
            Prim.Box(scooter, "Mastil", new Vector3(0f, 1.08f, 0.52f), new Vector3(0.04f, 0.18f, 0.04f), Palette.Black);
            var siren = Prim.Root(scooter, "Sirena", new Vector3(0f, 1.19f, 0.52f));
            Prim.Glow(PrimitiveType.Cube, siren.transform, "Rojo", new Vector3(-0.06f, 0f, 0f), new Vector3(0.11f, 0.06f, 0.08f), Palette.Red, 3f);
            Prim.Glow(PrimitiveType.Cube, siren.transform, "Azul", new Vector3(0.06f, 0f, 0f), new Vector3(0.11f, 0.06f, 0.08f), Palette.Blue, 3f);
            rig.sirenRed = siren.transform.Find("Rojo").gameObject;
            rig.sirenBlue = siren.transform.Find("Azul").gameObject;

            // Agente rechoncho sobre la plataforma.
            var body = Prim.Empty(visual, "Agente", new Vector3(0f, 0.4f, 0.02f));
            Prim.Box(body.transform, "BotaL", new Vector3(-0.12f, 0.03f, 0f), new Vector3(0.15f, 0.16f, 0.24f), Palette.Black);
            Prim.Box(body.transform, "BotaR", new Vector3(0.12f, 0.03f, 0f), new Vector3(0.15f, 0.16f, 0.24f), Palette.Black);
            Prim.Box(body.transform, "PantalonL", new Vector3(-0.12f, 0.18f, 0f), new Vector3(0.16f, 0.2f, 0.2f), Palette.PoliceDark);
            Prim.Box(body.transform, "PantalonR", new Vector3(0.12f, 0.18f, 0f), new Vector3(0.16f, 0.2f, 0.2f), Palette.PoliceDark);
            // Tripa: la silueta redonda es la mitad del personaje.
            Prim.Ball(body.transform, "Tripa", new Vector3(0f, 0.46f, 0.01f), new Vector3(0.54f, 0.52f, 0.48f), Palette.Police);
            Prim.Box(body.transform, "Chaleco", new Vector3(0f, 0.48f, 0.01f), new Vector3(0.56f, 0.34f, 0.5f), Palette.Neon, 0.3f);
            Prim.Box(body.transform, "TiraL", new Vector3(0f, 0.58f, 0.012f), new Vector3(0.4f, 0.035f, 0.51f), Palette.White);
            Prim.Box(body.transform, "TiraR", new Vector3(0f, 0.4f, 0.012f), new Vector3(0.4f, 0.035f, 0.51f), Palette.White);
            Prim.Box(body.transform, "Cinturon", new Vector3(0f, 0.26f, 0.01f), new Vector3(0.5f, 0.07f, 0.45f), Palette.Black);
            Prim.Box(body.transform, "Hebilla", new Vector3(0f, 0.26f, 0.235f), new Vector3(0.08f, 0.06f, 0.02f), Palette.Gold, 0.5f);
            Prim.Box(body.transform, "Placa", new Vector3(-0.14f, 0.56f, 0.26f), new Vector3(0.08f, 0.1f, 0.02f), Palette.GoldLight, 0.6f);

            // Brazos hacia el manillar.
            var armL = Prim.Empty(body.transform, "BrazoL", new Vector3(-0.26f, 0.62f, 0.02f));
            var al = Prim.Box(armL.transform, "Manga", new Vector3(0f, -0.2f, 0.05f), new Vector3(0.13f, 0.42f, 0.13f), Palette.Police);
            al.transform.localRotation = Quaternion.Euler(-38f, 0f, 0f);
            Prim.Ball(armL.transform, "Mano", new Vector3(0f, -0.38f, 0.16f), new Vector3(0.12f, 0.12f, 0.12f), Palette.Skin);
            var armR = Prim.Empty(body.transform, "BrazoR", new Vector3(0.26f, 0.62f, 0.02f));
            var ar = Prim.Box(armR.transform, "Manga", new Vector3(0f, -0.2f, 0.05f), new Vector3(0.13f, 0.42f, 0.13f), Palette.Police);
            ar.transform.localRotation = Quaternion.Euler(-38f, 0f, 0f);
            Prim.Ball(armR.transform, "Mano", new Vector3(0f, -0.38f, 0.16f), new Vector3(0.12f, 0.12f, 0.12f), Palette.Skin);

            // Cabeza con casco y bigote enorme.
            var head = Prim.Empty(body.transform, "Cabeza", new Vector3(0f, 0.87f, 0.02f));
            Prim.Ball(head.transform, "Cara", new Vector3(0f, 0.14f, 0f), new Vector3(0.32f, 0.34f, 0.3f), Palette.Skin);
            Prim.Ball(head.transform, "Ore1", new Vector3(-0.165f, 0.12f, 0f), new Vector3(0.07f, 0.1f, 0.08f), Palette.Skin);
            Prim.Ball(head.transform, "Ore2", new Vector3(0.165f, 0.12f, 0f), new Vector3(0.07f, 0.1f, 0.08f), Palette.Skin);
            Prim.Ball(head.transform, "Nariz", new Vector3(0f, 0.12f, 0.15f), new Vector3(0.11f, 0.11f, 0.12f), Palette.SkinDark);
            Prim.Box(head.transform, "OjoBL", new Vector3(-0.075f, 0.18f, 0.14f), new Vector3(0.08f, 0.055f, 0.03f), Palette.White);
            Prim.Box(head.transform, "OjoBR", new Vector3(0.075f, 0.18f, 0.14f), new Vector3(0.08f, 0.055f, 0.03f), Palette.White);
            Prim.Box(head.transform, "PupL", new Vector3(-0.07f, 0.18f, 0.155f), new Vector3(0.033f, 0.042f, 0.02f), Palette.Black);
            Prim.Box(head.transform, "PupR", new Vector3(0.08f, 0.18f, 0.155f), new Vector3(0.033f, 0.042f, 0.02f), Palette.Black);
            var browL = Prim.Box(head.transform, "CejaL", new Vector3(-0.075f, 0.235f, 0.148f), new Vector3(0.095f, 0.03f, 0.03f), Palette.Hair);
            browL.transform.localRotation = Quaternion.Euler(0f, 0f, 14f);
            var browR = Prim.Box(head.transform, "CejaR", new Vector3(0.075f, 0.235f, 0.148f), new Vector3(0.095f, 0.03f, 0.03f), Palette.Hair);
            browR.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
            // Mostacho de dos mitades, la firma del agente.
            var mL = Prim.Box(head.transform, "BigoteL", new Vector3(-0.065f, 0.035f, 0.17f), new Vector3(0.15f, 0.055f, 0.05f), Palette.Hair);
            mL.transform.localRotation = Quaternion.Euler(0f, 0f, 10f);
            var mR = Prim.Box(head.transform, "BigoteR", new Vector3(0.065f, 0.035f, 0.17f), new Vector3(0.15f, 0.055f, 0.05f), Palette.Hair);
            mR.transform.localRotation = Quaternion.Euler(0f, 0f, -10f);
            Prim.Box(head.transform, "Boca", new Vector3(0f, -0.015f, 0.16f), new Vector3(0.09f, 0.02f, 0.02f), Palette.Black);
            // Casco blanco con visera y banda.
            Prim.Ball(head.transform, "Casco", new Vector3(0f, 0.29f, 0f), new Vector3(0.35f, 0.24f, 0.34f), Palette.White, 0.4f);
            Prim.Box(head.transform, "Banda", new Vector3(0f, 0.24f, 0f), new Vector3(0.36f, 0.045f, 0.35f), Palette.Black);
            Prim.Box(head.transform, "Visera", new Vector3(0f, 0.255f, 0.17f), new Vector3(0.34f, 0.03f, 0.16f), Palette.Black);
            Prim.Box(head.transform, "Aireador", new Vector3(0f, 0.34f, 0.03f), new Vector3(0.12f, 0.05f, 0.3f), Palette.Black);

            return root;
        }
    }

    /// <summary>Anima piernas, brazos, ruedas y sirena sin animaciones externas.</summary>
    public class CharacterRig : MonoBehaviour
    {
        public Transform visual;
        public Transform legL;
        public Transform legR;
        public Transform armL;
        public Transform armR;
        public Transform head;
        public Transform torso;
        public Transform briefcase;
        public Transform wheelFront;
        public Transform wheelBack;
        public GameObject sirenRed;
        public GameObject sirenBlue;
        public bool riding;
        public float bob = 0.045f;

        float phase;
        public float runScale = 1f;

        void Update()
        {
            float t = Time.time;
            if (riding)
            {
                float spin = (t * 620f) % 360f;
                if (wheelFront != null) wheelFront.localRotation = Quaternion.Euler(spin, 0f, 0f);
                if (wheelBack != null) wheelBack.localRotation = Quaternion.Euler(spin, 0f, 0f);
                if (visual != null)
                {
                    visual.localPosition = new Vector3(0f, Mathf.Sin(t * 17f) * 0.012f, 0f);
                }
                if (sirenRed != null)
                {
                    bool on = Mathf.Repeat(t * 4.2f, 1f) < 0.5f;
                    sirenRed.SetActive(on);
                    if (sirenBlue != null) sirenBlue.SetActive(!on);
                }
                return;
            }

            float k = Mathf.Clamp01(runScale);
            phase += Time.deltaTime * 10.5f * k;
            float swing = Mathf.Sin(phase) * 36f * k;
            if (legL != null) legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (legR != null) legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (armL != null) armL.localRotation = Quaternion.Euler(-swing * 0.8f, 0f, 0f);
            if (armR != null) armR.localRotation = Quaternion.Euler(swing * 0.55f, 0f, 0f);
            if (briefcase != null)
            {
                briefcase.localRotation = Quaternion.Euler(-swing * 0.35f, 0f, Mathf.Sin(phase * 0.41f) * 5f * k);
            }
            if (torso != null) torso.localRotation = Quaternion.Euler(0f, Mathf.Sin(phase) * 4f * k, 0f);
            if (head != null)
            {
                head.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 0.9f) * 14f * k, Mathf.Sin(t * 0.45f) * 3f * k);
            }
            if (visual != null)
            {
                visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(phase)) * bob * k, 0f);
            }
        }
    }
}
