using UnityEngine;

namespace Maletin
{
    public enum GameState
    {
        Ready,
        Playing,
        Caught
    }

    /// <summary>Estado de la partida: velocidad, botín, persecución y récord.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public PlayerController player;
        public TrackSpawner track;
        public Chaser chaser;
        public Hud hud;
        public CameraRig rig;

        public GameState State { get; private set; } = GameState.Ready;
        public float Speed { get; private set; }
        public float Distance { get; private set; }
        public int Loot { get; private set; }
        public int LootValue { get; private set; }
        public float Heat { get; private set; }
        public int Hits { get; private set; }
        public int Best { get; private set; }

        public bool TutorialOpen { get; private set; }
        public bool InputLocked => Time.time < inputLockUntil;

        const float BaseSpeed = 12f;
        const float MaxSpeed = 28f;
        float slowTimer;
        float inputLockUntil;

        public int Score => Mathf.FloorToInt(Distance * 10f) + LootValue;

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 1;
        }

        void Start()
        {
            Best = PlayerPrefs.GetInt("maletin_best", 0);
            ResetRun(false);
            OpenTutorial();
        }

        void Update()
        {
            if (State == GameState.Ready)
            {
                Speed = Mathf.MoveTowards(Speed, 0f, 12f * Time.deltaTime);

                if (TutorialOpen && hud != null)
                {
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        CloseTutorial();
                    }
                    else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Backspace))
                    {
                        hud.TutorialPrev();
                    }
                    else if (Input.GetKeyDown(KeyCode.Space)
                        || Input.GetKeyDown(KeyCode.Return)
                        || Input.GetKeyDown(KeyCode.RightArrow)
                        || Input.GetMouseButtonDown(0))
                    {
                        if (hud.TutorialNext())
                        {
                            CloseTutorial();
                            BeginRun();
                        }
                    }
                    return;
                }

                if (Input.GetKeyDown(KeyCode.T))
                {
                    OpenTutorial();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.Space)
                    || Input.GetKeyDown(KeyCode.Return)
                    || Input.GetKeyDown(KeyCode.W)
                    || Input.GetKeyDown(KeyCode.A)
                    || Input.GetKeyDown(KeyCode.D)
                    || Input.GetMouseButtonDown(0))
                {
                    BeginRun();
                }
                return;
            }

            if (State == GameState.Caught)
            {
                Speed = Mathf.MoveTowards(Speed, 0f, 16f * Time.deltaTime);
                if (Time.time - caughtAt > 0.8f
                    && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return)))
                {
                    ResetRun(false);
                }
                return;
            }

            float target = Mathf.Min(MaxSpeed, BaseSpeed + Distance * 0.011f);
            if (slowTimer > 0f)
            {
                slowTimer -= Time.deltaTime;
                target *= 0.62f;
            }
            Speed = Mathf.MoveTowards(Speed, target, 3.2f * Time.deltaTime);
            Distance += Speed * Time.deltaTime;
            Heat = Mathf.Max(0f, Heat - Time.deltaTime * 0.006f);
            if (Heat >= 1f) Catch();
        }

        float caughtAt;

        public void BeginRun()
        {
            TutorialOpen = false;
            State = GameState.Playing;
            Speed = BaseSpeed * 0.75f;
            inputLockUntil = Time.time + 0.18f;
            if (hud != null)
            {
                hud.HideTutorial();
                hud.HideTitle();
            }
            Toast("¡CORRE, QUE VIENEN!", Palette.GoldLight);
        }

        /// <summary>Abre el tutorial de páginas desde el principio.</summary>
        public void OpenTutorial()
        {
            if (State != GameState.Ready) return;
            TutorialOpen = true;
            if (hud != null) hud.ShowTutorial();
        }

        public void CloseTutorial()
        {
            TutorialOpen = false;
            if (hud != null)
            {
                hud.HideTutorial();
                if (State == GameState.Ready) hud.ShowTitle();
            }
        }

        /// <summary>Aviso contextual la primera vez que aparece un obstáculo.</summary>
        public void CoachHazard(int kind)
        {
            if (hud != null) hud.Coach(Props.CoachText(kind), Props.CoachColor(kind));
        }

        public void ResetRun(bool play)
        {
            TutorialOpen = false;
            Distance = 0f;
            Loot = 0;
            LootValue = 0;
            Heat = 0f;
            Hits = 0;
            Speed = 0f;
            slowTimer = 0f;
            if (track != null) track.ResetTrack();
            if (player != null) player.ResetPlayer();
            if (chaser != null) chaser.ResetChaser();
            if (rig != null)
            {
                rig.SetArrest(false);
                rig.SnapToTarget();
            }
            if (hud != null)
            {
                hud.ResetHud();
                if (play)
                {
                    hud.HideTitle();
                }
                else
                {
                    hud.ShowTitle();
                }
            }
            State = play ? GameState.Playing : GameState.Ready;
            if (play)
            {
                Speed = BaseSpeed * 0.75f;
            }
        }

        public void AddLoot(int value, Vector3 worldPos)
        {
            Loot++;
            LootValue += value;
            Heat = Mathf.Min(0.97f, Heat + 0.0022f);
            if (hud != null) hud.PopLoot(value, worldPos);
        }

        public void OnPlayerHit(string hazard = "")
        {
            if (State != GameState.Playing) return;
            Hits++;
            Heat = Mathf.Min(1f, Heat + 0.27f);
            slowTimer = 0.85f;
            Speed = Mathf.Max(6.5f, Speed - 2.4f);
            if (hud != null) hud.Flash();
            if (rig != null) rig.Shake(0.55f, 0.35f);
            if (chaser != null) chaser.Nudge();
            Toast(HitLine(hazard), Palette.Red);
            if (Heat >= 1f) Catch();
        }

        void Catch()
        {
            if (State == GameState.Caught) return;
            Heat = 1f;
            State = GameState.Caught;
            caughtAt = Time.time;
            if (hud != null) hud.Flash();
            if (rig != null)
            {
                rig.SetArrest(true);
                rig.Shake(0.4f, 0.3f);
            }
            if (chaser != null) chaser.Arrest();
            if (player != null)
            {
                var p = player.transform.position;
                p.x = Mathf.Lerp(p.x, 0f, 0.5f);
                p.z = 0f;
                player.transform.position = p;
            }
            int score = Score;
            if (score > Best)
            {
                Best = score;
                PlayerPrefs.SetInt("maletin_best", Best);
                PlayerPrefs.Save();
            }
            if (hud != null) hud.ShowGameOver(score, Loot, LootValue, Hits, Headline());
        }

        public void Toast(string text, Color color)
        {
            if (hud != null) hud.Toast(text, color);
        }

        string HitLine(string hazard)
        {
            switch (hazard)
            {
                case "Patrulla": return "¡Era una patrulla de policía, no un taxi!";
                case "Churrería": return "¡Cuidado con los churros!";
                case "Terraza": return "¡Que era una terraza, no una pasarela!";
                case "Turista": return "¡El turista solo quería un selfi!";
                case "Contenedor": return "¡Ese contenedor no se aparta!";
                case "Obras": return "¡Obras en la calzada!";
                case "Moto": return "¡Moto aparcada en medio!";
                case "Pancarta": return "¡Agáchate, que hay pancarta!";
                case "Tendedero": return "¡La ropa tendida no se toca!";
                case "Palomas": return "¡Las palomas atacan!";
            }
            string[] lines =
            {
                "¡Te han visto!",
                "¡Rueda de prensa!",
                "¡Se te cae el botín!",
                "¡Frena, que hay testigos!"
            };
            return lines[(Hits - 1 + 8) % lines.Length];
        }

        public string Headline()
        {
            if (Hits == 0 && Loot >= 30) return "«Fue un paseo de domingo», declara el expresidente";
            if (Hits == 0) return "«No me vio nadie», insiste el prófugo";
            if (Loot >= 45) return "El país entero busca al dueño de " + Loot + " joyas";
            if (Loot >= 25) return "El maletín de Estado aparece abierto en Marbella";
            if (Loot >= 10) return "«Eran recuerdos de familia», se defiende el exmandatario";
            if (Hits >= 3) return "La policía pregunta por el ciudadano del traje azul";
            return "Un señor muy elegante se salta tres semáforos";
        }
    }
}
