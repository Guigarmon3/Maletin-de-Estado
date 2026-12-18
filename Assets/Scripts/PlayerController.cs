using UnityEngine;

namespace Maletin
{
    /// <summary>Control del Expresidente: tres carriles, salto y derrapada.</summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        public GameManager game;
        public CharacterRig rig;

        public const float LaneWidth = 2.45f;
        const float JumpSpeed = 10.4f;
        const float Gravity = 31f;
        const float SlideTime = 0.78f;
        const float StandHeight = 1.62f;
        const float SlideHeight = 0.78f;

        public Rigidbody Body { get; private set; }
        public CapsuleCollider Capsule { get; private set; }
        public int Lane { get; private set; } = 1;
        public bool Sliding { get; private set; }
        public bool Invulnerable => invuln > 0f;
        public bool Shielded => shield > 0;
        public bool MagnetOn => magnet > 0f;
        public float MagnetLeft => Mathf.Max(0f, magnet);

        float vy;
        float slideTimer;
        float invuln;
        float magnet;
        int shield;
        bool grounded = true;
        GameObject aura;
        Transform[] auraDots;

        void Awake()
        {
            Body = GetComponent<Rigidbody>();
            Capsule = GetComponent<CapsuleCollider>();
            Body.useGravity = false;
            Body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
            Body.interpolation = RigidbodyInterpolation.Interpolate;
            Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            Body.mass = 1f;

            Capsule.height = StandHeight;
            Capsule.radius = 0.32f;
            Capsule.center = new Vector3(0f, StandHeight * 0.5f, 0f);

            BuildAura();
        }

        void BuildAura()
        {
            // Escudo "indulto": una corona de chispas doradas, sin materiales
            // transparentes que dependan del pipeline.
            aura = new GameObject("Indulto");
            aura.transform.SetParent(transform, false);
            auraDots = new Transform[10];
            for (int i = 0; i < auraDots.Length; i++)
            {
                var dot = Prim.Glow(
                    PrimitiveType.Sphere,
                    aura.transform,
                    "Chispa" + i,
                    Vector3.zero,
                    new Vector3(0.075f, 0.075f, 0.075f),
                    Palette.GoldLight,
                    2.6f);
                auraDots[i] = dot.transform;
            }
            aura.SetActive(false);
        }

        public void ResetPlayer()
        {
            transform.position = new Vector3(0f, 0.01f, 0f);
            Lane = 1;
            vy = 0f;
            slideTimer = 0f;
            invuln = 0f;
            magnet = 0f;
            shield = 0;
            if (Body != null) Body.linearVelocity = Vector3.zero;
            if (Capsule != null)
            {
                Capsule.height = StandHeight;
                Capsule.center = new Vector3(0f, StandHeight * 0.5f, 0f);
            }
            Sliding = false;
            if (rig != null && rig.visual != null)
            {
                rig.visual.localScale = Vector3.one;
                rig.visual.localRotation = Quaternion.identity;
            }
            if (aura != null) aura.SetActive(false);
        }

