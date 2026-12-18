using System.Collections;
using System.IO;
using UnityEngine;

namespace Maletin
{
    /// <summary>
    /// Modo de verificación automática. Solo se activa al lanzar el juego con
    /// el argumento <c>-qa</c>; saca capturas y escribe el estado en el log.
    /// El juego normal nunca crea este componente.
    /// </summary>
    public class QaDirector : MonoBehaviour
    {
        GameManager game;
        string dir;

        public static bool Requested
        {
            get
            {
                foreach (var a in System.Environment.GetCommandLineArgs())
                {
                    if (a == "-qa") return true;
                }
                return false;
            }
        }

        public void Init(GameManager gm)
        {
            game = gm;
            dir = System.Environment.GetEnvironmentVariable("MALETIN_QA");
            if (string.IsNullOrEmpty(dir))
            {
                dir = Path.Combine(Application.persistentDataPath, "qa");
            }
            Directory.CreateDirectory(dir);
            Debug.Log("QA DIR " + dir);
        }

        void Start()
        {
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            yield return new WaitForSeconds(1.0f);

            // Tutorial de páginas: una captura por página.
            for (int i = 0; i < 5; i++)
            {
                Shot("00_tutorial_" + (i + 1));
                yield return new WaitForSeconds(0.35f);
                if (i < 4 && game.hud != null) game.hud.TutorialNext();
            }
            yield return new WaitForSeconds(0.3f);
            game.CloseTutorial();
            yield return new WaitForSeconds(0.35f);
            Shot("01_titulo");
            yield return new WaitForSeconds(0.35f);
            LogState("titulo");

            game.BeginRun();
            yield return new WaitForSeconds(0.8f);

            // Primeros planos de la cara con el HUD apagado: aquí se comprueba
            // si el Expresidente se reconoce de un vistazo.
            var cam = Camera.main;
            var camRig = cam != null ? cam.GetComponent<CameraRig>() : null;
            var hudGo = game.hud != null ? game.hud.gameObject : null;
            if (camRig != null) camRig.enabled = false;
            if (hudGo != null) hudGo.SetActive(false);
            if (cam != null && game.player != null)
            {
                Vector3 headPos = game.player.transform.position + Vector3.up * 1.72f;
                cam.fieldOfView = 30f;

                cam.transform.position = headPos + new Vector3(0f, 0.08f, 2.15f);
                cam.transform.LookAt(headPos + Vector3.up * 0.06f);
                yield return null;
                yield return StartCoroutine(Capture(Path.Combine(dir, "00_retrato_frente.bmp")));

                cam.transform.position = headPos + new Vector3(1.25f, 0.16f, 1.7f);
                cam.transform.LookAt(headPos + Vector3.up * 0.04f);
                yield return null;
                yield return StartCoroutine(Capture(Path.Combine(dir, "00_retrato_tres_cuartos.bmp")));

                cam.transform.position = headPos + new Vector3(-2.0f, 0.1f, 0.35f);
                cam.transform.LookAt(headPos + Vector3.up * 0.02f);
                yield return null;
                yield return StartCoroutine(Capture(Path.Combine(dir, "00_retrato_perfil.bmp")));
            }
            if (cam != null) cam.fieldOfView = 62f;
            if (hudGo != null) hudGo.SetActive(true);
            if (camRig != null)
            {
                camRig.enabled = true;
                camRig.SnapToTarget();
            }

            yield return new WaitForSeconds(0.4f);
            Shot("02_inicio");
            LogState("inicio");

            yield return new WaitForSeconds(1.8f);
            Shot("03_calle");
            LogState("calle");

            yield return new WaitForSeconds(1.6f);
            Shot("04_joyas");
            LogState("joyas");

            game.player.Hit();
            yield return new WaitForSeconds(0.5f);
            Shot("05_golpe");
            LogState("golpe1");

            yield return new WaitForSeconds(1.0f);
            game.player.Hit();
            yield return new WaitForSeconds(0.4f);
            Shot("06_persecucion");
            LogState("golpe2");

            yield return new WaitForSeconds(1.0f);
            game.player.Hit();
            yield return new WaitForSeconds(1.0f);
            game.player.Hit();
            yield return new WaitForSeconds(0.5f);
            Shot("07_arresto");
            LogState("arresto");

            yield return new WaitForSeconds(1.5f);
            Shot("08_final");
            LogState("final");

            yield return new WaitForSeconds(0.4f);
            Debug.Log("QA DONE");
            Application.Quit();
        }

        void Shot(string name)
        {
            StartCoroutine(Capture(Path.Combine(dir, name + ".bmp")));
        }

        IEnumerator Capture(string path)
        {
            yield return new WaitForEndOfFrame();
            int w = Screen.width;
            int h = Screen.height;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            tex.Apply();
            var px = tex.GetPixels32();
            int rowSize = ((w * 3 + 3) / 4) * 4;
            int dataSize = rowSize * h;
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write((byte)'B');
                bw.Write((byte)'M');
                bw.Write(14 + 40 + dataSize);
                bw.Write(0);
                bw.Write(14 + 40);
                bw.Write(40);
                bw.Write(w);
                bw.Write(h);
                bw.Write((short)1);
                bw.Write((short)24);
                bw.Write(0);
                bw.Write(dataSize);
                bw.Write(2835);
                bw.Write(2835);
                bw.Write(0);
                bw.Write(0);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        var c = px[y * w + x];
                        bw.Write(c.b);
                        bw.Write(c.g);
                        bw.Write(c.r);
                    }
                    for (int p = w * 3; p < rowSize; p++) bw.Write((byte)0);
                }
            }
            Object.Destroy(tex);
            Debug.Log("QA SHOT " + path);
        }

        void LogState(string tag)
        {
            Debug.Log(
                "QA " + tag
                + ": estado=" + game.State
                + " dist=" + game.Distance.ToString("F1")
                + " botin=" + game.Loot
                + " euros=" + game.LootValue
                + " calor=" + game.Heat.ToString("F2")
                + " golpes=" + game.Hits
                + " vel=" + game.Speed.ToString("F1")
                + " fps=" + Mathf.RoundToInt(1f / Mathf.Max(0.0001f, Time.smoothDeltaTime)));
        }
    }
}
