using UnityEngine;

namespace Jackstone
{
    [CreateAssetMenu(menuName = "Jackstone/Ball Catalog", fileName = "BallCatalog")]
    public class BallCatalog : ScriptableObject
    {
        public BallData[] balls = new BallData[0];

        public int Count { get { return balls != null ? balls.Length : 0; } }

        public BallData Get(int index)
        {
            if (balls == null || index < 0 || index >= balls.Length)
            {
                return null;
            }

            return balls[index];
        }
    }
}
