using UnityEngine;
using UnityEngine.Rendering;

namespace ChubbySpider
{
    public sealed class RuntimeBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (FindFirstObjectByType<RuntimeBootstrap>() == null)
                new GameObject("ChubbySpider_Runtime").AddComponent<RuntimeBootstrap>();
        }

        private void Awake()
        {
            if (FindObjectsByType<RuntimeBootstrap>(FindObjectsSortMode.None).Length > 1)
            {
                Destroy(gameObject);
                return;
            }
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            BuildLighting();
            BuildCity();
            var player = new GameObject("ChenBingheng_Player");
            player.transform.position = new Vector3(0, 2.2f, -8);
            var body = player.AddComponent<Rigidbody>();
            body.mass = 92f;
            body.linearDamping = 0.12f;
            body.angularDamping = 4f;
            body.constraints = RigidbodyConstraints.FreezeRotation;
            player.AddComponent<CapsuleCollider>();
            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "TemporaryCharacterBlockout";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localScale = new Vector3(1.35f, 1.15f, 1.1f);
            visual.transform.localPosition = new Vector3(0, 0.2f, 0);
            Destroy(visual.GetComponent<Collider>());
            var motor = player.AddComponent<SpiderMotor>();
            var cameraRoot = new GameObject("ThirdPersonCamera");
            cameraRoot.transform.position = player.transform.position + new Vector3(0, 2.5f, -7);
            var cam = cameraRoot.AddComponent<Camera>();
            cam.fieldOfView = 68;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 700;
            cameraRoot.AddComponent<AudioListener>();
            var follow = cameraRoot.AddComponent<FollowCamera>();
            follow.Target = player.transform;
            motor.CameraTransform = cameraRoot.transform;
            var hud = gameObject.AddComponent<TouchHUD>();
            hud.Motor = motor;
            hud.CameraRig = follow;
        }

        private void BuildLighting()
        {
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.05f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.48f, 0.58f, 0.68f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0018f;
            var sun = new GameObject("Sun_KeyLight").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.35f;
            sun.color = new Color(1f, 0.91f, 0.78f);
            sun.transform.rotation = Quaternion.Euler(48, -32, 0);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.82f;
        }

        private void BuildCity()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Asphalt_Block";
            ground.transform.position = new Vector3(0, -0.65f, 22);
            ground.transform.localScale = new Vector3(150, 1, 180);
            ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.14f, 0.16f), 0.82f);
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Main_Road";
            road.transform.position = new Vector3(0, -0.12f, 22);
            road.transform.localScale = new Vector3(19, 0.04f, 180);
            road.GetComponent<Renderer>().material = MakeMaterial(new Color(0.075f, 0.085f, 0.095f), 0.92f);
            var rng = new System.Random(4271);
            for (int z = -42; z < 112; z += 18)
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * (16 + (float)rng.NextDouble() * 9);
                float w = 10 + (float)rng.NextDouble() * 7;
                float d = 12 + (float)rng.NextDouble() * 8;
                float h = 18 + (float)rng.NextDouble() * 65;
                var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = "CityBuilding_Blockout";
                building.transform.position = new Vector3(x, h * 0.5f - 0.1f, z + (float)rng.NextDouble() * 4);
                building.transform.localScale = new Vector3(w, h, d);
                building.GetComponent<Renderer>().material = MakeMaterial(
                    new Color(0.24f + (float)rng.NextDouble() * 0.18f, 0.28f + (float)rng.NextDouble() * 0.16f, 0.32f + (float)rng.NextDouble() * 0.18f), 0.48f);
                building.AddComponent<WebAnchor>();
                AddWindowBands(building.transform.position, building.transform.localScale, rng);
            }
            for (int z = -35; z < 110; z += 12)
            {
                var dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dash.name = "Road_Marking";
                dash.transform.position = new Vector3(0, -0.085f, z);
                dash.transform.localScale = new Vector3(0.18f, 0.025f, 5.5f);
                dash.GetComponent<Renderer>().material = MakeMaterial(new Color(0.82f, 0.78f, 0.58f), 0.65f);
            }
        }

        private void AddWindowBands(Vector3 center, Vector3 size, System.Random rng)
        {
            var glass = MakeMaterial(new Color(0.10f, 0.22f, 0.31f), 0.18f);
            glass.EnableKeyword("_METALLICGLOSSMAP");
            for (float y = 3.5f; y < size.y - 2; y += 4.2f)
            {
                var strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                strip.name = "Facade_Glass_Band";
                strip.transform.position = new Vector3(center.x, center.y - size.y * 0.5f + y, center.z - size.z * 0.501f);
                strip.transform.localScale = new Vector3(size.x * 0.88f, 1.2f, 0.08f);
                strip.GetComponent<Renderer>().material = glass;
                Destroy(strip.GetComponent<Collider>());
            }
        }

        private Material MakeMaterial(Color color, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }
    }
}
