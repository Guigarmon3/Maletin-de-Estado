#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Maletin.EditorTools
{
    /// <summary>Build reproducible desde línea de comandos o menú.</summary>
    public static class BuildGame
    {
        [MenuItem("Maletin/Build Windows")]
        public static void BuildWindows()
        {
            PrepareBaseMaterials();

            PlayerSettings.companyName = "Guigarmon3";
            PlayerSettings.productName = "Maletin de Estado";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            Directory.CreateDirectory("Build");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = "Build/MaletinDeEstado.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("BUILD RESULT: " + report.summary.result + " bytes=" + report.summary.totalSize);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        /// <summary>
        /// Prepara los materiales base en Resources. Al estar referenciados
        /// como assets, Unity incluye el shader URP Lit (y la variante de
        /// emisión) en el build sin hornear las 9.216 variantes que genera
        /// meterlo en "Always Included Shaders". También limpia la lista.
        /// </summary>
        static void PrepareBaseMaterials()
        {
            Directory.CreateDirectory("Assets/Resources");
            var litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
            {
                Debug.LogError("BUILD: no se encontro Universal Render Pipeline/Lit");
                return;
            }
            MakeMat("Assets/Resources/MaletinLit.mat", litShader, false);
            MakeMat("Assets/Resources/MaletinGlow.mat", litShader, true);

            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var list = so.FindProperty("m_AlwaysIncludedShaders");
            if (list == null) return;
            string[] names =
            {
                "Universal Render Pipeline/Lit",
                "Universal Render Pipeline/Simple Lit",
                "Universal Render Pipeline/Unlit"
            };
            bool changed = false;
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                var shader = list.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
                if (shader != null && System.Array.IndexOf(names, shader.name) >= 0)
                {
                    list.DeleteArrayElementAtIndex(i);
                    changed = true;
                    Debug.Log("BUILD: shader retirado de Always Included " + shader.name);
                }
            }
            if (changed)
            {
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
            }
        }

        static void MakeMat(string path, Shader shader, bool emissive)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.2f);
            if (emissive)
            {
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.white);
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            Debug.Log("BUILD: material base listo " + path);
        }
    }
}
#endif
