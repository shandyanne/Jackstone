using UnityEngine;

namespace Jackstone
{
    [CreateAssetMenu(fileName = "Stage", menuName = "Jackstone/Stage")]
    public class StageData : ScriptableObject
    {
        public int stageNumber = 1;
        public string stageName = "Ones";
        public int requiredJacks = 1;
        [Tooltip("Gravity multiplier. Lower values give more airtime for bigger pick-ups.")]
        public float gravityScale = 1f;
        public float tossApex = 2.35f;
    }
}
