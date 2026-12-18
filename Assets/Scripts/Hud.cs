using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Maletin
{
    /// <summary>Interfaz completa creada en tiempo de ejecución (uGUI).</summary>
    public class Hud : MonoBehaviour
    {
        Font font;
        Canvas canvas;
        RectTransform canvasRect;
        Camera cam;
        GameManager game;

        Text lootMain;
        Text lootSub;
        Text speedText;
        Text heatLabel;
        RectTransform heatFill;
        Image heatFillImage;
        Image flash;
        Text toast;
        Text powerText;

        GameObject titlePanel;
        Text titlePrompt;
        GameObject overPanel;
        Text overTitle;
        Text overStats;
        Text overHeadline;
        Text overBest;
        Text overPrompt;
        Text hint;

        GameObject gameHud;
        GameObject tutorialPanel;
        Text tutorialKicker;
        Text tutorialTitle;
        Text tutorialSubtitle;
        Text tutorialPrompt;
        Text coach;
        Image coachBg;
        readonly List<GameObject> tutorialPages = new List<GameObject>();
        readonly List<Image> tutorialDots = new List<Image>();
        readonly List<TutPage> tutorialData = new List<TutPage>();
        int tutorialPage;
        float coachTimer;

        class TutRow
        {
            public Color chip;
            public string badge;
            public Color badgeColor;
            public string name;
            public string desc;
        }

        class TutPage
        {
            public string title;
            public string subtitle;
            public string leftHead;
            public string rightHead;
            public readonly List<TutRow> left = new List<TutRow>();
            public readonly List<TutRow> right = new List<TutRow>();
        }

        readonly List<Text> popPool = new List<Text>();
        readonly List<float> popLife = new List<float>();
        readonly List<Vector3> popAnchor = new List<Vector3>();
        int popCursor;

        float toastTimer;
        float flashAlpha;
        float overAt;
        bool overPending;
        float overRevealAt;
        int pendingScore;
        int pendingLoot;
        int pendingEuros;
        int pendingHits;
        string pendingHeadline = "";

        public void Init(GameManager manager)
        {
            game = manager;
            cam = Camera.main;
            font = LoadFont();
            BuildCanvas();
            BuildHud();
            BuildTitle();
            BuildTutorial();
            BuildGameOver();
            ResetHud();
        }

        static Font LoadFont()
        {
            Font f = null;
            try
            {
                f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            catch
            {
                f = null;
            }
            if (f == null)
            {
                f = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial", "Helvetica" }, 32);
            }
            return f;
        }

        void BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasRect = (RectTransform)go.transform;
        }

        Text MakeText(
            Transform parent,
            string name,
            string content,
            int size,
            Color color,
            TextAnchor align,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 pos,
            Vector2 sizeDelta,
            bool bold = false,
            bool italic = false)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.AddComponent<Text>();
            t.font = font;
            t.text = content;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyle.Bold : (italic ? FontStyle.Italic : FontStyle.Normal);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.supportRichText = true;
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.62f);
            sh.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        static Image MakeImage(
            Transform parent,
            string name,
            Color color,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 pos,
            Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        Image MakeFullImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        void BuildHud()
        {
            var hudGo = new GameObject("JuegoHUD", typeof(RectTransform));
            hudGo.transform.SetParent(canvas.transform, false);
            var hrt = (RectTransform)hudGo.transform;
            hrt.anchorMin = Vector2.zero;
            hrt.anchorMax = Vector2.one;
            hrt.offsetMin = Vector2.zero;
            hrt.offsetMax = Vector2.zero;
            gameHud = hudGo;

            var root = hudGo.transform;
            var tl = new Vector2(0f, 1f);
            var tr = new Vector2(1f, 1f);
            var tc = new Vector2(0.5f, 1f);
            var bl = new Vector2(0f, 0f);
            var br = new Vector2(1f, 0f);

            // Tarjeta de botín (arriba a la izquierda).
            var card = MakeImage(root, "BotinCard", new Color(0.06f, 0.05f, 0.09f, 0.62f), tl, new Vector2(0f, 1f), new Vector2(24f, -18f), new Vector2(340f, 96f));
            MakeImage(root, "BotinAcento", Palette.Gold, tl, new Vector2(0f, 1f), new Vector2(24f, -18f), new Vector2(5f, 96f));
            MakeText(root, "BotinLabel", "BOTÍN", 18, Palette.GoldLight, TextAnchor.UpperLeft, tl, new Vector2(0f, 1f), new Vector2(44f, -24f), new Vector2(300f, 24f), true);
            lootMain = MakeText(root, "BotinMain", "0 €", 42, Palette.White, TextAnchor.UpperLeft, tl, new Vector2(0f, 1f), new Vector2(44f, -42f), new Vector2(300f, 52f), true);
            lootSub = MakeText(root, "BotinSub", "0 joyas", 18, Palette.Beige, TextAnchor.UpperLeft, tl, new Vector2(0f, 1f), new Vector2(44f, -88f), new Vector2(300f, 24f));

            // Persecución (arriba a la derecha).
            heatLabel = MakeText(root, "Persecucion", "PERSECUCIÓN", 18, Palette.WarmWhite, TextAnchor.UpperRight, tr, new Vector2(1f, 1f), new Vector2(-28f, -20f), new Vector2(320f, 24f), true);
            MakeImage(root, "BarraFondo", new Color(0.05f, 0.04f, 0.08f, 0.78f), tr, new Vector2(1f, 1f), new Vector2(-28f, -46f), new Vector2(300f, 18f));
            heatFillImage = MakeImage(root, "BarraRelleno", Palette.Gold, tr, new Vector2(0f, 1f), new Vector2(-326f, -49f), new Vector2(0f, 12f));
            heatFill = (RectTransform)heatFillImage.transform;
            speedText = MakeText(root, "Velocidad", "0 km/h", 18, Palette.Beige, TextAnchor.UpperRight, tr, new Vector2(1f, 1f), new Vector2(-28f, -70f), new Vector2(300f, 24f));

            // Aviso central.
            toast = MakeText(root, "Toast", "", 32, Palette.GoldLight, TextAnchor.MiddleCenter, tc, new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(1000f, 48f), true);
            toast.color = new Color(1f, 1f, 1f, 0f);

            // Indicador de power-up (abajo a la derecha).
            powerText = MakeText(root, "Power", "", 22, Palette.Teal, TextAnchor.LowerRight, br, new Vector2(1f, 0f), new Vector2(-28f, 46f), new Vector2(420f, 30f), true);

            // Aviso contextual de obstáculo nuevo (bajo el toast).
            coachBg = MakeImage(root, "CoachFondo", new Color(0.05f, 0.04f, 0.08f, 0f), tc, new Vector2(0.5f, 1f), new Vector2(0f, -198f), new Vector2(780f, 44f));
            coach = MakeText(root, "Coach", "", 23, Palette.GoldLight, TextAnchor.MiddleCenter, tc, new Vector2(0.5f, 1f), new Vector2(0f, -198f), new Vector2(780f, 44f), true);
            coach.color = new Color(1f, 1f, 1f, 0f);

            // Ayuda de controles (abajo a la izquierda).
            hint = MakeText(root, "Hint", "A / D  carril    ·    ESPACIO  saltar    ·    S  deslizarse", 19, new Color(0.95f, 0.93f, 0.88f, 0.78f), TextAnchor.LowerLeft, bl, new Vector2(0f, 0f), new Vector2(28f, 18f), new Vector2(560f, 28f));

            // Destello rojo al recibir un golpe.
            flash = MakeFullImage(root, "Flash", new Color(0.85f, 0.15f, 0.12f, 0f));

            // Textos flotantes de botín.
            for (int i = 0; i < 10; i++)
            {
                var p = MakeText(root, "Pop" + i, "", 26, Palette.GoldLight, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 36f), true);
                p.color = new Color(1f, 0.9f, 0.5f, 0f);
                popPool.Add(p);
                popLife.Add(0f);
                popAnchor.Add(Vector3.zero);
            }
        }

        void BuildTitle()
        {
            var tc = new Vector2(0.5f, 0.5f);
            titlePanel = new GameObject("Titulo", typeof(RectTransform));
            titlePanel.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)titlePanel.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            MakeFullImage(titlePanel.transform, "Velo", new Color(0.05f, 0.04f, 0.08f, 0.58f));
            MakeImage(titlePanel.transform, "Banda", new Color(0.06f, 0.05f, 0.09f, 0.72f), tc, tc, Vector2.zero, new Vector2(1280f, 480f));

            MakeText(titlePanel.transform, "Ante", "UNA ESCAPADA DE", 24, Palette.GoldLight, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 150f), new Vector2(900f, 34f), true);
            var title = MakeText(titlePanel.transform, "TituloGrande", "MALETÍN DE ESTADO", 92, Palette.Gold, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 72f), new Vector2(1200f, 110f), true);
            title.gameObject.AddComponent<Outline>().effectColor = new Color(0.16f, 0.09f, 0.02f, 0.9f);
            MakeText(titlePanel.transform, "Subtitulo", "El Expresidente y el Agente Bigote", 30, Palette.White, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 4f), new Vector2(900f, 40f), true);

            MakeText(
                titlePanel.transform,
                "Objetivo",
                "Esquiva patrullas, churrerías y terrazas  ·  salta contenedores y obras  ·  deslízate bajo pancartas y tendederos",
                22,
                Palette.Beige,
                TextAnchor.MiddleCenter,
                tc,
                tc,
                new Vector2(0f, -52f),
                new Vector2(1100f, 34f));
            MakeText(
                titlePanel.transform,
                "Aviso",
                "Cada joya sube un poco la persecución y cada golpe la dispara. A los cuatro, el Agente Bigote te alcanza.",
                22,
                Palette.Beige,
                TextAnchor.MiddleCenter,
                tc,
                tc,
                new Vector2(0f, -90f),
                new Vector2(1100f, 34f));

            MakeText(titlePanel.transform, "Teclas", "A / D  carril      ·      ESPACIO  saltar      ·      S  deslizarse", 24, Palette.WarmWhite, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, -146f), new Vector2(1100f, 34f), true);
            titlePrompt = MakeText(titlePanel.transform, "Empezar", "PULSA ESPACIO PARA ESCAPAR", 34, Palette.GoldLight, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, -192f), new Vector2(1100f, 46f), true);
            MakeText(titlePanel.transform, "TutorialOtra", "T  ·  VOLVER A VER EL TUTORIAL", 20, Palette.Beige, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, -228f), new Vector2(900f, 26f), true);
        }

        void BuildTutorial()
        {
            var c = new Vector2(0.5f, 0.5f);
            tutorialPanel = new GameObject("Tutorial", typeof(RectTransform));
            tutorialPanel.transform.SetParent(canvas.transform, false);
            var root = (RectTransform)tutorialPanel.transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            MakeFullImage(tutorialPanel.transform, "Velo", new Color(0.04f, 0.03f, 0.06f, 0.81f));
            MakeImage(tutorialPanel.transform, "Tarjeta", new Color(0.055f, 0.045f, 0.085f, 0.94f), c, c, new Vector2(0f, 8f), new Vector2(1180f, 660f));
            MakeImage(tutorialPanel.transform, "FiloSup", Palette.Gold, c, c, new Vector2(0f, 335f), new Vector2(1180f, 6f));
            MakeImage(tutorialPanel.transform, "FiloInf", new Color(0.85f, 0.68f, 0.35f, 0.35f), c, c, new Vector2(0f, -321f), new Vector2(1180f, 2f));

            tutorialKicker = MakeText(tutorialPanel.transform, "Pagina", "", 20, Palette.GoldLight, TextAnchor.MiddleCenter, c, c, new Vector2(0f, 290f), new Vector2(900f, 26f), true);
            tutorialTitle = MakeText(tutorialPanel.transform, "TituloTutorial", "", 46, Palette.White, TextAnchor.MiddleCenter, c, c, new Vector2(0f, 242f), new Vector2(1040f, 56f), true);
            tutorialSubtitle = MakeText(tutorialPanel.transform, "SubTutorial", "", 22, Palette.Beige, TextAnchor.MiddleCenter, c, c, new Vector2(0f, 200f), new Vector2(1040f, 30f));
            MakeImage(tutorialPanel.transform, "Separador", new Color(0.91f, 0.71f, 0.29f, 0.28f), c, c, new Vector2(0f, 176f), new Vector2(1040f, 2f));

            tutorialData.AddRange(TutorialData());
            for (int i = 0; i < tutorialData.Count; i++)
            {
                var pageGo = new GameObject("Pagina" + (i + 1), typeof(RectTransform));
                pageGo.transform.SetParent(tutorialPanel.transform, false);
                var prt = (RectTransform)pageGo.transform;
                prt.anchorMin = c;
                prt.anchorMax = c;
                prt.pivot = c;
                prt.anchoredPosition = Vector2.zero;
                prt.sizeDelta = new Vector2(1180f, 660f);
                BuildTutorialPage(pageGo.transform, tutorialData[i]);
                pageGo.SetActive(false);
                tutorialPages.Add(pageGo);
            }

            for (int i = 0; i < tutorialData.Count; i++)
            {
                var dot = MakeImage(
                    tutorialPanel.transform,
                    "Punto" + i,
                    new Color(1f, 1f, 1f, 0.22f),
                    c,
                    c,
                    new Vector2((i - (tutorialData.Count - 1) * 0.5f) * 30f, -244f),
                    new Vector2(14f, 14f));
                tutorialDots.Add(dot);
            }

            MakeText(
                tutorialPanel.transform,
                "Nav",
                "←  ANTERIOR   ·   ESPACIO  SIGUIENTE   ·   ESC  SALTAR",
                17,
                new Color(0.79f, 0.75f, 0.68f, 0.85f),
                TextAnchor.MiddleLeft,
                c,
                new Vector2(0f, 0.5f),
                new Vector2(-560f, -282f),
                new Vector2(580f, 26f));
            tutorialPrompt = MakeText(
                tutorialPanel.transform,
                "Siguiente",
                "",
                22,
                Palette.GoldLight,
                TextAnchor.MiddleRight,
                c,
                new Vector2(1f, 0.5f),
                new Vector2(560f, -282f),
                new Vector2(520f, 30f),
                true);

            tutorialPanel.SetActive(false);
        }

        void BuildTutorialPage(Transform parent, TutPage page)
        {
            bool columns = !string.IsNullOrEmpty(page.leftHead) || !string.IsNullOrEmpty(page.rightHead);
            if (columns)
            {
                if (!string.IsNullOrEmpty(page.leftHead))
                {
                    ColumnHead(parent, -272f, page.leftHead, Palette.GoldLight);
                }
                if (!string.IsNullOrEmpty(page.rightHead))
                {
                    ColumnHead(parent, 272f, page.rightHead, new Color(1f, 0.68f, 0.40f));
                }
                for (int i = 0; i < page.left.Count; i++)
                {
                    MakeTutRow(parent, -272f, 84f - i * 110f, 512f, 100f, page.left[i], false);
                }
                for (int i = 0; i < page.right.Count; i++)
                {
                    MakeTutRow(parent, 272f, 84f - i * 110f, 512f, 100f, page.right[i], false);
                }
            }
            else
            {
                for (int i = 0; i < page.left.Count; i++)
                {
                    MakeTutRow(parent, 0f, 104f - i * 92f, 1040f, 82f, page.left[i], true);
                }
            }
        }

        void ColumnHead(Transform parent, float x, string text, Color color)
        {
            var c = new Vector2(0.5f, 0.5f);
            MakeImage(parent, "Cabecera", new Color(0.09f, 0.08f, 0.12f, 0.9f), c, c, new Vector2(x, 144f), new Vector2(512f, 42f));
            MakeImage(parent, "CabeceraFilo", color, c, c, new Vector2(x - 253f, 144f), new Vector2(6f, 42f));
            MakeText(parent, "CabeceraTexto", text, 24, color, TextAnchor.MiddleCenter, c, c, new Vector2(x, 144f), new Vector2(490f, 34f), true);
        }

        void MakeTutRow(Transform parent, float x, float y, float width, float height, TutRow row, bool badge)
        {
            var c = new Vector2(0.5f, 0.5f);
            float left = x - width * 0.5f;
            MakeImage(parent, "Fila", new Color(0.09f, 0.08f, 0.12f, 0.78f), c, c, new Vector2(x, y), new Vector2(width, height));
            MakeImage(parent, "FilaFilo", row.chip, c, c, new Vector2(left + 3f, y), new Vector2(6f, height));
            MakeImage(parent, "IconoFondo", new Color(0.04f, 0.035f, 0.06f, 0.9f), c, c, new Vector2(left + 42f, y), new Vector2(58f, 58f));
            MakeImage(parent, "Icono", row.chip, c, c, new Vector2(left + 42f, y), new Vector2(44f, 44f));

            float textX = left + 82f;
            float nameY = badge ? y + 16f : y + 26f;
            float descY = badge ? y - 16f : y - 16f;
            float nameWidth = width - (badge ? 270f : 120f);
            float descWidth = width - (badge ? 270f : 120f);
            MakeText(
                parent,
                "Nombre",
                row.name,
                badge ? 26 : 24,
                Palette.White,
                TextAnchor.MiddleLeft,
                c,
                new Vector2(0f, 0.5f),
                new Vector2(textX, nameY),
                new Vector2(nameWidth, 32f),
                true);
            MakeText(
                parent,
                "Detalle",
                row.desc,
                badge ? 19 : 18,
                Palette.Beige,
                TextAnchor.MiddleLeft,
                c,
                new Vector2(0f, 0.5f),
                new Vector2(textX, descY),
                new Vector2(descWidth, badge ? 26f : 44f));

            if (badge && !string.IsNullOrEmpty(row.badge))
            {
                MakeImage(parent, "TeclaFondo", new Color(0.04f, 0.035f, 0.06f, 0.92f), c, c, new Vector2(x + width * 0.5f - 94f, y), new Vector2(164f, 42f));
                MakeText(parent, "Tecla", row.badge, 21, row.badgeColor, TextAnchor.MiddleCenter, c, c, new Vector2(x + width * 0.5f - 94f, y), new Vector2(156f, 30f), true);
            }
        }

        static List<TutPage> TutorialData()
        {
            var pages = new List<TutPage>();

            var p1 = new TutPage
            {
                title = "CÓMO SE JUEGA",
                subtitle = "El Expresidente huye con el maletín. Tú controlas sus tres carriles."
            };
            p1.left.Add(new TutRow { chip = Palette.Teal, badge = "A / D", badgeColor = Palette.Teal, name = "Cambiar de carril", desc = "Muévete entre los tres carriles. También con ← y →." });
            p1.left.Add(new TutRow { chip = Palette.Gold, badge = "ESPACIO", badgeColor = Palette.Gold, name = "Saltar", desc = "Salta por encima de lo que te bloquea el paso." });
            p1.left.Add(new TutRow { chip = Palette.Orange, badge = "S", badgeColor = Palette.Orange, name = "Deslizarse", desc = "Pasa por debajo de pancartas, tendederos y palomas." });
            p1.left.Add(new TutRow { chip = Palette.GoldLight, badge = "OBJETIVO", badgeColor = Palette.GoldLight, name = "Llega lo más lejos posible", desc = "Cada joya suma euros al botín y puntos al récord." });
            pages.Add(p1);

            var p2 = new TutPage
            {
                title = "JOYAS Y POWER-UPS",
                subtitle = "Todo lo que brilla por la calle está de tu parte.",
                leftHead = "JOYAS  ·  BOTÍN",
                rightHead = "POWER-UPS  ·  VENTAJAS"
            };
            p2.left.Add(new TutRow { chip = Palette.GoldLight, name = "Anillo", desc = "La joya más común: +120 €." });
            p2.left.Add(new TutRow { chip = Palette.Cream, name = "Collar", desc = "Vale más que un anillo: +650 €." });
            p2.left.Add(new TutRow { chip = Palette.Gold, name = "Corona", desc = "Flota alta: salta con ESPACIO. +2 600 €." });
            p2.right.Add(new TutRow { chip = Palette.Red, name = "Imán de joyas", desc = "Durante 9 s atrae todas las joyas cercanas." });
            p2.right.Add(new TutRow { chip = Palette.Gold, name = "Indulto", desc = "Escudo de un golpe: te perdona un choque." });
            pages.Add(p2);

            var p3 = new TutPage
            {
                title = "CAMBIA DE CARRIL",
                subtitle = "Pulsa A / D (o ← →) para esquivar lo que ocupa tu carril."
            };
            p3.left.Add(new TutRow { chip = Palette.Police, badge = "A / D", badgeColor = Palette.Teal, name = "Patrulla", desc = "Coche de policía con sirena. No es un taxi: esquívalo." });
            p3.left.Add(new TutRow { chip = Palette.Wood, badge = "A / D", badgeColor = Palette.Teal, name = "Churrería", desc = "Puesto con sombrilla y churros. Rodea por otro carril." });
            p3.left.Add(new TutRow { chip = Palette.Terracotta, badge = "A / D", badgeColor = Palette.Teal, name = "Terraza", desc = "Mesas, sillas y sombrilla. No la atropelles." });
            p3.left.Add(new TutRow { chip = Palette.Neon, badge = "A / D", badgeColor = Palette.Teal, name = "Turista con selfi", desc = "Mira el móvil, no la calle. Pasa a su lado." });
            pages.Add(p3);

            var p4 = new TutPage
            {
                title = "SALTA O DESLÍZATE",
                subtitle = "Cada obstáculo pide una acción distinta. Fíjate en su altura.",
                leftHead = "SALTA  ·  ESPACIO",
                rightHead = "DESLÍZATE  ·  S"
            };
            p4.left.Add(new TutRow { chip = Palette.Trash, name = "Contenedor", desc = "Alto y ancho: salta por encima." });
            p4.left.Add(new TutRow { chip = Palette.Orange, name = "Obras", desc = "Barrera y conos: salta." });
            p4.left.Add(new TutRow { chip = Palette.Police, name = "Moto aparcada", desc = "Salta por encima de ella." });
            p4.right.Add(new TutRow { chip = Palette.Red, name = "Pancarta", desc = "Cuelga a media altura: agáchate." });
            p4.right.Add(new TutRow { chip = Palette.Cream, name = "Tendedero", desc = "Ropa tendida: pasa por debajo." });
            p4.right.Add(new TutRow { chip = Palette.Sidewalk, name = "Palomas", desc = "Vuelan bajo: deslízate." });
            pages.Add(p4);

            var p5 = new TutPage
            {
                title = "PERSECUCIÓN",
                subtitle = "El Agente Bigote te pisa los talones. La barra de arriba a la derecha lo mide."
            };
            p5.left.Add(new TutRow { chip = Palette.Red, badge = "0 - 100 %", badgeColor = Palette.Red, name = "Barra de persecución", desc = "Cuanto más llena, más cerca está el Agente Bigote." });
            p5.left.Add(new TutRow { chip = Palette.Orange, badge = "+27 %", badgeColor = Palette.Orange, name = "Cada golpe acerca", desc = "A los cuatro choques te arresta. No hay quinta oportunidad." });
            p5.left.Add(new TutRow { chip = Palette.Gold, badge = "CALOR", badgeColor = Palette.Gold, name = "Las joyas también cantan", desc = "Cada joya sube un poco la barra; se enfría muy despacio." });
            p5.left.Add(new TutRow { chip = Palette.Teal, badge = "AYUDA", badgeColor = Palette.Teal, name = "Imán e indulto", desc = "El imán atrae joyas; el indulto perdona un golpe." });
            pages.Add(p5);

            return pages;
        }

        void BuildGameOver()
        {
            var tc = new Vector2(0.5f, 0.5f);
            overPanel = new GameObject("Final", typeof(RectTransform));
            overPanel.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)overPanel.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            MakeFullImage(overPanel.transform, "Velo", new Color(0.07f, 0.02f, 0.03f, 0.72f));
            MakeImage(overPanel.transform, "Tarjeta", new Color(0.06f, 0.05f, 0.09f, 0.86f), tc, tc, new Vector2(0f, -8f), new Vector2(900f, 440f));
            MakeImage(overPanel.transform, "Filo", Palette.Red, tc, tc, new Vector2(0f, 212f), new Vector2(900f, 8f));

            overTitle = MakeText(overPanel.transform, "Titulo", "TE HAN PILLADO", 78, Palette.Red, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 146f), new Vector2(1100f, 90f), true);
            overStats = MakeText(overPanel.transform, "Datos", "", 32, Palette.White, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 64f), new Vector2(1100f, 44f), true);
            overHeadline = MakeText(overPanel.transform, "Titular", "", 28, Palette.GoldLight, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, 4f), new Vector2(820f, 80f), false, true);
            overBest = MakeText(overPanel.transform, "Record", "", 24, Palette.Beige, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, -68f), new Vector2(900f, 34f), true);
            overPrompt = MakeText(overPanel.transform, "Reiniciar", "PULSA R PARA ESCAPAR OTRA VEZ", 32, Palette.GoldLight, TextAnchor.MiddleCenter, tc, tc, new Vector2(0f, -150f), new Vector2(1100f, 44f), true);
        }

        // ------------------------------------------------------------------
        // API para GameManager
        // ------------------------------------------------------------------

        void SetGameHudVisible(bool visible)
        {
            if (gameHud != null) gameHud.SetActive(visible);
        }

        public void ShowTitle()
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            SetGameHudVisible(false);
            titlePanel.SetActive(true);
            overPanel.SetActive(false);
            overPending = false;
            if (hint != null) hint.color = new Color(0.95f, 0.93f, 0.88f, 0.78f);
        }

        public void HideTitle()
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            SetGameHudVisible(true);
            titlePanel.SetActive(false);
            overPanel.SetActive(false);
            overPending = false;
        }

        // ------------------------------------------------------------------
        // Tutorial de páginas
        // ------------------------------------------------------------------

        public void ShowTutorial()
        {
            SetGameHudVisible(false);
            titlePanel.SetActive(false);
            overPanel.SetActive(false);
            overPending = false;
            tutorialPanel.SetActive(true);
            tutorialPage = 0;
            ApplyTutorialPage();
        }

        public void HideTutorial()
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
        }

        /// <summary>Pasa de página. Devuelve true cuando ya no quedan páginas.</summary>
        public bool TutorialNext()
        {
            if (tutorialData.Count == 0 || tutorialPage >= tutorialData.Count - 1) return true;
            tutorialPage++;
            ApplyTutorialPage();
            return false;
        }

        public void TutorialPrev()
        {
            if (tutorialPage > 0)
            {
                tutorialPage--;
                ApplyTutorialPage();
            }
        }

        void ApplyTutorialPage()
        {
            if (tutorialData.Count == 0) return;
            tutorialPage = Mathf.Clamp(tutorialPage, 0, tutorialData.Count - 1);
            for (int i = 0; i < tutorialPages.Count; i++)
            {
                tutorialPages[i].SetActive(i == tutorialPage);
            }
            var page = tutorialData[tutorialPage];
            tutorialKicker.text = "TUTORIAL  ·  PÁGINA " + (tutorialPage + 1) + " DE " + tutorialData.Count;
            tutorialTitle.text = page.title;
            tutorialSubtitle.text = page.subtitle;
            for (int i = 0; i < tutorialDots.Count; i++)
            {
                tutorialDots[i].color = i == tutorialPage ? Palette.Gold : new Color(1f, 1f, 1f, 0.22f);
            }
            bool last = tutorialPage >= tutorialData.Count - 1;
            tutorialPrompt.text = last ? "ESPACIO  ·  EMPEZAR A CORRER  ▶" : "SIGUIENTE  ▶";
            var c = tutorialPrompt.color;
            c.a = 1f;
            tutorialPrompt.color = c;
        }

        /// <summary>Aviso breve la primera vez que aparece un obstáculo.</summary>
        public void Coach(string text, Color color)
        {
            if (coach == null) return;
            coach.text = text;
            color.a = 1f;
            coach.color = color;
            coachTimer = 3f;
            if (coachBg != null) coachBg.color = new Color(0.05f, 0.04f, 0.08f, 0.68f);
        }

        public void ResetHud()
        {
            toastTimer = 0f;
            flashAlpha = 0f;
            coachTimer = 0f;
            overPending = false;
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            tutorialPage = 0;
            if (coach != null)
            {
                var cc = coach.color;
                cc.a = 0f;
                coach.color = cc;
            }
            if (coachBg != null)
            {
                var cb = coachBg.color;
                cb.a = 0f;
                coachBg.color = cb;
            }
            for (int i = 0; i < popPool.Count; i++) popLife[i] = 0f;
            overPanel.SetActive(false);
            if (overTitle != null) overTitle.text = "TE HAN PILLADO";
            if (lootMain != null) lootMain.text = "0 €";
            if (lootSub != null) lootSub.text = "0 joyas";
            if (speedText != null) speedText.text = "0 km/h";
            if (heatFill != null) heatFill.sizeDelta = new Vector2(0f, 12f);
            if (powerText != null) powerText.text = "";
        }

        public void Toast(string text, Color color)
        {
            if (toast == null) return;
            toast.text = text;
            toast.color = color;
            toastTimer = 1.7f;
        }

        public void Flash()
        {
            flashAlpha = 0.42f;
        }

        public void PopLoot(int euros, Vector3 worldPos)
        {
            int i = popCursor;
            popCursor = (popCursor + 1) % popPool.Count;
            popLife[i] = 0.9f;
            popAnchor[i] = worldPos;
            popPool[i].text = "+" + euros + " €";
        }

        public void ShowGameOver(int score, int loot, int euros, int hits, string headline)
        {
            titlePanel.SetActive(false);
            overPanel.SetActive(false);
            pendingScore = score;
            pendingLoot = loot;
            pendingEuros = euros;
            pendingHits = hits;
            pendingHeadline = headline;
            overPending = true;
            overRevealAt = Time.time + 1.15f;
        }

        void RevealGameOver()
        {
            overPanel.SetActive(true);
            overAt = Time.time;
            overTitle.text = "TE HAN PILLADO";
            overStats.text = pendingScore.ToString("N0") + " PUNTOS   ·   " + pendingEuros.ToString("N0") + " €   ·   " + pendingLoot + (pendingLoot == 1 ? " joya" : " joyas");
            overHeadline.text = "«" + pendingHeadline.Trim('«', '»') + "»";
            int best = game != null ? game.Best : 0;
            overBest.text = "RÉCORD: " + best.ToString("N0") + "   ·   GOLPES: " + pendingHits;
        }

        // ------------------------------------------------------------------
        // Refresco por frame
        // ------------------------------------------------------------------

        void Update()
        {
            if (game == null || canvas == null) return;
            float dt = Time.deltaTime;
            float now = Time.time;

            if (game.State == GameState.Playing || game.State == GameState.Caught)
            {
                lootMain.text = game.LootValue.ToString("N0") + " €";
                lootSub.text = game.Loot + (game.Loot == 1 ? " joya" : " joyas") + "   ·   " + Mathf.FloorToInt(game.Distance) + " m";
                speedText.text = Mathf.RoundToInt(game.Speed * 3.6f) + " km/h";
                float heat = Mathf.Clamp01(game.Heat);
                float w = 292f * heat;
                heatFill.sizeDelta = new Vector2(w, 12f);
                heatFillImage.color = heat > 0.67f
                    ? Palette.Red
                    : (heat > 0.34f ? Palette.Orange : Palette.Gold);
                heatLabel.text = heat > 0.8f ? "¡TE VA A PILLAR!" : "PERSECUCIÓN";
                heatLabel.color = heat > 0.8f ? Palette.Red : Palette.WarmWhite;
            }

            if (toastTimer > 0f)
            {
                toastTimer -= dt;
                float a = Mathf.Clamp01(toastTimer / 0.35f);
                var c = toast.color;
                c.a = a;
                toast.color = c;
            }

            if (powerText != null && game.player != null)
            {
                if (game.player.MagnetOn)
                {
                    powerText.text = "IMÁN  " + game.player.MagnetLeft.ToString("0.0") + " s";
                    powerText.color = Palette.Teal;
                }
                else if (game.player.Shielded)
                {
                    powerText.text = "INDULTO ACTIVO";
                    powerText.color = Palette.GoldLight;
                }
                else
                {
                    powerText.text = "";
                }
            }

            if (coachTimer > 0f)
            {
                coachTimer -= dt;
                float a = Mathf.Clamp01(coachTimer / 0.5f);
                var cc = coach.color;
                cc.a = a;
                coach.color = cc;
                var cb = coachBg.color;
                cb.a = 0.68f * a;
                coachBg.color = cb;
            }

            if (tutorialPanel != null && tutorialPanel.activeSelf)
            {
                bool last = tutorialPage >= tutorialData.Count - 1;
                var c = tutorialPrompt.color;
                c.a = last ? 0.55f + 0.45f * Mathf.Sin(now * 4.2f) : 0.92f;
                tutorialPrompt.color = c;
            }

            if (titlePanel.activeSelf)
            {
                var c = titlePrompt.color;
                c.a = 0.55f + 0.45f * Mathf.Sin(now * 4.2f);
                titlePrompt.color = c;
            }

            if (overPending && now >= overRevealAt)
            {
                overPending = false;
                RevealGameOver();
            }

            if (overPanel.activeSelf)
            {
                var c = overPrompt.color;
                c.a = (now - overAt > 0.7f) ? 0.55f + 0.45f * Mathf.Sin(now * 4.2f) : 0.15f;
                overPrompt.color = c;
            }

            if (flashAlpha > 0f)
            {
                flashAlpha = Mathf.Max(0f, flashAlpha - dt * 1.4f);
                flash.color = new Color(0.85f, 0.15f, 0.12f, flashAlpha);
            }

            UpdatePops(dt);
        }

        void UpdatePops(float dt)
        {
            if (cam == null) cam = Camera.main;
            for (int i = 0; i < popPool.Count; i++)
            {
                if (popLife[i] <= 0f) continue;
                popLife[i] -= dt;
                var t = popPool[i];
                if (popLife[i] <= 0f)
                {
                    t.color = new Color(1f, 0.9f, 0.5f, 0f);
                    continue;
                }
                Vector2 pos = Vector2.zero;
                bool onScreen = false;
                if (cam != null && canvasRect != null)
                {
                    Vector3 vp = cam.WorldToViewportPoint(popAnchor[i]);
                    if (vp.z > 0f)
                    {
                        pos = new Vector2((vp.x - 0.5f) * canvasRect.rect.width, (vp.y - 0.5f) * canvasRect.rect.height);
                        onScreen = vp.x > 0.02f && vp.x < 0.98f && vp.y > 0.02f && vp.y < 0.98f;
                    }
                }
                var rt = (RectTransform)t.transform;
                rt.anchoredPosition = pos + new Vector2(0f, (0.9f - popLife[i]) * 70f);
                var c = t.color;
                c.a = onScreen ? Mathf.Clamp01(popLife[i] / 0.35f) : 0f;
                t.color = c;
            }
        }
    }
}
