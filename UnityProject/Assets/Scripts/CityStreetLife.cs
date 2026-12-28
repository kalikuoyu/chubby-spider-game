using System.Collections.Generic;
using UnityEngine;

namespace ChubbySpider
{
    /// <summary>
    /// Lightweight v1 street dressing: traffic, signals, storefronts and readable road signs.
    /// Uses shared primitive meshes/materials and no colliders on decorative pieces.
    /// </summary>
    public sealed class CityStreetLife : MonoBehaviour
    {
        private sealed class TrafficCar
        {
            public Transform root;
            public float speed;
            public float minZ;
            public float maxZ;
            public int direction;
        }

        private readonly List<TrafficCar> cars = new List<TrafficCar>();
        private Material carRed, carBlue, carWhite, carYellow, rubber, lampBlack, signalRed, signalAmber, signalGreen, signBlue, signWhite;
        private float signalClock;
        private int lastSignalPhase = -1;

        private void Start()
        {
            BuildMaterials();
            BuildTraffic();
            BuildTrafficSignals();
            BuildStreetSigns();
            BuildStorefronts();
            BuildStreetFurniture();
        }

        private void Update()
        {
            signalClock += Time.deltaTime;
            int phase = Mathf.FloorToInt(signalClock / 5f) % 3;
            if (phase != lastSignalPhase)
            {
                SetSignal(phase);
                lastSignalPhase = phase;
            }
            for (int i = 0; i < cars.Count; i++)
            {
                TrafficCar car = cars[i];
                Vector3 p = car.root.position;
                p.z += car.speed * car.direction * Time.deltaTime;
                if (p.z > car.maxZ) p.z = car.minZ;
                if (p.z < car.minZ) p.z = car.maxZ;
                car.root.position = p;
            }
        }

        private void BuildMaterials()
        {
            carRed = Mat(new Color(0.55f, 0.045f, 0.035f), 0.62f);
            carBlue = Mat(new Color(0.035f, 0.12f, 0.38f), 0.7f);
            carWhite = Mat(new Color(0.72f, 0.76f, 0.78f), 0.68f);
            carYellow = Mat(new Color(0.82f, 0.56f, 0.08f), 0.62f);
            rubber = Mat(new Color(0.018f, 0.022f, 0.026f), 0.12f);
            lampBlack = Mat(new Color(0.045f, 0.055f, 0.065f), 0.38f);
            signalRed = Emissive(new Color(0.9f, 0.025f, 0.018f));
            signalAmber = Emissive(new Color(1f, 0.42f, 0.015f));
            signalGreen = Emissive(new Color(0.025f, 0.8f, 0.12f));
            signBlue = Mat(new Color(0.025f, 0.16f, 0.42f), 0.28f);
            signWhite = Mat(new Color(0.88f, 0.9f, 0.88f), 0.22f);
        }

        private void BuildTraffic()
        {
            Material[] paints = { carRed, carBlue, carWhite, carYellow };
            for (int i = 0; i < 8; i++)
            {
                int direction = (i % 2 == 0) ? 1 : -1;
                float x = direction > 0 ? -4.2f : 4.2f;
                float z = -55f + i * 24f;
                var root = new GameObject("Traffic_Car_" + i).transform;
                root.position = new Vector3(x, 0.18f, z);
                root.rotation = direction > 0 ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);
                Make(root, PrimitiveType.Cube, "Car_Body", new Vector3(0, 0.48f, 0), new Vector3(1.75f, 0.58f, 3.35f), paints[i % paints.Length]);
                Make(root, PrimitiveType.Cube, "Car_Cabin", new Vector3(0, 0.96f, -0.12f), new Vector3(1.35f, 0.55f, 1.65f), signWhite);
                for (int side = -1; side <= 1; side += 2)
                for (int axle = -1; axle <= 1; axle += 2)
                {
                    var wheel = Make(root, PrimitiveType.Cylinder, "Car_Wheel",
                        new Vector3(side * 0.91f, 0.28f, axle * 1.0f), new Vector3(0.28f, 0.13f, 0.28f), rubber);
                    wheel.localRotation = Quaternion.Euler(0, 0, 90);
                }
                Make(root, PrimitiveType.Cube, "Headlamp_L", new Vector3(-0.55f, 0.47f, 1.69f), new Vector3(0.32f, 0.18f, 0.05f), signWhite);
                Make(root, PrimitiveType.Cube, "Headlamp_R", new Vector3(0.55f, 0.47f, 1.69f), new Vector3(0.32f, 0.18f, 0.05f), signWhite);
                cars.Add(new TrafficCar { root = root, speed = 4.2f + (i % 3) * 1.1f, minZ = -70f, maxZ = 125f, direction = direction });
            }
        }

