using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Jackstone.EditorTools
{
    public static class JackstoneSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Jackstone.unity";
        private const string CatalogPath = "Assets/ScriptableObjects/StageCatalog.asset";
        private const float BallAnchorY = 0.65f;

        private static readonly string[] FilipinoNames =
        {
            "Isahan", "Dalawahan", "Tatluhan", "Apatan", "Limahan",
            "Animahan", "Pitohan", "Walohan", "Siyaman", "Sampuan"
        };

        private static readonly string[] EnglishNames =
        {
            "Ones", "Twos", "Threes", "Fours", "Fives",
            "Sixes", "Sevens", "Eights", "Nines", "Tens"
        };

        private static readonly Vector2[] StonePositions =
        {
            new Vector2(-0.55f, 1.05f),
            new Vector2(0.05f, 1.30f),
            new Vector2(0.65f, 0.95f),
            new Vector2(-0.95f, 0.45f),
            new Vector2(-0.15f, 0.55f),
            new Vector2(0.60f, 0.35f),
            new Vector2(1.00f, 0.10f),
            new Vector2(-0.70f, -0.15f),
            new Vector2(0.10f, -0.10f),
            new Vector2(0.80f, -0.45f)
        };

        public static void Execute()
        {
            Build();
        }

        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[Jackstone] Leave play mode before building the scene.");
                return;
            }

            EnsureFolders();
            StageCatalog catalog = CreateStages();
            Material groundMaterial = CreateSolidMaterial("Assets/Materials/Mat_Ground.mat", new Color(0.46f, 0.31f, 0.21f));
            Material stoneMaterial = CreateSolidMaterial("Assets/Materials/Mat_Stone.mat", new Color(0.68f, 0.66f, 0.60f));
            Material ballMaterial = CreateSolidMaterial("Assets/Materials/Mat_Ball.mat", new Color(0.93f, 0.36f, 0.24f));
            Material blobMaterial = CreateBlobMaterial("Assets/Materials/Mat_BlobShadow.mat");
            PhysicsMaterial bounceMaterial = CreateBounceMaterial();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.50f, 0.44f);
            RenderSettings.fog = false;

            Camera camera = BuildCamera();
            BuildLight();
            BuildGround(groundMaterial);
            Transform handAnchor = BuildHandAnchor();
            BallController ball = BuildBall(handAnchor, ballMaterial, bounceMaterial, blobMaterial);
            StoneSelector stones = BuildStones(stoneMaterial, blobMaterial);
            BuildManagers(catalog, camera, ball, stones);
            BuildEventSystem();
            ConfigureRenderPipeline();

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"[Jackstone] Could not save scene at {ScenePath}");
                return;
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Jackstone] Scene built and saved at {ScenePath} with {catalog.Count} stages.");
        }

        private static void EnsureFolders()
        {
            CreateFolder("Assets", "ScriptableObjects");
            CreateFolder("Assets/ScriptableObjects", "Stages");
            CreateFolder("Assets", "Materials");
            CreateFolder("Assets", "Scenes");
        }

        private static void CreateFolder(string parent, string folder)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{folder}"))
            {
                AssetDatabase.CreateFolder(parent, folder);
            }
        }

        private static StageCatalog CreateStages()
        {
            List<StageData> stages = new List<StageData>();

            for (int i = 0; i < FilipinoNames.Length; i++)
            {
                string path = $"Assets/ScriptableObjects/Stages/{FilipinoNames[i]}.asset";
                StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);

                if (stage == null)
                {
                    stage = ScriptableObject.CreateInstance<StageData>();
                    AssetDatabase.CreateAsset(stage, path);
                }

                float t = i / 9f;
                stage.stageNumber = i + 1;
                stage.filipinoName = FilipinoNames[i];
                stage.englishName = EnglishNames[i];
                stage.requiredStones = i + 1;
                stage.tossSpeed = Mathf.Lerp(7.2f, 4.9f, t);
                stage.bounceHeight = Mathf.Lerp(0.85f, 0.55f, t);
                EditorUtility.SetDirty(stage);
                stages.Add(stage);
            }

            StageCatalog catalog = AssetDatabase.LoadAssetAtPath<StageCatalog>(CatalogPath);

            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<StageCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.stages = stages.ToArray();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static Material CreateSolidMaterial(string path, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(shader);
                material.name = System.IO.Path.GetFileNameWithoutExtension(path);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.SetColor("_BaseColor", color);
            material.SetColor("_Color", color);
            material.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateBlobMaterial(string path)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(shader);
                material.name = "Mat_BlobShadow";
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            Color shadow = new Color(0f, 0f, 0f, 0.3f);
            material.SetColor("_BaseColor", shadow);
            material.SetColor("_Color", shadow);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static PhysicsMaterial CreateBounceMaterial()
        {
            const string path = "Assets/Materials/BallBounce.asset";
            PhysicsMaterial material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);

            if (material == null)
            {
                material = new PhysicsMaterial("BallBounce");
                AssetDatabase.CreateAsset(material, path);
            }

            material.bounciness = 0.62f;
            material.dynamicFriction = 0.15f;
            material.staticFriction = 0.15f;
            material.bounceCombine = PhysicsMaterialCombine.Maximum;
            material.frictionCombine = PhysicsMaterialCombine.Minimum;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Camera BuildCamera()
        {
            GameObject cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 4.4f, -4.9f);
            cameraGo.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 0.3f, 0.35f) - cameraGo.transform.position);

            Camera camera = cameraGo.GetComponent<Camera>();
            camera.fieldOfView = 50f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 40f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.87f, 0.68f, 0.48f);
            camera.allowHDR = false;
            camera.allowMSAA = false;
            return camera;
        }

        private static void BuildLight()
        {
            GameObject lightGo = new GameObject("Directional Light", typeof(Light));
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            Light light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
            light.intensity = 1.25f;
            light.color = new Color(1f, 0.95f, 0.86f);
        }

        private static void BuildGround(Material groundMaterial)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.15f, 0.6f);
            ground.transform.localScale = new Vector3(8f, 0.3f, 8f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;
        }

        private static Transform BuildHandAnchor()
        {
            GameObject hand = new GameObject("HandAnchor");
            hand.transform.position = new Vector3(0f, BallAnchorY, -1.15f);
            return hand.transform;
        }

        private static BallController BuildBall(Transform handAnchor, Material ballMaterial, PhysicsMaterial bounceMaterial, Material blobMaterial)
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Ball";
            ball.transform.position = handAnchor.position;
            ball.transform.localScale = Vector3.one * 0.28f;
            ball.GetComponent<MeshRenderer>().sharedMaterial = ballMaterial;

            SphereCollider collider = ball.GetComponent<SphereCollider>();
            collider.sharedMaterial = bounceMaterial;
            collider.radius = 0.5f;

            Rigidbody body = ball.AddComponent<Rigidbody>();
            body.mass = 0.2f;
            body.useGravity = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            BallController controller = ball.AddComponent<BallController>();
            Bind(controller, "body", body);
            Bind(controller, "handAnchor", handAnchor);

            GameObject shadow = MakeBlobShadow("BallShadow", ball.transform.position, 0.62f, blobMaterial);
            BlobShadow blob = shadow.AddComponent<BlobShadow>();
            Bind(blob, "target", ball.transform);
            return controller;
        }

        private static StoneSelector BuildStones(Material stoneMaterial, Material blobMaterial)
        {
            GameObject root = new GameObject("Stones");
            float[] scaleJitter = { 1.00f, 0.92f, 1.06f, 0.96f, 1.02f, 0.90f, 1.04f, 0.98f, 0.94f, 1.08f };

            for (int i = 0; i < StonePositions.Length; i++)
            {
                Vector2 position = StonePositions[i];
                GameObject stone = new GameObject($"Stone_{i + 1}");
                stone.transform.SetParent(root.transform, false);
                stone.transform.position = new Vector3(position.x, 0.13f, position.y);
                stone.transform.rotation = Quaternion.Euler(0f, i * 37f, 0f);

                SphereCollider collider = stone.AddComponent<SphereCollider>();
                collider.radius = 0.36f;
                collider.isTrigger = true;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                visual.name = "Visual";
                Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.transform.SetParent(stone.transform, false);
                visual.transform.localPosition = Vector3.zero;
                float size = 0.36f * scaleJitter[i];
                visual.transform.localScale = new Vector3(size, size * 0.62f, size);
                visual.GetComponent<MeshRenderer>().sharedMaterial = stoneMaterial;

                StoneView view = stone.AddComponent<StoneView>();
                Bind(view, "visual", visual.transform);

                string shadowName = $"StoneShadow_{i + 1}";
                GameObject shadow = MakeBlobShadow(shadowName, new Vector3(position.x, 0f, position.y), 0.56f, blobMaterial);
                shadow.transform.SetParent(root.transform, false);
            }

            StoneSelector selector = root.AddComponent<StoneSelector>();
            return selector;
        }

        private static GameObject MakeBlobShadow(string name, Vector3 position, float size, Material material)
        {
            GameObject shadow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shadow.name = name;
            Object.DestroyImmediate(shadow.GetComponent<Collider>());
            shadow.transform.position = new Vector3(position.x, 0.012f, position.z);
            shadow.transform.localScale = new Vector3(size, 0.0025f, size);
            MeshRenderer renderer = shadow.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return shadow;
        }

        private static void BuildManagers(StageCatalog catalog, Camera camera, BallController ball, StoneSelector stones)
        {
            GameObject gameGo = new GameObject("Game");
            GameManager game = gameGo.AddComponent<GameManager>();
            UIManager ui = gameGo.AddComponent<UIManager>();
            AudioManager audio = gameGo.AddComponent<AudioManager>();
            AudioSource source = gameGo.AddComponent<AudioSource>();
            PointerInput pointer = gameGo.AddComponent<PointerInput>();
            gameGo.AddComponent<RuntimeBootstrap>();

            Bind(game, "catalog", catalog);
            Bind(game, "ball", ball);
            Bind(game, "stones", stones);
            Bind(game, "ui", ui);
            Bind(game, "audio", audio);

            Bind(ui, "game", game);
            Bind(audio, "source", source);
            Bind(stones, "cam", camera);
            Bind(stones, "game", game);
            Bind(pointer, "cam", camera);
            Bind(pointer, "ball", ball);
            Bind(pointer, "stones", stones);
        }

        private static void BuildEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            eventSystem.transform.position = Vector3.zero;
        }

        private static void ConfigureRenderPipeline()
        {
            ScriptableObject pipeline = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/Mobile_RPAsset.asset");

            if (pipeline == null)
            {
                Debug.LogWarning("[Jackstone] Mobile_RPAsset not found; shadows left as-is.");
                return;
            }

            SerializedObject serialized = new SerializedObject(pipeline);
            SetBool(serialized, "m_MainLightShadowsSupported", false);
            SetBool(serialized, "m_AdditionalLightShadowsSupported", false);
            SetBool(serialized, "m_SoftShadowsSupported", false);
            SetBool(serialized, "m_SupportsHDR", false);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }

        private static void SetBool(SerializedObject serialized, string property, bool value)
        {
            SerializedProperty prop = serialized.FindProperty(property);

            if (prop != null)
            {
                prop.boolValue = value;
            }
        }

        private static void Bind(Object target, string field, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[Jackstone] Field '{field}' not found on {target.GetType().Name}");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
