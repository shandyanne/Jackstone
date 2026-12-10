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

        public event Action<float> Tossed;
        public event Action<int> Bounced;
        public event Action ApexReached;
        public event Action Lost;

        public bool IsFlying { get; private set; }
        public int BounceCount { get; private set; }
        public float FlightTime { get { return IsFlying ? Time.time - tossTime : 0f; } }
        public float MaxHeight { get; private set; }

        private float baseSpeed = 7f;
        private float bounceHeight = 0.75f;
        private float tossTime;
        private bool apexSent;
        private bool catching;
        private bool lostSent;
        private Vector3 catchFrom;
        private float catchTimer;

        private void Awake()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody>();
            }

            ResetToHand();
        }

        public void SetStage(StageData stage)
        {
            if (stage == null)
            {
                return;
            }

            baseSpeed = stage.tossSpeed;
            bounceHeight = stage.bounceHeight;
        }

        public void ResetToHand()
        {
            IsFlying = false;
            catching = false;
            lostSent = false;
            apexSent = false;
            BounceCount = 0;
            tossTime = 0f;
            body.isKinematic = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;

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

            if (GameManager.Instance != null && !GameManager.Instance.BeginToss())
            {
                return;
            }

            if (handAnchor != null)
            {
                transform.position = handAnchor.position;
            }

            body.isKinematic = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = new Vector3(140f, 90f, 0f);

            float speed = baseSpeed * Mathf.Lerp(0.92f, 1.12f, Mathf.Clamp01(power01));
            body.linearVelocity = Vector3.up * speed;

            IsFlying = true;
            catching = false;
            lostSent = false;
            apexSent = false;
            BounceCount = 0;
            tossTime = Time.time;
            MaxHeight = transform.position.y;

            Debug.Log($"[Jackstone] Toss speed={speed:F2} stageSpeed={baseSpeed:F2}");
            Tossed?.Invoke(speed);
        }

        public void CatchToHand()
        {
            IsFlying = false;
            catching = true;
            catchFrom = transform.position;
            catchTimer = 0f;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            Debug.Log("[Jackstone] Catch");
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
                Debug.Log("[Jackstone] Ball lost (timeout)");
                Lost?.Invoke();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!IsFlying || catching || BounceCount >= 2)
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

            BounceCount++;
            Debug.Log($"[Jackstone] Bounce {BounceCount} at t={FlightTime:F2}s");

            if (BounceCount == 1)
            {
                Vector3 velocity = body.linearVelocity;
                velocity.y = Mathf.Sqrt(2f * gravity * bounceHeight);
                body.linearVelocity = velocity;
                Bounced?.Invoke(1);
            }
            else
            {
                Bounced?.Invoke(BounceCount);
                IsFlying = false;
            }
        }
    }
}
