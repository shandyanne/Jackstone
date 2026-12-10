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

        private static readonly string[] StageNames =
        {
            "Ones", "Twos", "Threes", "Fours", "Fives",
            "Sixes", "Sevens", "Eights", "Nines", "Tens"
        };

        private static readonly Vector2[] JackPositions =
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
            Material groundMaterial = CreateSolidMaterial("Assets/Materials/Mat_Ground.mat", new Color(0.62f, 0.73f, 0.87f), 0.25f);
            Material ballMaterial = CreateSolidMaterial("Assets/Materials/Mat_Ball.mat", new Color(0.10f, 0.38f, 0.95f), 0.4f);
            Material[] jackMaterials =
            {
                CreateSolidMaterial("Assets/Materials/Mat_JackBlue.mat", new Color(0.16f, 0.47f, 0.95f), 0.45f),
                CreateSolidMaterial("Assets/Materials/Mat_JackGreen.mat", new Color(0.15f, 0.72f, 0.38f), 0.45f),
                CreateSolidMaterial("Assets/Materials/Mat_JackRed.mat", new Color(0.88f, 0.22f, 0.20f), 0.45f),
                CreateSolidMaterial("Assets/Materials/Mat_JackYellow.mat", new Color(0.97f, 0.82f, 0.18f), 0.45f)
            };
            Material blobMaterial = CreateBlobMaterial("Assets/Materials/Mat_BlobShadow.mat");
            PhysicsMaterial bounceMaterial = CreateBounceMaterial();
            Mesh jackMesh = CreateJackMesh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.50f, 0.58f, 0.72f);
            RenderSettings.fog = false;

            Camera camera = BuildCamera();
            BuildLight();
            BuildGround(groundMaterial);
            Transform handAnchor = BuildHandAnchor();
            BallController ball = BuildBall(handAnchor, ballMaterial, bounceMaterial, blobMaterial);
            StoneSelector jacks = BuildJacks(jackMesh, jackMaterials, blobMaterial);
            BuildManagers(catalog, camera, ball, jacks);
            BuildEventSystem();
            ConfigureRenderPipeline();

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"[Jacks] Could not save scene at {ScenePath}");
                return;
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Jacks] Scene built and saved at {ScenePath} with {catalog.Count} rounds.");
        }

        private static void EnsureFolders()
        {
            CreateFolder("Assets", "ScriptableObjects");
            CreateFolder("Assets/ScriptableObjects", "Stages");
            CreateFolder("Assets", "Materials");
            CreateFolder("Assets", "Meshes");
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

            string[] legacyNames =
            {
                "Isahan", "Dalawahan", "Tatluhan", "Apatan", "Limahan",
                "Animahan", "Pitohan", "Walohan", "Siyaman", "Sampuan"
            };

            for (int i = 0; i < legacyNames.Length; i++)
            {
                string legacyPath = $"Assets/ScriptableObjects/Stages/{legacyNames[i]}.asset";

                if (AssetDatabase.LoadAssetAtPath<StageData>(legacyPath) != null)
                {
                    AssetDatabase.DeleteAsset(legacyPath);
                }
            }

            for (int i = 0; i < StageNames.Length; i++)
            {
                string path = $"Assets/ScriptableObjects/Stages/{StageNames[i]}.asset";
                StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);

                if (stage == null)
                {
                    stage = ScriptableObject.CreateInstance<StageData>();
                    AssetDatabase.CreateAsset(stage, path);
                }

                float t = i / 9f;
                stage.stageNumber = i + 1;
                stage.stageName = StageNames[i];
                stage.requiredJacks = i + 1;
                stage.gravityScale = Mathf.Lerp(1f, 0.3f, t);
                stage.tossApex = 2.35f;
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

        private static Material CreateSolidMaterial(string path, Color color, float smoothness = 0.1f)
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
            material.SetFloat("_Smoothness", smoothness);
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
            camera.backgroundColor = new Color(0.33f, 0.58f, 0.92f);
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
            body.useGravity = false;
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

        private static StoneSelector BuildJacks(Mesh jackMesh, Material[] jackMaterials, Material blobMaterial)
        {
            GameObject root = new GameObject("Jacks");

            for (int i = 0; i < JackPositions.Length; i++)
            {
                Vector2 position = JackPositions[i];
                GameObject jack = new GameObject($"Jack_{i + 1}");
                jack.transform.SetParent(root.transform, false);

                Quaternion rotation = Quaternion.Euler(
                    Mathf.Lerp(18f, 52f, (i % 4) / 3f),
                    i * 41f,
                    Mathf.Lerp(8f, 36f, (i % 3) / 2f));
                jack.transform.rotation = rotation;
                jack.transform.position = new Vector3(position.x, RestingHeight(rotation), position.y);

                MeshFilter filter = jack.AddComponent<MeshFilter>();
                filter.sharedMesh = jackMesh;

                MeshRenderer renderer = jack.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = jackMaterials[i % jackMaterials.Length];
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                SphereCollider collider = jack.AddComponent<SphereCollider>();
                collider.radius = 0.36f;
                collider.isTrigger = true;

                GameObject shadow = MakeBlobShadow($"JackShadow_{i + 1}", new Vector3(position.x, 0f, position.y), 0.64f, blobMaterial);
                shadow.transform.SetParent(root.transform, false);

                StoneView view = jack.AddComponent<StoneView>();
                Bind(view, "visual", jack.transform);
                Bind(view, "shadow", shadow);
            }

            return root.AddComponent<StoneSelector>();
        }

        private static float RestingHeight(Quaternion rotation)
        {
            const float reach = 0.195f;
            float dotX = Mathf.Abs(Vector3.Dot(rotation * Vector3.right, Vector3.up));
            float dotY = Mathf.Abs(Vector3.Dot(rotation * Vector3.up, Vector3.up));
            float dotZ = Mathf.Abs(Vector3.Dot(rotation * Vector3.forward, Vector3.up));
            return reach * Mathf.Max(dotX, Mathf.Max(dotY, dotZ)) + 0.005f;
        }

        private static Mesh CreateJackMesh()
        {
            const string path = "Assets/Meshes/JackMesh.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);

            if (existing != null)
            {
                return existing;
            }

            List<CombineInstance> parts = new List<CombineInstance>();
            Vector3 armScale = new Vector3(0.07f, 0.115f, 0.07f);
            AddPart(parts, PrimitiveType.Cylinder, Vector3.zero, Quaternion.identity, armScale);
            AddPart(parts, PrimitiveType.Cylinder, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), armScale);
            AddPart(parts, PrimitiveType.Cylinder, Vector3.zero, Quaternion.Euler(90f, 0f, 0f), armScale);

            Vector3 knobScale = Vector3.one * 0.10f;

            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 offset = Vector3.zero;
                    offset[axis] = sign * 0.145f;
                    AddPart(parts, PrimitiveType.Sphere, offset, Quaternion.identity, knobScale);
                }
            }

            Mesh mesh = new Mesh { name = "JackMesh" };
            mesh.CombineMeshes(parts.ToArray(), true, true);
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static void AddPart(List<CombineInstance> parts, PrimitiveType type, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject temp = GameObject.CreatePrimitive(type);
            parts.Add(new CombineInstance
            {
                mesh = temp.GetComponent<MeshFilter>().sharedMesh,
                transform = Matrix4x4.TRS(position, rotation, scale)
            });
            Object.DestroyImmediate(temp);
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
