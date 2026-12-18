using UnityEngine;

namespace Maletin
{
    /// <summary>Cámara persecución: sigue al héroe y se gira para el arresto final.</summary>
    public class CameraRig : MonoBehaviour
    {
        public Transform target;
        public float baseFov = 62f;

        static readonly Vector3 NormalOffset = new Vector3(0f, 5.5f, -10.6f);
        static readonly Vector3 NormalLook = new Vector3(0f, 1.15f, 7.5f);
        static readonly Vector3 ArrestOffset = new Vector3(3.1f, 2.25f, 5.6f);
        static readonly Vector3 ArrestLook = new Vector3(-0.25f, 1.05f, -0.3f);

        Camera cam;
        bool arrest;
        float shakeAmp;
        float shakeTime;
        float shakeDur;
        Vector3 posVel;
        Vector3 lookVel;
        Vector3 curLook;
        bool snapped;

        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        public void SetArrest(bool on)
        {
            arrest = on;
        }

        public void Shake(float amp, float dur)
        {
            if (amp >= shakeAmp || shakeTime <= 0f)
            {
                shakeAmp = amp;
                shakeDur = dur;
                shakeTime = dur;
            }
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            transform.position = target.position + NormalOffset;
            curLook = target.position + NormalLook;
            transform.rotation = Quaternion.LookRotation(curLook - transform.position);
            posVel = Vector3.zero;
            lookVel = Vector3.zero;
            snapped = true;
        }

        void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.deltaTime;
            if (!snapped)
            {
                SnapToTarget();
            }

            var gm = GameManager.Instance;
            float speedT = 0f;
            if (gm != null && !arrest)
            {
                speedT = Mathf.InverseLerp(12f, 28f, gm.Speed);
            }

            Vector3 off = arrest ? ArrestOffset : NormalOffset + new Vector3(0f, 0.35f * speedT, -1.25f * speedT);
            Vector3 look = arrest ? ArrestLook : NormalLook;

            Vector3 desired = target.position + off;
            if (!arrest)
            {
                desired.x += target.position.x * 0.28f;
                desired.y = Mathf.Max(desired.y, target.position.y * 0.45f + 4.6f);
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desired,
                ref posVel,
                arrest ? 0.42f : 0.13f,
                200f,
                dt);

            Vector3 lookDesired = target.position + look;
            if (!arrest) lookDesired.x = target.position.x * 0.62f;
            curLook = Vector3.SmoothDamp(curLook, lookDesired, ref lookVel, 0.11f, 200f, dt);

            Quaternion rot = Quaternion.LookRotation(curLook - transform.position);
            if (shakeTime > 0f)
            {
                shakeTime -= dt;
                float k = Mathf.Clamp01(shakeTime / Mathf.Max(0.01f, shakeDur));
                float a = shakeAmp * k;
                rot *= Quaternion.Euler(
                    (Mathf.PerlinNoise(Time.time * 42f, 0.3f) - 0.5f) * 14f * a,
                    (Mathf.PerlinNoise(0.7f, Time.time * 42f) - 0.5f) * 10f * a,
                    (Mathf.PerlinNoise(Time.time * 37f, 9.1f) - 0.5f) * 12f * a);
            }
            else
            {
                shakeAmp = 0f;
            }
            transform.rotation = rot;

            if (cam != null)
            {
                float fov = baseFov + speedT * 8f + (arrest ? -4f : 0f);
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, dt * 4f);
            }
        }
    }
}
