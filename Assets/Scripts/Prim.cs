using UnityEngine;

namespace Maletin
{
    /// <summary>Pequeños atajos para montar la ciudad con primitivas.</summary>
    public static class Prim
    {
        public static GameObject Box(
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 size,
            Color color,
            float smooth = 0.12f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Palette.Mat(color, smooth);
            return go;
        }

        public static GameObject Ball(
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 size,
            Color color,
            float smooth = 0.2f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Palette.Mat(color, smooth);
            return go;
        }

        public static GameObject Cyl(
            Transform parent,
            string name,
            Vector3 pos,
            float radius,
            float height,
            Color color,
            float smooth = 0.12f,
            int sides = 12)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = Palette.Mat(color, smooth);
            if (sides < 12)
            {
                var mesh = go.GetComponent<MeshFilter>().sharedMesh;
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
            }
            return go;
        }

        public static GameObject Glow(
            PrimitiveType type,
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 size,
            Color color,
            float power = 2.2f)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Palette.Glow(color, power);
            return go;
        }

        public static GameObject Empty(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            return go;
        }

        public static void Rot(GameObject go, float x, float y, float z)
        {
            go.transform.localRotation = Quaternion.Euler(x, y, z);
        }

        public static void NoShadow(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        public static GameObject Root(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            return go;
        }
    }
}