        void Update()
        {
            if (game == null) return;
            if (rig != null)
            {
                rig.runScale = game.State == GameState.Playing ? 1f : (game.State == GameState.Ready ? 0.12f : 0f);
            }
            if (game.State != GameState.Playing)
            {
                if (rig != null && rig.visual != null && game.State == GameState.Caught)
                {
                    rig.visual.localRotation = Quaternion.Lerp(
                        rig.visual.localRotation,
                        Quaternion.Euler(-14f, 0f, 0f),
                        Time.deltaTime * 6f);
                }
                return;
            }

            // Evita que el mismo ESPACIO que cierra el tutorial cuente como salto.
            if (game.InputLocked) return;

            if (invuln > 0f) invuln -= Time.deltaTime;
            if (magnet > 0f) magnet -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                Lane = Mathf.Max(0, Lane - 1);
            }
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                Lane = Mathf.Min(2, Lane + 1);
            }

            bool wantsJump = Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.W)
                || Input.GetKeyDown(KeyCode.UpArrow);
            bool wantsSlide = Input.GetKeyDown(KeyCode.S)
                || Input.GetKeyDown(KeyCode.DownArrow);

            if (wantsJump && grounded)
            {
                vy = JumpSpeed;
                grounded = false;
                if (slideTimer > 0f) EndSlide();
            }
            else if (wantsSlide && grounded && slideTimer <= 0f)
            {
                StartSlide();
            }

            if (slideTimer > 0f)
            {
                slideTimer -= Time.deltaTime;
                if (slideTimer <= 0f) EndSlide();
            }

            AnimateAura();
        }

        void StartSlide()
        {
            slideTimer = SlideTime;
            Sliding = true;
            Capsule.height = SlideHeight;
            Capsule.center = new Vector3(0f, SlideHeight * 0.5f, 0f);
            if (rig != null && rig.visual != null)
            {
                rig.visual.localScale = new Vector3(1.06f, 0.64f, 1.06f);
                rig.visual.localRotation = Quaternion.Euler(20f, 0f, 0f);
            }
        }

        void EndSlide()
        {
            slideTimer = 0f;
            Sliding = false;
            Capsule.height = StandHeight;
            Capsule.center = new Vector3(0f, StandHeight * 0.5f, 0f);
            if (rig != null && rig.visual != null)
            {
                rig.visual.localScale = Vector3.one;
                rig.visual.localRotation = Quaternion.identity;
            }
        }

        void FixedUpdate()
        {
            if (game == null) return;

            if (game.State != GameState.Playing)
            {
                Body.linearVelocity = new Vector3(0f, 0f, 0f);
                return;
            }

            float targetX = (Lane - 1) * LaneWidth;
            float vx = (targetX - Body.position.x) * 15f;
            vx = Mathf.Clamp(vx, -17f, 17f);

            vy -= Gravity * Time.fixedDeltaTime;
            if (vy < 0f) vy -= 12f * Time.fixedDeltaTime;

            var pos = Body.position;
            if (pos.y <= 0.001f && vy < 0f)
            {
                vy = 0f;
                pos.y = 0.001f;
                Body.position = pos;
                grounded = true;
            }
            else if (pos.y > 0.02f)
            {
                grounded = false;
            }

            Body.linearVelocity = new Vector3(vx, vy, 0f);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (game == null || game.State != GameState.Playing) return;
            var hazard = collision.collider.GetComponentInParent<Hazard>();
            if (hazard != null && !hazard.Broken)
            {
                string kind = hazard.name;
                hazard.Smash();
                Hit(kind);
            }
        }

        public void Hit(string hazard = "")
        {
            if (invuln > 0f || game == null || game.State != GameState.Playing) return;

            if (shield > 0)
            {
                shield = 0;
                aura.SetActive(false);
                invuln = 0.9f;
                game.rig.Shake(0.32f, 0.2f);
                game.Toast("¡INDULTO!  El escudo aguanta el golpe", Palette.GoldLight);
                return;
            }

            invuln = 1.1f;
            vy = Mathf.Max(vy, 3.4f);
            game.OnPlayerHit(hazard);
        }

        public void GrantShield()
        {
            shield = 1;
            invuln = Mathf.Max(invuln, 0.4f);
            if (aura != null) aura.SetActive(true);
            game.Toast("INDULTO  ·  aguanta un golpe", Palette.GoldLight);
        }

        public void GrantMagnet()
        {
            magnet = 9f;
            game.Toast("IMÁN DE JOYAS  ·  9 segundos", Palette.Teal);
        }

        void AnimateAura()
        {
            if (aura == null || !aura.activeSelf) return;
            float t = Time.time * 3.4f;
            for (int i = 0; i < auraDots.Length; i++)
            {
                float a = t + i * Mathf.PI * 2f / auraDots.Length;
                float radius = 0.52f + Mathf.Sin(t * 1.7f + i) * 0.05f;
                auraDots[i].localPosition = new Vector3(
                    Mathf.Cos(a) * radius,
                    0.85f + Mathf.Sin(a * 2f + i) * 0.32f,
                    Mathf.Sin(a) * radius);
            }
        }
    }
}
