using System;
using UnityEngine;

namespace Jackstone
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallController : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private Transform handAnchor;
        [SerializeField] private float gravity = 9.81f;
        [SerializeField] private float catchDuration = 0.22f;
        [SerializeField] private float roundTimeout = 6f;
        [SerializeField] private int allowedBounces = 1;
        [SerializeField] private BallData ballData;

        public event Action Tossed;
        public event Action ApexReached;
        public event Action Bounced;
        public event Action ScatterHit;
        public event Action Grounded;
        public event Action Lost;

        public bool IsFlying { get; private set; }
        public bool IsScattering { get { return scattering; } }
        public bool ScatterImpacted { get { return scatterImpact; } }
        public float FlightTime { get { return IsFlying ? Time.time - tossTime : 0f; } }
        public float MaxHeight { get; private set; }
        public int BounceCount { get { return bounceCount; } }
        public float ScatterPeak { get; private set; }

        private float gravityScale = 1f;
        private float apexHeight = 2.35f;
        private float tossTime;
        private bool apexSent;
        private bool catching;
        private bool scattering;
        private bool scatterImpact;
        private bool lostSent;
        private bool groundedSent;
        private int bounceCount;
        private Vector3 catchFrom;
        private float catchTimer;
        private float flickSpeed = 7.5f;
        private float pushStrength = 1f;
        private PhysicsMaterial bounceMaterial;

        public float PushStrength { get { return pushStrength; } }
        public BallData Data { get { return ballData; } }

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

        private void Awake()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody>();
            }

            body.useGravity = false;
            ResetToHand();
        }

        public void SetStage(StageData stage)
        {
            if (stage == null)
            {
                return;
            }

            gravityScale = Mathf.Max(0.1f, stage.gravityScale);
            apexHeight = Mathf.Max(0.5f, stage.tossApex);
        }

        public void ApplyBall(BallData data)
        {
            if (data == null)
            {
                return;
            }

            data.Validate();
            ballData = data;
            body.mass = data.mass;
            flickSpeed = data.flickSpeed;
            pushStrength = data.pushStrength;

            SphereCollider sphere = GetComponent<SphereCollider>();
            if (sphere != null)
            {
                if (bounceMaterial == null)
                {
                    bounceMaterial = new PhysicsMaterial("Jacks ball bounce");
                    bounceMaterial.dynamicFriction = 0.45f;
                    bounceMaterial.staticFriction = 0.45f;
                }

                bounceMaterial.bounciness = data.bounciness;
                sphere.sharedMaterial = bounceMaterial;
            }

            Debug.Log($"[Jacks] Ball applied name={data.displayName} mass={data.mass:F2} bounce={data.bounciness:F2} push={data.pushStrength:F2} flick={data.flickSpeed:F2}");
        }

        public void Flick(Vector3 direction, float power01)
        {
            if (IsFlying || direction.sqrMagnitude < 0.0001f)
            {
                Debug.Log("[Jacks] Flick ignored");
                return;
            }

            if (handAnchor != null)
            {
                transform.position = handAnchor.position;
            }

            float speed = Mathf.Lerp(flickSpeed * 0.22f, flickSpeed * 1.00f, Mathf.Clamp01(power01)) * pushStrength;
            float power = Mathf.Clamp01(power01);
            Vector3 start = transform.position;
            Vector3 target = start + direction;
            target.y = 0.22f;

            Vector3 flat = target - start;
            flat.y = 0f;
            float reach = Mathf.Lerp(0.55f, 1.0f, power);
            Vector3 landing = start + flat * reach;
            landing.y = 0.22f;

            float flight = Mathf.Lerp(1.2f, 1.0f, power) * (7.5f / Mathf.Max(1f, flickSpeed));
            Vector3 launch = (landing - start) / flight;
            launch.y += 0.5f * gravity * flight;
            speed = launch.magnitude;

            IsFlying = true;
            scattering = true;
            scatterImpact = false;
            catching = false;
            lostSent = false;
            bounceCount = 0;
            apexSent = false;
            groundedSent = false;
            tossTime = Time.time;
            MaxHeight = transform.position.y;
            ScatterPeak = transform.position.y;

            body.isKinematic = false;
            body.linearVelocity = launch;
            body.angularVelocity = new Vector3(160f, 40f, 260f);

            Debug.Log($"[Jacks] Flick speed={speed:F2} power={power01:F2} arc={launch.y:F2} landing={landing}");
        }

        public void StopScatter()
        {
            scattering = false;
            scatterImpact = false;
            IsFlying = false;
            Halt();
        }

        public void ResetToHand()
        {
            IsFlying = false;
            catching = false;
            scattering = false;
            scatterImpact = false;
            lostSent = false;
            bounceCount = 0;
            apexSent = false;
            groundedSent = false;
            tossTime = 0f;
            Halt();

            if (handAnchor != null)
            {
                transform.position = handAnchor.position;
            }

            transform.rotation = Quaternion.identity;
            MaxHeight = transform.position.y;
        }

        public void Toss(float power01)
        {
            if (IsFlying)
            {
                return;
            }

            GameManager game = GameManager.Instance;

            if (game != null && game.State != GameState.Toss && !game.BeginToss())
            {
                return;
            }

            if (handAnchor != null)
            {
                transform.position = handAnchor.position;
            }

            float effectiveGravity = gravity * gravityScale;
            float speed = Mathf.Sqrt(2f * effectiveGravity * apexHeight) * Mathf.Lerp(0.96f, 1.06f, Mathf.Clamp01(power01));

            body.isKinematic = false;
            body.linearVelocity = Vector3.up * speed;
            body.angularVelocity = new Vector3(220f, 140f, 90f);

            IsFlying = true;
            catching = false;
            lostSent = false;
            bounceCount = 0;
            apexSent = false;
            groundedSent = false;
            tossTime = Time.time;
            MaxHeight = transform.position.y;

            Debug.Log($"[Jacks] Toss speed={speed:F2} gravityScale={gravityScale:F2} apex={apexHeight:F2}");
            Tossed?.Invoke();
        }

        public void CatchToHand()
        {
            IsFlying = false;
            catching = true;
            catchFrom = transform.position;
            catchTimer = 0f;
            Halt();
            Debug.Log("[Jacks] Catch");
        }

        private void FixedUpdate()
        {
            if (IsFlying && !catching)
            {
                float scale = scattering ? 1f : gravityScale;
                body.linearVelocity += Vector3.down * (gravity * scale * Time.fixedDeltaTime);
            }
        }

        private void Update()
        {
            if (catching)
            {
                catchTimer += Time.deltaTime;
                float k = Mathf.Clamp01(catchTimer / catchDuration);
                k = k * k * (3f - 2f * k);

                if (handAnchor != null)
                {
                    transform.position = Vector3.Lerp(catchFrom, handAnchor.position, k);
                }

                if (k >= 1f)
                {
                    catching = false;
                }

                return;
            }

            if (!IsFlying)
            {
                return;
            }

            if (scattering)
            {
                ScatterPeak = Mathf.Max(ScatterPeak, transform.position.y);
                return;
            }

            if (transform.position.y > MaxHeight)
            {
                MaxHeight = transform.position.y;
            }

            if (!apexSent && body.linearVelocity.y <= 0f && FlightTime > 0.15f)
            {
                apexSent = true;
                ApexReached?.Invoke();
            }

            if (!lostSent && FlightTime > roundTimeout)
            {
                lostSent = true;
                IsFlying = false;
                Debug.Log("[Jacks] Ball lost (timeout)");
                Lost?.Invoke();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (scattering)
            {
                if (!scatterImpact && collision.contactCount > 0)
                {
                    scatterImpact = true;
                    Debug.Log($"[Jacks] Ball hit the pile at t={FlightTime:F2}s");
                    ScatterHit?.Invoke();
                }

                return;
            }

            if (!IsFlying || catching || groundedSent)
            {
                return;
            }

            if (collision.contactCount == 0)
            {
                return;
            }

            if (Vector3.Dot(collision.GetContact(0).normal, Vector3.up) < 0.5f)
            {
                return;
            }

            if (collision.collider.GetComponentInParent<StoneView>() != null)
            {
                return;
            }

            bounceCount++;

            if (bounceCount <= allowedBounces)
            {
                Debug.Log($"[Jacks] Bounce {bounceCount} at t={FlightTime:F2}s");
                Bounced?.Invoke();
                return;
            }

            groundedSent = true;
            float hitTime = FlightTime;
            IsFlying = false;
            Halt();
            Debug.Log($"[Jacks] Ball hit the ground {bounceCount} times at t={hitTime:F2}s");
            Grounded?.Invoke();
        }
    }
}
