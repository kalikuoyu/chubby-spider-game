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
            gameObject.AddComponent<CityStreetLife>();
            var player = new GameObject("ChenBingheng_Player");
            player.transform.position = new Vector3(0, 0.58f, -8);
            var body = player.AddComponent<Rigidbody>();
            body.mass = 92f;
            body.linearDamping = 0.12f;
            body.angularDamping = 4f;
            body.constraints = RigidbodyConstraints.FreezeRotation;
            var playerCollider = player.AddComponent<CapsuleCollider>();
            playerCollider.height = 3.15f;
            playerCollider.radius = 0.61f;
            playerCollider.center = new Vector3(0, 1.22f, 0);
            ChenBinghengCharacter.Build(player.transform);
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
            var combat = gameObject.AddComponent<CombatDirector>();
            combat.Player = player.transform;
            hud.Combat = combat;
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
            Material asphalt = MakeMaterial(new Color(0.12f, 0.14f, 0.16f), 0.72f);
            Material roadMat = MakeMaterial(new Color(0.055f, 0.065f, 0.075f), 0.82f);
            Material concrete = MakeMaterial(new Color(0.34f, 0.37f, 0.40f), 0.38f);
            Material glassBlue = MakeMaterial(new Color(0.055f, 0.16f, 0.23f), 0.82f);
            Material glassLit = MakeMaterial(new Color(0.42f, 0.55f, 0.62f), 0.62f);
            Material trim = MakeMaterial(new Color(0.12f, 0.14f, 0.17f), 0.5f);
            Material lanePaint = MakeMaterial(new Color(0.88f, 0.78f, 0.52f), 0.3f);
            Material sidewalk = MakeMaterial(new Color(0.39f, 0.40f, 0.39f), 0.25f);

            Cube("City_Ground", new Vector3(0, -0.72f, 24), new Vector3(190, 1f, 210), asphalt, false);
            Cube("Main_Road", new Vector3(0, -0.14f, 24), new Vector3(19, 0.08f, 210), roadMat, false);
            Cube("Sidewalk_Left", new Vector3(-11.4f, -0.18f, 24), new Vector3(3.8f, 0.22f, 210), sidewalk, false);
            Cube("Sidewalk_Right", new Vector3(11.4f, -0.18f, 24), new Vector3(3.8f, 0.22f, 210), sidewalk, false);

            // Curbs, dashed lane divider and crosswalks.
            Cube("Curb_Left", new Vector3(-9.35f, -0.02f, 24), new Vector3(0.22f, 0.34f, 210), concrete, false);
            Cube("Curb_Right", new Vector3(9.35f, -0.02f, 24), new Vector3(0.22f, 0.34f, 210), concrete, false);
            for (int z = -70; z < 130; z += 12)
                Cube("Lane_Dash", new Vector3(0, -0.085f, z), new Vector3(0.18f, 0.025f, 5.5f), lanePaint, false);
            for (int i = 0; i < 7; i++)
            {
                float x = -6f + i * 2f;
                Cube("Crosswalk_Stripe", new Vector3(x, -0.075f, 5f), new Vector3(1.1f, 0.025f, 0.55f), lanePaint, false);
            }

            var rng = new System.Random(4271);
            for (int z = -48; z <= 112; z += 28)
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * (17f + (float)rng.NextDouble() * 3.5f);
                float width = 11f + (float)rng.NextDouble() * 5f;
                float depth = 12f + (float)rng.NextDouble() * 5f;
                float height = 22f + (float)rng.NextDouble() * 34f;
                Color facadeColor = new Color(
                    0.24f + (float)rng.NextDouble() * 0.13f,
                    0.27f + (float)rng.NextDouble() * 0.13f,
                    0.30f + (float)rng.NextDouble() * 0.15f);
                Material facade = MakeFacadeMaterial(facadeColor, rng);
                Vector3 center = new Vector3(x, height * 0.5f - 0.18f, z + (float)rng.NextDouble() * 3f);
                var building = Cube("WebAnchor_Building", center,
                    new Vector3(width, height, depth), facade, true);
                building.AddComponent<WebAnchor>();

                AddBuildingFacade(center, new Vector3(width, height, depth),
                    glassBlue, glassLit, trim, concrete, rng);
            }

            // Street furniture and trees kept low-poly for mobile performance.
            for (int z = -38; z < 112; z += 30)
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 12.2f;
                Cube("Street_Lamp_Post", new Vector3(x, 2.2f, z), new Vector3(0.12f, 4.4f, 0.12f), trim, false);
                Cube("Street_Lamp_Arm", new Vector3(x - side * 0.55f, 4.25f, z), new Vector3(1.1f, 0.10f, 0.12f), trim, false);
                Cube("Street_Lamp", new Vector3(x - side * 1.05f, 4.15f, z), new Vector3(0.42f, 0.16f, 0.32f), glassLit, false);
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Street_Tree_Trunk";
                trunk.transform.position = new Vector3(side * 13.3f, 1.0f, z + 5f);
                trunk.transform.localScale = new Vector3(0.28f, 1.0f, 0.28f);
                trunk.GetComponent<Renderer>().sharedMaterial = trim;
                Destroy(trunk.GetComponent<Collider>());
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Street_Tree_Crown";
                crown.transform.position = new Vector3(side * 13.3f, 2.7f, z + 5f);
                crown.transform.localScale = new Vector3(2.2f, 2.4f, 2.2f);
                crown.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.27f, 0.16f), 0.22f);
                Destroy(crown.GetComponent<Collider>());
            }
        }

        private void AddBuildingFacade(Vector3 center, Vector3 size, Material glass,
            Material litGlass, Material trim, Material concrete, System.Random rng)
        {
            float left = center.x - size.x * 0.5f;
            float front = center.z - size.z * 0.5f - 0.06f;
            int floors = Mathf.Clamp(Mathf.FloorToInt(size.y / 4.0f), 3, 8);
            int columns = 3;
            float windowWidth = size.x / (columns + 1.2f);

            // Recessed-looking window grid, horizontal floor bands and vertical mullions.
            for (int floor = 0; floor < floors; floor++)
            {
                float y = center.y - size.y * 0.5f + 2.2f + floor * 4.0f;
                Cube("Facade_Floor_Band", new Vector3(center.x, y - 1.75f, front),
                    new Vector3(size.x * 0.98f, 0.16f, 0.18f), trim, false);

                for (int col = 0; col < columns; col++)
                {
                    float x = left + (col + 0.65f) * (size.x / columns);
                    Material pane = rng.NextDouble() > 0.28 ? glass : litGlass;
                    Cube("Facade_Window", new Vector3(x, y, front - 0.025f),
                        new Vector3(windowWidth * 0.72f, 2.15f, 0.10f), pane, false);
                }
            }

            // Strong facade edges and roof equipment break up the flat silhouette.
            Cube("Facade_Pilaster_Left", new Vector3(left + 0.22f, center.y, front - 0.10f),
                new Vector3(0.34f, size.y, 0.24f), concrete, false);
            Cube("Facade_Pilaster_Right", new Vector3(left + size.x - 0.22f, center.y, front - 0.10f),
                new Vector3(0.34f, size.y, 0.24f), concrete, false);

            for (int floor = 1; floor < floors; floor += 2)
            {
                if (rng.NextDouble() < 0.58)
                {
                    float y = center.y - size.y * 0.5f + 2.2f + floor * 4.0f;
                    float unitX = center.x + (rng.NextDouble() > 0.5 ? 1f : -1f) * size.x * 0.34f;
                    Cube("Facade_AC_Outdoor_Unit", new Vector3(unitX, y - 0.55f, front - 0.30f),
                        new Vector3(0.72f, 0.42f, 0.38f), concrete, false);
                    Cube("Facade_AC_Grille", new Vector3(unitX, y - 0.55f, front - 0.505f),
                        new Vector3(0.48f, 0.24f, 0.025f), trim, false);
                }
            }

            float roofY = center.y + size.y * 0.5f;
            Cube("Roof_Parapet_Front", new Vector3(center.x, roofY + 0.45f, front + size.z * 0.5f),
                new Vector3(size.x, 0.9f, 0.28f), concrete, false);
            Cube("Roof_Utility_Room", new Vector3(center.x + size.x * 0.18f, roofY + 1.1f, center.z),
                new Vector3(size.x * 0.28f, 1.8f, size.z * 0.32f), trim, false);
            Cube("Roof_Antenna_Mast", new Vector3(center.x - size.x * 0.22f, roofY + 2.4f, center.z),
                new Vector3(0.09f, 2.6f, 0.09f), trim, false);
            Cube("Roof_Water_Tank", new Vector3(center.x - size.x * 0.20f, roofY + 1.25f, center.z + size.z * 0.22f),
                new Vector3(1.35f, 1.05f, 1.35f), glass, false);

            // A small subset gets balconies, avoiding excessive draw calls.
            if (size.x > 13f && size.y > 32f)
            {
                for (int floor = 1; floor < floors; floor += 3)
                {
                    float y = center.y - size.y * 0.5f + 2.2f + floor * 4.0f;
                    Cube("Balcony_Slab", new Vector3(center.x, y - 1.0f, front - 0.72f),
                        new Vector3(size.x * 0.72f, 0.14f, 1.35f), concrete, false);
                    Cube("Balcony_Railing", new Vector3(center.x, y - 0.45f, front - 1.30f),
                        new Vector3(size.x * 0.72f, 0.75f, 0.08f), trim, false);
                }
            }

            // Ground-floor shopfront.
            Cube("Storefront_Glass", new Vector3(center.x, center.y - size.y * 0.5f + 1.55f, front - 0.04f),
                new Vector3(size.x * 0.78f, 2.8f, 0.12f), litGlass, false);
            Cube("Storefront_Canopy", new Vector3(center.x, center.y - size.y * 0.5f + 3.1f, front - 0.48f),
                new Vector3(size.x * 0.92f, 0.22f, 1.0f), trim, false);
        }

        private GameObject Cube(string objectName, Vector3 position, Vector3 scale,
            Material material, bool keepCollider)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = objectName;
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!keepCollider) Destroy(go.GetComponent<Collider>());
            return go;
        }

        private Material MakeFacadeMaterial(Color baseColor, System.Random rng)
        {
            // A compact shared-resolution facade texture adds window rhythm and subtle
            // concrete variation without spawning hundreds of extra window meshes.
            const int resolution = 256;
            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
            texture.name = "Procedural_Architectural_Facade";
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[resolution * resolution];
            Color darkGlass = new Color(0.025f, 0.075f, 0.105f, 1f);
            Color frame = new Color(baseColor.r * 0.62f, baseColor.g * 0.62f, baseColor.b * 0.62f, 1f);
            Color warmGlass = new Color(0.72f, 0.57f, 0.34f, 1f);
            const int columns = 6;
            const int rows = 10;
            int cellW = resolution / columns;
            int cellH = resolution / rows;

            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float noise = 0.94f + (float)rng.NextDouble() * 0.12f;
                pixels[y * resolution + x] = new Color(
                    Mathf.Clamp01(baseColor.r * noise),
                    Mathf.Clamp01(baseColor.g * noise),
                    Mathf.Clamp01(baseColor.b * noise), 1f);
            }

            for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
            {
                int x0 = col * cellW + 5;
                int x1 = (col + 1) * cellW - 5;
                int y0 = row * cellH + 5;
                int y1 = (row + 1) * cellH - 5;
                bool lit = rng.NextDouble() > 0.73;
                Color pane = lit ? warmGlass : darkGlass;
                for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    bool mullion = x == x0 || x == x1 - 1 || y == y0 || y == y1 - 1
                        || x == (x0 + x1) / 2;
                    pixels[y * resolution + x] = mullion ? frame : pane;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader);
            material.name = "Facade_PBR_Textured";
            material.color = Color.white;
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            else if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.24f);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.12f);
            return material;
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
