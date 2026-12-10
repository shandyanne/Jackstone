using UnityEngine;
using UnityEngine.Rendering;

namespace Jackstone
{
    public class AimLine : MonoBehaviour
    {
        private LineRenderer line;

        public static AimLine Create(Transform parent)
        {
            GameObject go = new GameObject("AimLine");
            go.transform.SetParent(parent, false);
            return go.AddComponent<AimLine>();
        }

        private void Awake()
        {
            line = GetComponent<LineRenderer>();

            if (line == null)
            {
                line = gameObject.AddComponent<LineRenderer>();
            }

            line.positionCount = 2;
            line.widthMultiplier = 0.055f;
            line.numCapVertices = 4;
            line.useWorldSpace = true;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;

            Shader shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }

            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = new Color(1f, 0.86f, 0.4f, 0.85f);
                line.material = material;
            }

            line.enabled = false;
        }

        public void Show(Vector3 from, Vector3 to)
        {
            if (line == null)
            {
                return;
            }

            line.enabled = true;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }

        public void Hide()
        {
            if (line != null)
            {
                line.enabled = false;
            }
        }
    }
}
