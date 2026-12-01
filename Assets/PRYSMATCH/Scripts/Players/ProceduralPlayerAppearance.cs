using System;
using System.Collections.Generic;
using UnityEngine;

namespace Prysmatch.Players
{
    /// <summary>
    /// Runtime-generated original player appearance. Builds smooth anatomical mesh sections,
    /// deterministic identity variation, facial features and kit colours without primitive
    /// GameObjects or third-party player assets.
    /// Attach to the visual root of a PlayerAgent prefab.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProceduralPlayerAppearance : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private int identitySeed;
        [SerializeField] private string playerName = "Generated Player";
        [SerializeField] private bool randomiseOnAwake = true;

        [Header("Team kit")]
        [SerializeField] private Color primaryKit = new Color(0.08f, 0.18f, 0.72f);
        [SerializeField] private Color secondaryKit = Color.white;
        [SerializeField] private Color shortsColour = new Color(0.06f, 0.08f, 0.16f);
        [SerializeField] private Color socksColour = new Color(0.08f, 0.18f, 0.72f);

        [Header("Generated proportions")]
        [SerializeField, Range(0.90f, 1.12f)] private float heightScale = 1f;
        [SerializeField, Range(0.88f, 1.14f)] private float buildScale = 1f;

        private readonly List<Mesh> generatedMeshes = new List<Mesh>();
        private readonly List<Material> generatedMaterials = new List<Material>();
        private Transform visualRoot;
        private System.Random random;

        public string PlayerName => playerName;
        public int IdentitySeed => identitySeed;

        private void Awake()
        {
            if (randomiseOnAwake && identitySeed == 0)
                identitySeed = StableSeed(playerName + name);
            if (visualRoot == null) Generate();
        }

        public void ConfigureIdentity(string displayName, int seed, Color kitPrimary, Color kitSecondary)
        {
            playerName = string.IsNullOrWhiteSpace(displayName) ? "Generated Player" : displayName;
            identitySeed = seed == 0 ? StableSeed(playerName) : seed;
            primaryKit = kitPrimary;
            secondaryKit = kitSecondary;
            if (Application.isPlaying) Generate();
        }

