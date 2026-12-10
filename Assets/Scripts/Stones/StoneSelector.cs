using System;
using UnityEngine;

namespace Jackstone
{
    public class StoneSelector : MonoBehaviour
    {
        public const float PlayHalfExtent = 1.45f;

        [SerializeField] private Camera cam;
        [SerializeField] private GameManager game;
        [SerializeField] private float maxDistance = 50f;

        public int GrabCount { get; private set; }
        public bool HasLayout { get; private set; }
        public int StoneCount { get { return stones != null ? stones.Length : 0; } }
        public int AvailableCount
        {
            get
            {
                int count = 0;

                if (stones == null)
                {
                    return 0;
                }

                for (int i = 0; i < stones.Length; i++)
                {
                    if (stones[i] != null && stones[i].Available)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private StoneView[] stones = Array.Empty<StoneView>();
        private Vector3[] layoutPositions = Array.Empty<Vector3>();
        private Quaternion[] layoutRotations = Array.Empty<Quaternion>();

        public void CacheStones()
        {
            stones = FindObjectsByType<StoneView>(FindObjectsInactive.Include);
            Debug.Log($"[Jacks] Cached {stones.Length} jacks");
        }

        public void ResetAll()
        {
            GrabCount = 0;

            if (stones == null || stones.Length == 0)
            {
                CacheStones();
            }

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] != null)
                {
                    stones[i].ResetStone();
                }
            }

            if (HasLayout)
            {
                RestoreLayout();
            }
            else
            {
                PlacePile();
            }
        }

        public void ClearLayout()
        {
            HasLayout = false;
        }

        public void CaptureLayout()
        {
            if (stones == null || stones.Length == 0)
            {
                return;
            }

            layoutPositions = new Vector3[stones.Length];
            layoutRotations = new Quaternion[stones.Length];

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] == null)
                {
                    continue;
                }