        private void BuildTrafficSignals()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 9.1f;
                float z = 5.8f;
                Make(null, PrimitiveType.Cube, "Traffic_Signal_Post", new Vector3(x, 3.2f, z), new Vector3(0.16f, 6.4f, 0.16f), lampBlack);
                Make(null, PrimitiveType.Cube, "Traffic_Signal_Housing", new Vector3(x - side * 0.3f, 5.2f, z), new Vector3(0.58f, 1.65f, 0.45f), lampBlack);
                var housing = new GameObject("Traffic_Signal_Lamps").transform;
                housing.position = new Vector3(x - side * 0.3f, 5.2f, z - 0.24f);
                Make(housing, PrimitiveType.Sphere, "Red_Lamp", new Vector3(0, 0.48f, 0), Vector3.one * 0.28f, signalRed);
                Make(housing, PrimitiveType.Sphere, "Amber_Lamp", new Vector3(0, 0, 0), Vector3.one * 0.28f, signalAmber);
                Make(housing, PrimitiveType.Sphere, "Green_Lamp", new Vector3(0, -0.48f, 0), Vector3.one * 0.28f, signalGreen);
                housing.gameObject.name = "Traffic_Signal_Lamps_" + side;
            }
        }

        private void SetSignal(int phase)
        {
            // Materials are shared; toggling emission intensity keeps the three aspects legible.
            SetEmission(signalRed, phase == 0 ? 1.8f : 0.12f);
            SetEmission(signalAmber, phase == 1 ? 1.8f : 0.12f);
            SetEmission(signalGreen, phase == 2 ? 1.8f : 0.12f);
        }

        private void BuildStreetSigns()
        {
            string[] labels = { "CITY CENTER", "WEB ZONE", "CXY DISTRICT", "MAIN STREET" };
            for (int i = 0; i < labels.Length; i++)
            {
                float z = -28f + i * 43f;
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * 12.6f;
                    Make(null, PrimitiveType.Cylinder, "Road_Sign_Pole", new Vector3(x, 2.1f, z), new Vector3(0.075f, 2.1f, 0.075f), lampBlack);
                    var board = Make(null, PrimitiveType.Cube, "Road_Sign_Board", new Vector3(x, 4.05f, z), new Vector3(2.7f, 0.95f, 0.12f), signBlue);
                    board.rotation = Quaternion.Euler(0, side > 0 ? 180f : 0f, 0);
                    // Label is placed on the front-facing side as a world-space text mesh.
                    var textObject = new GameObject("Road_Sign_Text");
                    textObject.transform.SetParent(board, false);
                    textObject.transform.localPosition = new Vector3(0, 0, -0.065f);
                    textObject.transform.localRotation = Quaternion.identity;
                    var textMesh = textObject.AddComponent<TextMesh>();
                    textMesh.text = labels[i];
                    textMesh.fontSize = 42;
                    textMesh.characterSize = 0.035f;
                    textMesh.anchor = TextAnchor.MiddleCenter;
                    textMesh.alignment = TextAlignment.Center;
                    textMesh.color = Color.white;
                }
            }
        }

        private void BuildStorefronts()
        {
            for (int i = 0; i < 6; i++)
            {
                int side = i % 2 == 0 ? -1 : 1;
                float z = -42f + i * 29f;
                float x = side * 14.2f;
                var awning = Make(null, PrimitiveType.Cube, "Store_Awning", new Vector3(x, 3.3f, z), new Vector3(5.8f, 0.34f, 1.2f), i % 3 == 0 ? carRed : signBlue);
                awning.rotation = Quaternion.Euler(0, side > 0 ? 180f : 0f, 0);
                Make(null, PrimitiveType.Cube, "Storefront_Display", new Vector3(x, 1.65f, z + (side > 0 ? 0.4f : -0.4f)), new Vector3(5.2f, 2.8f, 0.14f), signWhite);
                var sign = new GameObject("Storefront_Name");
                sign.transform.position = new Vector3(x, 3.55f, z + (side > 0 ? 0.95f : -0.95f));
                sign.transform.rotation = Quaternion.Euler(0, side > 0 ? 180f : 0f, 0);
                var tm = sign.AddComponent<TextMesh>();
                tm.text = i % 2 == 0 ? "WEB CAFE" : "CITY MARKET";
                tm.fontSize = 48;
                tm.characterSize = 0.045f;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.alignment = TextAlignment.Center;
                tm.color = Color.white;
            }
        }

        private void BuildStreetFurniture()
        {
            for (int i = 0; i < 8; i++)
            {
                float z = -50f + i * 24f;
                int side = i % 2 == 0 ? -1 : 1;
                float x = side * 11.9f;
                Make(null, PrimitiveType.Cube, "Street_Bench_Seat", new Vector3(x, 0.65f, z), new Vector3(2.0f, 0.14f, 0.58f), carWhite);
                Make(null, PrimitiveType.Cube, "Street_Bench_Back", new Vector3(x, 1.1f, z - 0.23f), new Vector3(2.0f, 0.78f, 0.14f), carWhite);
                Make(null, PrimitiveType.Cylinder, "Street_Bin", new Vector3(x + side * 1.7f, 0.55f, z), new Vector3(0.34f, 0.55f, 0.34f), lampBlack);
            }
        }

        private Transform Make(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
            }
            else go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return go.transform;
        }

        private Material Mat(Color color, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }

        private Material Emissive(Color color)
        {
            Material mat = Mat(color, 0.35f);
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 0.12f);
            }
            return mat;
        }

        private void SetEmission(Material mat, float intensity)
        {
            if (mat != null && mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", mat.color * intensity);
        }
    }
}