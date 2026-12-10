using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class BallSetup
    {
        [MenuItem("Tools/Jackstone/Create Ball Assets")]
        public static void CreateBallAssets()
        {
            EnsureFolder("Assets/Resources");

            BallData medium = CreateBall("Ball_Medium", "Medium", 0.20f, 0.55f, 1.00f, 7.5f);
            BallData light = CreateBall("Ball_Light", "Light", 0.14f, 0.65f, 0.75f, 8.5f);
            BallData heavy = CreateBall("Ball_Heavy", "Heavy", 0.32f, 0.42f, 1.35f, 6.6f);

            string path = "Assets/Resources/BallCatalog.asset";
            BallCatalog catalog = AssetDatabase.LoadAssetAtPath<BallCatalog>(path);

            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<BallCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            catalog.balls = new[] { medium, light, heavy };
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[Jackstone] Ball assets ready: {medium.displayName}, {light.displayName}, {heavy.displayName}");
        }

        private static BallData CreateBall(string fileName, string displayName, float mass, float bounciness, float push, float flick)
        {
            string path = $"Assets/Resources/{fileName}.asset";
            BallData data = AssetDatabase.LoadAssetAtPath<BallData>(path);

            if (data == null)
            {
                data = ScriptableObject.CreateInstance<BallData>();
                AssetDatabase.CreateAsset(data, path);
            }

            data.displayName = displayName;
            data.mass = mass;
            data.bounciness = bounciness;
            data.pushStrength = push;
            data.flickSpeed = flick;
            data.Validate();
            EditorUtility.SetDirty(data);
            return data;
        }

        private static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }
        }
    }
}