                layoutPositions[i] = stones[i].transform.position;
                layoutRotations[i] = stones[i].transform.rotation;
            }

            HasLayout = true;
            Debug.Log($"[Jacks] Scatter layout stored for the rest of the run, spread={AverageDistance():F2}");
        }

        public void RestoreLayout()
        {
            if (!HasLayout || stones == null || layoutPositions.Length != stones.Length)
            {
                PlacePile();
                return;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] == null)
                {
                    continue;
                }

                stones[i].SetScatterPhysics(false);
                stones[i].PlaceAt(layoutPositions[i], layoutRotations[i]);
            }
        }

        public void PlacePile()
        {
            if (stones == null)
            {
                return;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] == null)
                {
                    continue;
                }

                Vector2 slot = PileSlot(i);
                Quaternion rotation = Quaternion.Euler(26f + (i % 4) * 9f, i * 37f, 12f + (i % 3) * 11f);
                stones[i].SetScatterPhysics(false);
                stones[i].PlaceAt(new Vector3(slot.x, 0.2f + (i % 2) * 0.01f, slot.y), rotation);
            }
        }

        private static Vector2 PileSlot(int index)
        {
            if (index <= 0)
            {
                return Vector2.zero;
            }

            if (index <= 3)
            {
                float angle = (index - 1) * 120f;
                return Polar(0.42f, angle);
            }

            return Polar(0.80f, (index - 4) * 60f + 30f);
        }

        private static Vector2 Polar(float radius, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians) * radius, Mathf.Sin(radians) * radius);
        }

        public void SetScatterPhysics(bool active)
        {
            if (stones == null)
            {
                return;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] != null)
                {
                    stones[i].SetScatterPhysics(active);
                }
            }
        }

        public bool AllSettled(float maxSpeed)
        {
            if (stones == null)
            {
                return true;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] != null && stones[i].Speed > maxSpeed)
                {
                    return false;
                }
            }

            return true;
        }

        public void ClampAndFreeze()
        {
            if (stones == null)
            {
                return;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                StoneView stone = stones[i];
                if (stone == null)
                {
                    continue;
                }

                Vector3 position = stone.transform.position;
                Vector3 clamped = new Vector3(
                    Mathf.Clamp(position.x, -PlayHalfExtent, PlayHalfExtent),
                    position.y < 0.16f ? 0.2f : position.y,
                    Mathf.Clamp(position.z, -PlayHalfExtent, PlayHalfExtent));

                if ((clamped - position).sqrMagnitude > 0.0001f)
                {
                    stone.PlaceAt(clamped, stone.transform.rotation);
                }

                stone.SetScatterPhysics(false);
            }
        }

        public float AverageDistance()
        {
            if (stones == null || stones.Length == 0)
            {
                return 0f;
            }

            float total = 0f;
            int count = 0;
            for (int i = 0; i < stones.Length; i++)
            {
                if (stones[i] == null)
                {
                    continue;
                }

                Vector3 p = stones[i].transform.position;
                total += new Vector2(p.x, p.z).magnitude;
                count++;
            }

            return count > 0 ? total / count : 0f;
        }

        public float NearestOther(StoneView stone)
        {
            if (stones == null || stone == null)
            {
                return float.MaxValue;
            }

            float nearest = float.MaxValue;
            Vector3 position = stone.transform.position;

            for (int i = 0; i < stones.Length; i++)
            {
                StoneView other = stones[i];
                if (other == null || other == stone)
                {
                    continue;
                }

                float distance = Vector3.Distance(position, other.transform.position);
                if (distance < nearest)
                {
                    nearest = distance;
                }
            }

            return nearest;
        }

        public void ApplyScatterImpulse(Vector3 origin, float power01, float pushStrength)
        {
            if (stones == null)
            {
                return;
            }

            for (int i = 0; i < stones.Length; i++)
            {
                StoneView stone = stones[i];
                if (stone == null)
                {
                    continue;
                }

                Rigidbody body = stone.GetComponent<Rigidbody>();
                if (body == null || body.isKinematic)
                {
                    continue;
                }

                Vector3 away = stone.transform.position - origin;
                away.y = 0f;

                if (away.sqrMagnitude < 0.0004f)
                {
                    float angle = i * 47f * Mathf.Deg2Rad;
                    away = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                }

                away.Normalize();
                float falloff = Mathf.Clamp01(1f - (stone.transform.position - origin).magnitude / 1.3f);
                float magnitude = Mathf.Lerp(0.004f, 0.100f, Mathf.Clamp01(power01)) * pushStrength * (0.45f + falloff * 0.85f);

                body.AddForce(away * magnitude + Vector3.up * magnitude * 0.35f, ForceMode.Impulse);
            }
        }

        public bool TryGrabAt(Vector2 screenPosition)
        {
            if (game == null)
            {
                game = GameManager.Instance;
            }

            if (cam == null)
            {
                cam = Camera.main;
            }

            if (game == null || cam == null || !game.CanGrab)
            {
                return false;
            }

            if (GrabCount >= game.RequiredJacks)
            {
                return false;
            }

            Ray ray = cam.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, ~0, QueryTriggerInteraction.Collide))
            {
                return false;
            }

            StoneView stone = hit.collider.GetComponentInParent<StoneView>();

            if (stone == null)
            {
                return false;
            }

            if (!stone.Available)
            {
                return true;
            }

            stone.Grab();
            GrabCount++;

            if (game != null && NearestOther(stone) < game.TouchDistance)
            {
                game.RegisterTouch();
            }

            Debug.Log($"[Jacks] Grabbed {GrabCount}/{game.RequiredJacks} ({stone.name})");
            game.RegisterGrab(GrabCount);
            return true;
        }

        public StoneView GetStone(int index)
        {
            if (stones == null || index < 0 || index >= stones.Length)
            {
                return null;
            }

            return stones[index];
        }

        public bool TryGrabIndex(int index)
        {
            return TryGrabAt(ScreenCenterOf(index));
        }

        public Vector2 ScreenCenterOf(int index)
        {
            StoneView stone = GetStone(index);

            if (stone == null || cam == null)
            {
                return Vector2.zero;
            }

            return cam.WorldToScreenPoint(stone.transform.position);
        }
    }
}
