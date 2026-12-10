using UnityEngine;

namespace Jackstone
{
    public class StoneView : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private GameObject shadow;
        [SerializeField] private float popDuration = 0.15f;

        public bool Available { get; private set; } = true;

        private Vector3 baseScale = Vector3.one;
        private bool popping;
        private float popTimer;
        private Collider tapCollider;

        private void Awake()
        {
            if (visual == null)
            {
                visual = transform;
            }

            baseScale = visual.localScale;
            tapCollider = GetComponent<Collider>();
        }

        public void ResetStone()
        {
            gameObject.SetActive(true);
            Available = true;
            popping = false;
            popTimer = 0f;
            visual.localScale = baseScale;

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
        }

        private void Update()
        {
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
    }
}
