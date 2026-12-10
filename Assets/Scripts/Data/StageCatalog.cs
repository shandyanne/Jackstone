using UnityEngine;

namespace Jackstone
{
    [CreateAssetMenu(fileName = "StageCatalog", menuName = "Jackstone/Stage Catalog")]
    public class StageCatalog : ScriptableObject
    {
        public StageData[] stages = new StageData[0];

        public int Count
        {
            get { return stages != null ? stages.Length : 0; }
        }

        public StageData Get(int index)
        {
            if (stages == null || stages.Length == 0)
            {
                return null;
            }

            return stages[Mathf.Clamp(index, 0, stages.Length - 1)];
        }
    }
}
