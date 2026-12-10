using System;
using UnityEngine;

namespace Jackstone
{
    public class StoneSelector : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private GameManager game;
        [SerializeField] private float maxDistance = 50f;

        public int GrabCount { get; private set; }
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

            if (GrabCount >= game.RequiredJacks)
            {
                Debug.Log("[Jacks] Grab rejected: target already reached");
                return true;
            }

            stone.Grab();
            GrabCount++;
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
