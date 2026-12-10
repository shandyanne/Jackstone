using UnityEngine;

namespace Jackstone
{
    [CreateAssetMenu(fileName = "Stage", menuName = "Jackstone/Stage")]
    public class StageData : ScriptableObject
    {
        public int stageNumber = 1;
        public string filipinoName = "Isahan";
        public string englishName = "Ones";
        public int requiredStones = 1;
        public float tossSpeed = 7f;
        public float bounceHeight = 0.75f;
    }
}
