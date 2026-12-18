using UnityEngine;
using UnityEngine.Rendering;

namespace Maletin
{
    /// <summary>
    /// Punto de entrada: monta la escena completa al pulsar Play, sin prefabs
    /// ni assets externos. La escena de la plantilla solo aporta cámara y luz.
    /// </summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null) return;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Palette.Hex("EDAE78");
            RenderSettings.fogStartDistance = 52f;
            RenderSettings.fogEndDistance = 160f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Palette.Hex("6C5C6E");
            RenderSettings.reflectionIntensity = 0.4f;

            var root = new GameObject("MaletinDeEstado");
            Object.DontDestroyOnLoad(root);
            Physics.gravity = new Vector3(0f, -32f, 0f);

            var gm = root.AddComponent<GameManager>();

            var cam = Camera.main;
            if (cam == null)
            {
                var cgo = new GameObject("Main Camera");
                cgo.tag = "MainCamera";
                cam = cgo.AddComponent<Camera>();
                cgo.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Hex("F5BA80");
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 260f;
            var camRig = cam.gameObject.AddComponent<CameraRig>();

            SetupLights();

            // Suelo físico invisible: solo recoge los restos de los choques.
            var floor = new GameObject("SueloFisico");
            floor.transform.SetParent(root.transform, false);
            var floorCol = floor.AddComponent<BoxCollider>();
            floorCol.size = new Vector3(70f, 1f, 220f);
            floorCol.center = new Vector3(0f, -0.55f, 0f);

            var trackGo = new GameObject("Ciudad");
            trackGo.transform.SetParent(root.transform, false);
            var track = trackGo.AddComponent<TrackSpawner>();

            var president = CharacterBuilder.BuildPresident(root.transform);
            president.transform.position = new Vector3(0f, 0.01f, 0f);
            president.AddComponent<Rigidbody>();
            president.AddComponent<CapsuleCollider>();
            var pc = president.AddComponent<PlayerController>();
            pc.rig = president.GetComponent<CharacterRig>();

            var officer = CharacterBuilder.BuildOfficer(root.transform);
            officer.transform.position = new Vector3(0f, 0f, -9f);
            var chaser = officer.AddComponent<Chaser>();
            chaser.rig = officer.GetComponent<CharacterRig>();

            var hudGo = new GameObject("HUD");
            hudGo.transform.SetParent(root.transform, false);
            var hud = hudGo.AddComponent<Hud>();

            gm.player = pc;
            gm.track = track;
            gm.chaser = chaser;
            gm.hud = hud;
            gm.rig = camRig;

            pc.game = gm;
            track.game = gm;
            track.player = pc;
            chaser.game = gm;
            chaser.player = pc;

            camRig.target = president.transform;
            hud.Init(gm);
            camRig.SnapToTarget();

            if (QaDirector.Requested)
            {
                gm.gameObject.AddComponent<QaDirector>().Init(gm);
            }
        }

        static void SetupLights()
        {
            Light sun = null;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional)
                {
                    sun = l;
                    break;
                }
            }
            if (sun == null)
            {
                var go = new GameObject("Sol");
                sun = go.AddComponent<Light>();
                sun.type = LightType.Directional;
            }
            sun.color = Palette.Hex("FFD8A6");
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.55f;
            sun.transform.rotation = Quaternion.Euler(44f, -34f, 0f);

            var fill = new GameObject("Relleno").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = Palette.Hex("7188C8");
            fill.intensity = 0.3f;
            fill.shadows = LightShadows.None;
            fill.transform.rotation = Quaternion.Euler(26f, 148f, 0f);
        }
    }
}
