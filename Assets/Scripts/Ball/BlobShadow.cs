using UnityEngine;

namespace Jackstone
{
    public class BlobShadow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float groundY = 0.012f;
        [SerializeField] private float baseScale = 0.36f;
        [SerializeField] private float fadeHeight = 3f;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 position = target.position;
            transform.position = new Vector3(position.x, groundY, position.z);
            float height = Mathf.Clamp01((position.y - groundY) / fadeHeight);
            float scale = baseScale * Mathf.Lerp(1f, 0.35f, height);
            transform.localScale = new Vector3(scale, transform.localScale.y, scale);
        }
    }
}
