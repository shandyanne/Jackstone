using UnityEngine;

namespace Jackstone
{
    public class StoneView : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private GameObject shadow;
        [SerializeField] private Rigidbody body;
        [SerializeField] private SphereCollider physicsCollider;
        [SerializeField] private float popDuration = 0.15f;
        [SerializeField] private float shadowSize = 0.34f;
        [SerializeField] private float shadowGroundY = 0.012f;

        public bool Available { get; private set; } = true;

        private Vector3 baseScale = Vector3.one;
        private bool popping;
        private float popTimer;
        private Collider tapCollider;

        public float Speed
        {
            get
            {
                if (body == null || body.isKinematic)
                {
                    return 0f;
                }

                return body.linearVelocity.magnitude;
            }
        }

        private void Awake()
        {
            if (visual == null)
            {
                visual = transform;
            }

            baseScale = visual.localScale;
            tapCollider = GetComponent<Collider>();
            EnsurePhysics();
        }

        private void EnsurePhysics()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody>();
            }

            if (body == null)
            {
                body = gameObject.AddComponent<Rigidbody>();
            }

            body.mass = 0.07f;
            body.linearDamping = 1.1f;
            body.angularDamping = 2f;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;

            if (physicsCollider == null)
            {
                SphereCollider existing = null;
                Collider[] colliders = GetComponents<Collider>();
                for (int i = 0; i < colliders.Length; i++)
                {
                    SphereCollider sphere = colliders[i] as SphereCollider;
                    if (sphere != null && !sphere.isTrigger)
                    {
                        existing = sphere;
                        break;
                    }
                }

                if (existing != null)
                {
                    physicsCollider = existing;
                }
                else
                {
                    physicsCollider = gameObject.AddComponent<SphereCollider>();
                }
            }

            physicsCollider.radius = 0.19f;
            physicsCollider.isTrigger = false;
        }

        public void SetScatterPhysics(bool active)
        {
            EnsurePhysics();

            if (active)
            {
                body.isKinematic = false;
                body.WakeUp();
            }
            else
            {
                Halt();
                body.Sleep();
            }

            if (tapCollider != null)
            {
                tapCollider.enabled = !active && Available;
            }
        }

        public void PlaceAt(Vector3 position, Quaternion rotation)
        {
            EnsurePhysics();
            Halt();
            transform.position = position;
            transform.rotation = rotation;
            body.position = position;
            body.rotation = rotation;
        }

        private void Halt()
        {
            if (body == null)
            {
                return;
            }

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.isKinematic = true;
        }

        public void ResetStone()
        {
            gameObject.SetActive(true);
            Available = true;
            popping = false;
            popTimer = 0f;
            visual.localScale = baseScale;

            if (body != null)
            {
                Halt();
            }

            if (shadow != null)
            {
                shadow.SetActive(true);
            }

            if (tapCollider != null)
            {
                tapCollider.enabled = true;
            }
        }

        public void Grab()
        {
            if (!Available)
            {
                return;
            }

            Available = false;
            popping = true;
            popTimer = 0f;

            if (shadow != null)
            {
                shadow.SetActive(false);
            }

            if (tapCollider != null)
            {
                tapCollider.enabled = false;
            }

            if (body != null)
            {
                Halt();
            }
        }

        private void Update()
        {
            SyncShadow();

            if (!popping)
            {
                return;
            }

            popTimer += Time.deltaTime;
            float k = Mathf.Clamp01(popTimer / popDuration);
            float punch = 1f + 0.4f * Mathf.Sin(k * Mathf.PI);
            visual.localScale = baseScale * punch * (1f - k * k);

            if (k >= 1f)
            {
                popping = false;
                gameObject.SetActive(false);
            }
        }

        private void SyncShadow()
        {
            if (shadow == null || !shadow.activeSelf)
            {
                return;
            }

            Vector3 position = transform.position;

            if (!popping && Mathf.Abs(position.x - shadowAnchorX) < 0.0005f &&
                Mathf.Abs(position.z - shadowAnchorZ) < 0.0005f)
            {
                return;
            }

            shadowAnchorX = position.x;
            shadowAnchorZ = position.z;
#if UNITY_EDITOR
            ShadowWrites++;
#endif
            shadow.transform.position = new Vector3(position.x, shadowGroundY, position.z);

            Vector3 scale = shadow.transform.localScale;

            if (!Mathf.Approximately(scale.x, shadowSize) || !Mathf.Approximately(scale.z, shadowSize))
            {
                shadow.transform.localScale = new Vector3(shadowSize, scale.y, shadowSize);
            }
        }

#if UNITY_EDITOR
        public static int ShadowWrites;
#endif
        private float shadowAnchorX = float.NaN;
        private float shadowAnchorZ = float.NaN;
    }
}