        [ContextMenu("Regenerate Player")]
        public void Generate()
        {
            ClearGenerated();
            random = new System.Random(identitySeed == 0 ? StableSeed(playerName + name) : identitySeed);
            heightScale = Range(0.94f, 1.08f);
            buildScale = Range(0.91f, 1.10f);

            visualRoot = new GameObject("GeneratedHumanVisual").transform;
            visualRoot.SetParent(transform, false);
            visualRoot.localScale = new Vector3(1f, heightScale, 1f);

            Color skin = PickSkinTone();
            Color hair = PickHairColour();
            Color boot = PickBootColour();
            Material skinMat = MakeMaterial("Generated skin", skin);
            Material hairMat = MakeMaterial("Generated hair", hair);
            Material shirtMat = MakeMaterial("Generated kit", primaryKit);
            Material trimMat = MakeMaterial("Generated trim", secondaryKit);
            Material shortsMat = MakeMaterial("Generated shorts", shortsColour);
            Material socksMat = MakeMaterial("Generated socks", socksColour);
            Material bootMat = MakeMaterial("Generated boots", boot);
            Material eyeMat = MakeMaterial("Generated eyes", new Color(0.035f, 0.025f, 0.02f));
            Material whiteMat = MakeMaterial("Generated eye whites", new Color(0.92f, 0.88f, 0.78f));

            float shoulder = 0.39f * buildScale;
            float hip = 0.25f * buildScale;
            float legLength = 0.88f;
            float armLength = 0.64f;

            // Torso is a shaped loft with shoulders, chest, waist and hips, not a capsule.
            AddLoft("Torso", visualRoot, new Vector3(0, 0.85f, 0), shirtMat,
                new[] { new Vector3(0.20f, 0.17f, 0.105f), new Vector3(0.25f, 0.19f, 0.12f),
                        new Vector3(shoulder, 0.17f, 0.115f), new Vector3(shoulder * 0.91f, 0.14f, 0.10f) },
                new[] { 0f, 0.18f, 0.48f, 0.68f });
            AddLoft("Shorts", visualRoot, new Vector3(0, 0.78f, 0), shortsMat,
                new[] { new Vector3(hip, 0.12f, 0.105f), new Vector3(0.23f, 0.13f, 0.11f),
                        new Vector3(0.19f, 0.10f, 0.09f) }, new[] { 0f, 0.18f, 0.32f });

            // Neck and sculpted head.
            AddLoft("Neck", visualRoot, new Vector3(0, 1.47f, 0), skinMat,
                new[] { new Vector3(0.075f, 0.065f, 0.065f), new Vector3(0.065f, 0.06f, 0.06f) },
                new[] { 0f, 0.14f });
            Transform head = AddEllipsoid("Head", visualRoot, new Vector3(0, 1.64f, 0.005f),
                new Vector3(Range(0.105f, 0.122f), Range(0.135f, 0.15f), 0.105f), skinMat);
            AddFace(head, skinMat, eyeMat, whiteMat, hairMat);

            // Arms: upper and lower tapered anatomical lofts, angled naturally from shoulders.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * shoulder * 0.93f;
                Transform upperArm = AddLoft(side < 0 ? "LeftUpperArm" : "RightUpperArm", visualRoot,
                    new Vector3(x, 1.48f, 0), skinMat,
                    new[] { new Vector3(0.085f, 0.075f, 0.075f), new Vector3(0.071f, 0.065f, 0.065f),
                            new Vector3(0.055f, 0.05f, 0.05f) }, new[] { 0f, 0.18f, 0.35f });
                upperArm.localRotation = Quaternion.Euler(180f, 0, side * -9f);
                Transform forearm = AddLoft(side < 0 ? "LeftForearm" : "RightForearm", visualRoot,
                    new Vector3(x + side * 0.045f, 1.12f, 0), skinMat,
                    new[] { new Vector3(0.058f, 0.055f, 0.052f), new Vector3(0.048f, 0.045f, 0.044f),
                            new Vector3(0.036f, 0.035f, 0.034f) }, new[] { 0f, 0.15f, 0.30f });
                forearm.localRotation = Quaternion.Euler(180f, 0, side * -5f);
                AddEllipsoid(side < 0 ? "LeftHand" : "RightHand", visualRoot, new Vector3(x + side * 0.065f, 0.79f, 0),
                    new Vector3(0.045f, 0.075f, 0.032f), skinMat);
            }

            // Legs and boots. Distinct thigh, calf and foot silhouettes.
            for (int side = -1; side <= 1; side += 2)
            {
                float lx = side * 0.125f * buildScale;
                AddLoft(side < 0 ? "LeftThigh" : "RightThigh", visualRoot, new Vector3(lx, 0.72f, 0), skinMat,
                    new[] { new Vector3(0.105f, 0.10f, 0.095f), new Vector3(0.09f, 0.085f, 0.08f),
                            new Vector3(0.068f, 0.065f, 0.065f) }, new[] { 0f, 0.18f, 0.36f });
                Transform thigh = visualRoot.Find(side < 0 ? "LeftThigh" : "RightThigh");\n                if (thigh != null) thigh.localRotation = Quaternion.Euler(180f, 0f, 0f);\n                AddEllipsoid("Knee", visualRoot, new Vector3(lx, 0.34f, 0.005f),
                    new Vector3(0.069f, 0.07f, 0.068f), skinMat);
                AddLoft(side < 0 ? "LeftSockCalf" : "RightSockCalf", visualRoot, new Vector3(lx, 0.34f, 0), socksMat,
                    new[] { new Vector3(0.061f, 0.06f, 0.06f), new Vector3(0.052f, 0.05f, 0.05f),
                            new Vector3(0.044f, 0.043f, 0.043f) }, new[] { 0f, 0.17f, 0.34f });
                Transform calf = visualRoot.Find(side < 0 ? "LeftSockCalf" : "RightSockCalf");\n                if (calf != null) calf.localRotation = Quaternion.Euler(180f, 0f, 0f);\n                AddEllipsoid("Boot", visualRoot, new Vector3(lx, 0.075f, 0.045f),
                    new Vector3(0.065f, 0.055f, 0.13f), bootMat);
                AddEllipsoid("BootStudPlate", visualRoot, new Vector3(lx, 0.035f, 0.045f),
                    new Vector3(0.061f, 0.018f, 0.12f), trimMat);
            }

