using System.Collections.Generic;
using UnityEngine;

namespace Maletin
{
    /// <summary>
    /// Genera la ciudad por tramos, los recicla y coloca obstáculos y joyas.
    /// El Expresidente se queda en z = 0 y el mundo entero avanza hacia él.
    /// </summary>
    public class TrackSpawner : MonoBehaviour
    {
        public PlayerController player;
        public GameManager game;

        readonly List<Segment> segments = new List<Segment>();
        readonly bool[] seen = new bool[10];
        int index;
        int powerStreak;
        float nextHintAt;

        public float CurrentSpeed => GameManager.Instance != null ? GameManager.Instance.Speed : 0f;

        public void ResetTrack()
        {
            for (int i = segments.Count - 1; i >= 0; i--)
            {
                if (segments[i] != null) Destroy(segments[i].gameObject);
            }
            segments.Clear();
            index = 0;
            powerStreak = 0;
            nextHintAt = 0f;
            for (int i = 0; i < seen.Length; i++) seen[i] = false;
            for (float z = -30f; z < 100f; z += Props.SegmentLength)
            {
                SpawnSegment(z);
            }
        }

        Segment SpawnSegment(float z)
        {
            var go = new GameObject("Tramo_" + index);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 0f, z);
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.None;
            var seg = go.AddComponent<Segment>();
            seg.owner = this;
            segments.Add(seg);
            Props.City(go.transform, index);
            Populate(go.transform, index);
            index++;
            return seg;
        }

        void Populate(Transform seg, int i)
        {
            if (i < 2)
            {
                Props.JewelLine(seg, 1, 12f, 5, false);
                return;
            }

            int roll = Random.Range(0, 100);
            var blocked = new List<int>(3);

            if (roll < 30)
            {
                int a = Random.Range(0, 3);
                NoteHazard(Props.SpawnHazard(seg, a, Random.Range(7f, 12f), i));
                blocked.Add(a);
            }
            else if (roll < 58)
            {
                int a = Random.Range(0, 3);
                int b = (a + Random.Range(1, 3)) % 3;
                NoteHazard(Props.SpawnHazard(seg, a, Random.Range(5f, 9f), i));
                NoteHazard(Props.SpawnHazard(seg, b, Random.Range(12f, 16.5f), i));
                blocked.Add(a);
                blocked.Add(b);
            }
            else if (roll < 78)
            {
                int a = Random.Range(0, 3);
                NoteHazard(Props.SpawnHazard(seg, a, 10f, i));
                blocked.Add(a);
            }
            else
            {
                // Tramo limpio: línea larga de joyas y, a veces, una corona.
                int clean = Random.Range(0, 3);
                Props.JewelLine(seg, clean, 7f, 6, false);
                if (i > 4 && Random.value < 0.35f)
                {
                    Props.Crown(seg, Props.LaneX(clean), 16.5f, 2.4f);
                }
                if (i > 4 && Random.value < 0.3f)
                {
                    Props.PowerUp(seg, clean, 22f, Random.value < 0.6f);
                }
                return;
            }

            int free = Random.Range(0, 3);
            for (int guard = 0; guard < 3 && blocked.Contains(free); guard++)
            {
                free = (free + 1) % 3;
            }

            Props.JewelLine(seg, free, 18.5f, Random.Range(4, 7), false);
            if (Random.value < 0.22f)
            {
                Props.Crown(seg, Props.LaneX(free), 23.5f, 2.4f);
            }

            if (i > 4 && Random.value < 0.24f)
            {
                powerStreak++;
                Props.PowerUp(seg, free, 22f, powerStreak % 2 == 1);
            }
        }

        /// <summary>
        /// La primera vez que aparece un obstáculo durante la partida, avisa de
        /// qué es y de la acción que lo evita. Se espacian para no saturar.
        /// </summary>
        void NoteHazard(int kind)
        {
            if (kind < 0 || kind >= seen.Length) return;
            if (game == null || game.State != GameState.Playing) return;
            if (seen[kind] || Time.time < nextHintAt) return;
            seen[kind] = true;
            nextHintAt = Time.time + 3.4f;
            game.CoachHazard(kind);
        }

        void Update()
        {
            float maxZ = -999f;
            for (int i = segments.Count - 1; i >= 0; i--)
            {
                var s = segments[i];
                if (s == null)
                {
                    segments.RemoveAt(i);
                    continue;
                }
                float z = s.Z;
                if (z < -36f)
                {
                    Destroy(s.gameObject);
                    segments.RemoveAt(i);
                    continue;
                }
                if (z > maxZ) maxZ = z;
            }

            if (maxZ < 92f)
            {
                SpawnSegment(maxZ + Props.SegmentLength);
            }
        }
    }

    /// <summary>Tramo móvil: la ciudad corre hacia la cámara.</summary>
    public class Segment : MonoBehaviour
    {
        public TrackSpawner owner;
        Rigidbody body;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public float Z => body != null ? body.position.z : transform.position.z;

        void FixedUpdate()
        {
            if (owner == null) return;
            float speed = owner.CurrentSpeed;
            if (speed <= 0.001f) return;
            body.MovePosition(body.position + Vector3.back * (speed * Time.fixedDeltaTime));
        }
    }
}
