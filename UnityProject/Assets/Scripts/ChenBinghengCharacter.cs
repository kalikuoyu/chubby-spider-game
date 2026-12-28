using UnityEngine;

namespace ChubbySpider
{
    /// <summary>
    /// First silhouette pass for Chen Bingheng. Replace this procedural blockout
    /// with the final sculpted/skinned character asset once the photo likeness pass is ready.
    /// Local forward is +Z.
    /// </summary>
    public static class ChenBinghengCharacter
    {
        public static void Build(Transform root)
        {
            var skin = Mat("Skin_Warm", new Color(0.67f, 0.40f, 0.29f), 0.18f);
            var red = Mat("Suit_Red", new Color(0.62f, 0.025f, 0.045f), 0.34f);
            var blue = Mat("Suit_Blue", new Color(0.018f, 0.12f, 0.39f), 0.42f);
            var dark = Mat("Suit_DarkBlue", new Color(0.012f, 0.035f, 0.12f), 0.38f);
            var white = Mat("Eye_White", new Color(0.92f, 0.94f, 0.96f), 0.24f);
            var black = Mat("Eye_Dark", new Color(0.035f, 0.025f, 0.025f), 0.12f);

            // Broad, heavy silhouette: large abdomen, thick chest, short powerful limbs.
            Part(root, "Suit_Torso", PrimitiveType.Sphere, new Vector3(0, 1.18f, 0), new Vector3(1.22f, 1.03f, 0.78f), red);
            Part(root, "Round_Belly", PrimitiveType.Sphere, new Vector3(0, 0.92f, 0.22f), new Vector3(1.27f, 0.86f, 0.82f), red);
            Part(root, "Upper_Chest", PrimitiveType.Sphere, new Vector3(0, 1.77f, -0.02f), new Vector3(1.12f, 0.56f, 0.69f), red);
            Part(root, "Neck", PrimitiveType.Cylinder, new Vector3(0, 2.12f, 0), new Vector3(0.32f, 0.23f, 0.32f), skin);

            // Bald exposed head; no mask and no hair.
            Part(root, "Bald_Head", PrimitiveType.Sphere, new Vector3(0, 2.55f, 0.04f), new Vector3(0.57f, 0.65f, 0.54f), skin);
            Part(root, "Ear_L", PrimitiveType.Sphere, new Vector3(-0.54f, 2.54f, 0.03f), new Vector3(0.15f, 0.22f, 0.13f), skin);
            Part(root, "Ear_R", PrimitiveType.Sphere, new Vector3(0.54f, 2.54f, 0.03f), new Vector3(0.15f, 0.22f, 0.13f), skin);
            Part(root, "Nose", PrimitiveType.Sphere, new Vector3(0, 2.48f, 0.53f), new Vector3(0.13f, 0.17f, 0.13f), skin);
            Part(root, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.21f, 2.61f, 0.49f), new Vector3(0.14f, 0.085f, 0.055f), white);
            Part(root, "Eye_R", PrimitiveType.Sphere, new Vector3(0.21f, 2.61f, 0.49f), new Vector3(0.14f, 0.085f, 0.055f), white);
            Part(root, "Pupil_L", PrimitiveType.Sphere, new Vector3(-0.21f, 2.60f, 0.54f), new Vector3(0.045f, 0.06f, 0.025f), black);
            Part(root, "Pupil_R", PrimitiveType.Sphere, new Vector3(0.21f, 2.60f, 0.54f), new Vector3(0.045f, 0.06f, 0.025f), black);
            Part(root, "Mouth", PrimitiveType.Sphere, new Vector3(0, 2.29f, 0.48f), new Vector3(0.19f, 0.045f, 0.045f), dark);

            // Thick arms with blue sleeves and red shoulder caps.
            Limb(root, "Arm_L", new Vector3(-0.91f, 1.75f, 0), new Vector3(-1.14f, 1.08f, 0.12f), 0.34f, blue);
            Limb(root, "Arm_R", new Vector3(0.91f, 1.75f, 0), new Vector3(1.14f, 1.08f, 0.12f), 0.34f, blue);
            Part(root, "Shoulder_L", PrimitiveType.Sphere, new Vector3(-0.88f, 1.82f, 0), new Vector3(0.43f, 0.42f, 0.43f), red);
            Part(root, "Shoulder_R", PrimitiveType.Sphere, new Vector3(0.88f, 1.82f, 0), new Vector3(0.43f, 0.42f, 0.43f), red);
            Part(root, "Glove_L", PrimitiveType.Sphere, new Vector3(-1.15f, 0.98f, 0.18f), new Vector3(0.32f, 0.28f, 0.34f), dark);
            Part(root, "Glove_R", PrimitiveType.Sphere, new Vector3(1.15f, 0.98f, 0.18f), new Vector3(0.32f, 0.28f, 0.34f), dark);

            // Heavy legs and broad boots.
            Limb(root, "Leg_L", new Vector3(-0.48f, 0.55f, 0), new Vector3(-0.53f, -0.16f, 0.02f), 0.43f, blue);
            Limb(root, "Leg_R", new Vector3(0.48f, 0.55f, 0), new Vector3(0.53f, -0.16f, 0.02f), 0.43f, blue);
            Part(root, "Boot_L", PrimitiveType.Sphere, new Vector3(-0.53f, -0.28f, 0.20f), new Vector3(0.43f, 0.23f, 0.64f), dark);
            Part(root, "Boot_R", PrimitiveType.Sphere, new Vector3(0.53f, -0.28f, 0.20f), new Vector3(0.43f, 0.23f, 0.64f), dark);

            // Spider insignia on chest, built from clean raised geometry.
            Part(root, "Spider_Core", PrimitiveType.Sphere, new Vector3(0, 1.63f, 0.66f), new Vector3(0.14f, 0.22f, 0.055f), dark);
            for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 3; i++)
            {
                float y = 1.67f - i * 0.13f;
                var leg = Part(root, "Spider_Leg", PrimitiveType.Capsule,
                    new Vector3(side * (0.15f + i * 0.025f), y, 0.67f),
                    new Vector3(0.055f, 0.18f, 0.045f), dark);
                leg.transform.localRotation = Quaternion.Euler(0, 0, side * (35 + i * 12));
            }

            // Procedural animation for the current blockout rig.
            root.gameObject.AddComponent<ChenBinghengAnimation>();
        }

        private static void Limb(Transform root, string name, Vector3 a, Vector3 b, float radius, Material mat)
        {
            // The named object is now a real pivot at the shoulder/hip.
            // The visible capsule is a child, so animation rotates the limb around its joint.
            Vector3 delta = b - a;
            var pivot = new GameObject(name);
            pivot.transform.SetParent(root, false);
            pivot.transform.localPosition = a;
            pivot.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);

            var mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            mesh.name = name + "_Mesh";
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localPosition = new Vector3(0f, delta.magnitude * 0.5f, 0f);
            mesh.transform.localRotation = Quaternion.identity;
            mesh.transform.localScale = new Vector3(radius * 2f, delta.magnitude * 0.5f + radius, radius * 2f);
            var renderer = mesh.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            Object.Destroy(mesh.GetComponent<Collider>());
        }

        private static GameObject Part(Transform root, string name, PrimitiveType shape, Vector3 position, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            go.transform.SetParent(root, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        private static Material Mat(string name, Color color, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader) { name = name, color = color };
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }
    }
}