            // Shirt trim and shirt number are geometry/material accents, avoiding text dependencies.
            AddEllipsoid("LeftShoulderTrim", visualRoot, new Vector3(-shoulder * 0.91f, 1.48f, 0),
                new Vector3(0.045f, 0.10f, 0.12f), trimMat);
            AddEllipsoid("RightShoulderTrim", visualRoot, new Vector3(shoulder * 0.91f, 1.48f, 0),
                new Vector3(0.045f, 0.10f, 0.12f), trimMat);

            ProceduralPlayerMotion motion = visualRoot.gameObject.AddComponent<ProceduralPlayerMotion>();
            motion.BindGeneratedRig(visualRoot);
        }

        private void AddFace(Transform head, Material skin, Material eyes, Material whites, Material hair)
        {
            float eyeY = 0.018f;
            for (int side = -1; side <= 1; side += 2)
            {
                AddEllipsoid("EyeWhite", head, new Vector3(side * 0.40f, eyeY * 4f, 0.86f),
                    new Vector3(0.20f, 0.105f, 0.075f), whites);
                AddEllipsoid("Iris", head, new Vector3(side * 0.40f, eyeY * 4f, 0.94f),
                    new Vector3(0.085f, 0.075f, 0.045f), eyes);
                AddEllipsoid("Ear", head, new Vector3(side * 1.0f, -0.04f, 0),
                    new Vector3(0.20f, 0.34f, 0.25f), skin);
            }
            AddEllipsoid("NoseBridge", head, new Vector3(0, -0.18f, 0.94f),
                new Vector3(0.14f, 0.30f, 0.17f), skin);
            AddEllipsoid("NoseTip", head, new Vector3(0, -0.36f, 1.02f),
                new Vector3(0.20f, 0.13f, 0.16f), skin);
            AddEllipsoid("Mouth", head, new Vector3(0, -0.57f, 0.88f),
                new Vector3(0.26f, 0.055f, 0.07f), MakeMaterial("Generated mouth", new Color(0.30f, 0.10f, 0.09f)));
            AddEllipsoid("HairCap", head, new Vector3(0, 0.78f, -0.02f),
                new Vector3(0.96f, 0.38f, 0.90f), hair);
            if (Range(0, 1) > 0.52f)
                AddEllipsoid("HairTop", head, new Vector3(0, 1.02f, -0.10f),
                    new Vector3(0.68f, 0.25f, 0.65f), hair);
        }

        private Transform AddLoft(string partName, Transform parent, Vector3 position, Material material,
            Vector3[] radii, float[] heights)
        {
            Transform part = new GameObject(partName).transform;
            part.SetParent(parent, false);
            part.localPosition = position;
            Mesh mesh = BuildLoftMesh(radii, heights, 16);
            generatedMeshes.Add(mesh);
            MeshFilter filter = part.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = part.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return part;
        }

        private Transform AddEllipsoid(string partName, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            Transform part = new GameObject(partName).transform;
            part.SetParent(parent, false);
            part.localPosition = position;
            part.localScale = scale;
            Mesh mesh = BuildSphereMesh(16, 12);
            generatedMeshes.Add(mesh);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        private Mesh BuildLoftMesh(Vector3[] rings, float[] heights, int sides)
        {
            int count = rings.Length;
            Vector3[] vertices = new Vector3[count * sides];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[(count - 1) * sides * 6];
            for (int r = 0; r < count; r++)
            {
                for (int s = 0; s < sides; s++)
                {
                    float angle = s * Mathf.PI * 2f / sides;
                    int index = r * sides + s;
                    vertices[index] = new Vector3(Mathf.Cos(angle) * rings[r].x,
                        heights[r] * (1.0f + rings[r].y * 0.0f), Mathf.Sin(angle) * rings[r].z);
                    uv[index] = new Vector2((float)s / sides, heights[r]);
                }
            }
            int t = 0;
            for (int r = 0; r < count - 1; r++)
                for (int s = 0; s < sides; s++)
                {
                    int a = r * sides + s;
                    int b = r * sides + (s + 1) % sides;
                    int c = (r + 1) * sides + s;
                    int d = (r + 1) * sides + (s + 1) % sides;
                    triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                    triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
                }
            Mesh mesh = new Mesh { name = "Generated_" + playerName + "_Loft" };
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private Mesh BuildSphereMesh(int longitude, int latitude)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<Vector2> uv = new List<Vector2>();
            List<int> triangles = new List<int>();
            for (int y = 0; y <= latitude; y++)
            {
                float v = (float)y / latitude;
                float phi = v * Mathf.PI;
                for (int x = 0; x <= longitude; x++)
                {
                    float u = (float)x / longitude;
                    float theta = u * Mathf.PI * 2f;
                    vertices.Add(new Vector3(Mathf.Sin(phi) * Mathf.Cos(theta),
                        Mathf.Cos(phi), Mathf.Sin(phi) * Mathf.Sin(theta)));
                    uv.Add(new Vector2(u, v));
                }
            }
            for (int y = 0; y < latitude; y++)
                for (int x = 0; x < longitude; x++)
                {
                    int a = y * (longitude + 1) + x;
                    int b = a + longitude + 1;
                    triangles.Add(a); triangles.Add(b); triangles.Add(a + 1);
                    triangles.Add(a + 1); triangles.Add(b); triangles.Add(b + 1);
                }
            Mesh mesh = new Mesh { name = "Generated_Ellipsoid" };
            mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }

        private Material MakeMaterial(string materialName, Color colour)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader) { name = materialName, color = colour };
            generatedMaterials.Add(material);
            return material;
        }

        private Color PickSkinTone()
        {
            Color[] tones =
            {
                new Color(0.96f, 0.76f, 0.62f), new Color(0.78f, 0.52f, 0.37f),
                new Color(0.57f, 0.34f, 0.23f), new Color(0.36f, 0.22f, 0.16f),
                new Color(0.22f, 0.13f, 0.10f), new Color(0.68f, 0.43f, 0.30f)
            };
            return tones[random.Next(tones.Length)];
        }

        private Color PickHairColour()
        {
            Color[] colours = { new Color(0.035f, 0.025f, 0.02f), new Color(0.12f, 0.065f, 0.03f),
                new Color(0.30f, 0.18f, 0.09f), new Color(0.08f, 0.08f, 0.075f) };
            return colours[random.Next(colours.Length)];
        }

        private Color PickBootColour()
        {
            Color[] colours = { Color.black, Color.white, new Color(0.9f, 0.12f, 0.04f),
                new Color(0.95f, 0.72f, 0.05f), new Color(0.12f, 0.75f, 0.55f) };
            return colours[random.Next(colours.Length)];
        }

        private float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);

        private static int StableSeed(string value)
        {
            unchecked
            {
                int hash = 23;
                string input = string.IsNullOrEmpty(value) ? "PRYSMATCH" : value;
                for (int i = 0; i < input.Length; i++) hash = hash * 31 + input[i];
                return hash == 0 ? 1 : hash;
            }
        }

        private void ClearGenerated()
        {
            if (visualRoot != null)
            {
                if (Application.isPlaying) Destroy(visualRoot.gameObject);
                else DestroyImmediate(visualRoot.gameObject);
            }
            for (int i = 0; i < generatedMeshes.Count; i++)
                if (generatedMeshes[i] != null)
                {
                    if (Application.isPlaying) Destroy(generatedMeshes[i]);
                    else DestroyImmediate(generatedMeshes[i]);
                }
            for (int i = 0; i < generatedMaterials.Count; i++)
                if (generatedMaterials[i] != null)
                {
                    if (Application.isPlaying) Destroy(generatedMaterials[i]);
                    else DestroyImmediate(generatedMaterials[i]);
                }
            generatedMeshes.Clear();
            generatedMaterials.Clear();
        }

        private void OnDestroy() { ClearGenerated(); }
    }
}