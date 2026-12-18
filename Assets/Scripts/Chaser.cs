using UnityEngine;

namespace Maletin
{
    /// <summary>El Agente Bigote en su patinete: se acerca según el nivel de persecución.</summary>
    public class Chaser : MonoBehaviour
    {
        public PlayerController player;
        public GameManager game;
        public CharacterRig rig;

        const float FarZ = -9.6f;
        const float CloseZ = -4.3f;

        bool arrested;
        float nudge;
        float xVel;
        float lean;
        float roll;

        public void ResetChaser()
        {
            arrested = false;
            nudge = 0f;
            roll = 0f;
            xVel = 0f;
            transform.position = new Vector3(0f, 0f, FarZ);
            transform.rotation = Quaternion.identity;
        }

        public void Nudge()
        {
            nudge = 1f;
        }

        public void Arrest()
        {
            arrested = true;
        }

        void LateUpdate()
        {
            if (player == null || game == null) return;
            float dt = Time.deltaTime;
            Vector3 p = player.transform.position;

            float targetX;
            float targetZ;
            if (arrested)
            {
                targetX = p.x - 1.75f;
                targetZ = -1.25f;
            }
            else
            {
                float heat = Mathf.Clamp01(game.Heat);
                targetX = p.x * 0.72f + Mathf.Sin(Time.time * 1.3f) * 0.25f;
                targetZ = Mathf.Lerp(FarZ, CloseZ, heat) + Mathf.Sin(Time.time * 2.1f) * 0.18f;
                if (nudge > 0f)
                {
                    nudge = Mathf.Max(0f, nudge - dt * 2.2f);
                    targetZ += nudge * 1.2f;
                }
            }

            var cur = transform.position;
            float nx = Mathf.SmoothDamp(cur.x, targetX, ref xVel, 0.18f, 40f, dt);
            float nz = Mathf.Lerp(cur.z, targetZ, 1f - Mathf.Exp(-4.5f * dt));
            transform.position = new Vector3(nx, 0f, nz);

            float vx = (nx - cur.x) / Mathf.Max(0.0001f, dt);
            float targetLean = Mathf.Clamp(-vx * 1.6f, -16f, 16f);
            lean = Mathf.Lerp(lean, targetLean, dt * 8f);
            float targetRoll = arrested ? 8f : 0f;
            roll = Mathf.Lerp(roll, targetRoll, dt * 3f);
            transform.rotation = Quaternion.Euler(0f, 0f, lean + roll * -1f);
        }
    }
}
