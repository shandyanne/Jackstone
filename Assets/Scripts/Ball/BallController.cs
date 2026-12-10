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

        public event Action Tossed;
        public event Action ApexReached;
        public event Action Grounded;
        public event Action Lost;

        public bool IsFlying { get; private set; }
        public float FlightTime { get { return IsFlying ? Time.time - tossTime : 0f; } }
        public float MaxHeight { get; private set; }

        private float gravityScale = 1f;
        private float apexHeight = 2.35f;
        private float tossTime;
        private bool apexSent;
        private bool catching;
        private bool lostSent;
        private bool groundedSent;
        private Vector3 catchFrom;
        private float catchTimer;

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

        public void ResetToHand()
        {
            IsFlying = false;
            catching = false;
            lostSent = false;
            apexSent = false;
            groundedSent = false;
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

            float effectiveGravity = gravity * gravityScale;
            float speed = Mathf.Sqrt(2f * effectiveGravity * apexHeight) * Mathf.Lerp(0.96f, 1.06f, Mathf.Clamp01(power01));

            body.isKinematic = false;
            body.linearVelocity = Vector3.up * speed;
            body.angularVelocity = new Vector3(220f, 140f, 90f);

            IsFlying = true;
            catching = false;
            lostSent = false;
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
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            Debug.Log("[Jacks] Catch");
        }

        private void FixedUpdate()
        {
            if (IsFlying && !catching)
            {
                body.linearVelocity += Vector3.down * (gravity * gravityScale * Time.fixedDeltaTime);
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

            groundedSent = true;
            float hitTime = FlightTime;
            IsFlying = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            Debug.Log($"[Jacks] Ball hit the ground at t={hitTime:F2}s");
            Grounded?.Invoke();
        }
    }
}
