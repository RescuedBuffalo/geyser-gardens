using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    internal readonly struct LowPolyAnimalRig
    {
        public LowPolyAnimalRig(
            Transform body,
            Transform shoulder,
            Transform head,
            Transform leftWing = null,
            Transform rightWing = null)
        {
            Body = body;
            Shoulder = shoulder;
            Head = head;
            LeftWing = leftWing;
            RightWing = rightWing;
        }

        public Transform Body { get; }
        public Transform Shoulder { get; }
        public Transform Head { get; }
        public Transform LeftWing { get; }
        public Transform RightWing { get; }
    }

    internal static class LowPolyAnimalFactory
    {
        public static LowPolyAnimalRig BuildBison(
            Transform parent,
            ArtPalette palette,
            bool calf = false,
            int variation = 0)
        {
            float young = calf ? 0.72f : 1f;
            Transform body = Anchor("Body Breathing Rig", parent);
            Ellipsoid(
                "Faceted Torso",
                body,
                new Vector3(-0.18f, 1.16f, 0f),
                new Vector3(2.48f, 1.34f, 1.16f) * young,
                palette.Bison,
                8,
                5);
            Ellipsoid(
                "Rear Flank",
                body,
                new Vector3(-0.92f, 1.12f, 0f),
                new Vector3(1.38f, 1.24f, 1.12f) * young,
                palette.Bison,
                7,
                4);

            Transform shoulder = Anchor("Shoulder Breathing Rig", parent);
            Ellipsoid(
                "High Shoulder Hump",
                shoulder,
                new Vector3(0.62f, 1.61f, 0f),
                new Vector3(1.48f, 1.42f, 1.18f) * young,
                palette.Bison,
                7,
                4);
            Ellipsoid(
                "Dark Wool Mantle",
                shoulder,
                new Vector3(0.93f, 1.44f, 0f),
                new Vector3(1.18f, 1.24f, 1.2f) * young,
                palette.Wood,
                7,
                4);

            Transform head = Anchor("Head Look Rig", parent);
            Ellipsoid(
                "Forehead",
                head,
                new Vector3(1.62f, 1.25f, 0f),
                new Vector3(0.98f, 0.88f, 0.86f) * young,
                palette.Wood,
                7,
                4);
            Ellipsoid(
                "Muzzle",
                head,
                new Vector3(2.12f, 1.08f, 0f),
                new Vector3(0.76f, 0.48f, 0.62f) * young,
                palette.Bison,
                7,
                4);
            Ellipsoid(
                "Nose",
                head,
                new Vector3(2.47f, 1.06f, 0f),
                new Vector3(0.24f, 0.23f, 0.42f) * young,
                palette.Basalt,
                6,
                3);

            for (int side = -1; side <= 1; side += 2)
            {
                Ellipsoid(
                    $"Eye {side}",
                    head,
                    new Vector3(1.95f, 1.36f, side * 0.39f) * young,
                    Vector3.one * 0.09f,
                    palette.Basalt,
                    5,
                    3);
                Cone(
                    $"Ear {side}",
                    head,
                    new Vector3(1.43f, 1.59f, side * 0.46f) * young,
                    new Vector3(0.19f, 0.38f, 0.18f) * young,
                    palette.Bison,
                    new Vector3(18f, 0f, side * -42f));
                TaperedCylinder(
                    $"Horn Root {side}",
                    head,
                    new Vector3(1.62f, 1.56f, side * 0.48f) * young,
                    new Vector3(0.14f, 0.38f, 0.14f) * young,
                    palette.Wood,
                    new Vector3(25f, 0f, side * -58f),
                    6,
                    0.8f,
                    0.42f);
                TaperedCylinder(
                    $"Horn Tip {side}",
                    head,
                    new Vector3(1.72f, 1.76f, side * 0.67f) * young,
                    new Vector3(0.10f, 0.34f, 0.10f) * young,
                    palette.Wood,
                    new Vector3(side * -24f, 0f, side * -18f),
                    6,
                    0.7f,
                    0.04f);
            }

            for (int tuft = 0; tuft < 5; tuft++)
            {
                float lateral = (tuft - 2) * 0.16f;
                Cone(
                    $"Beard Tuft {tuft + 1}",
                    head,
                    new Vector3(
                        1.82f + Mathf.Abs(lateral) * 0.25f,
                        0.72f - Mathf.Abs(lateral) * 0.12f,
                        lateral) * young,
                    new Vector3(0.18f, 0.48f, 0.18f) * young,
                    palette.Wood,
                    new Vector3(0f, 0f, 180f));
            }

            Vector3[] legs =
            {
                new Vector3(-0.88f, 0.58f, -0.41f),
                new Vector3(-0.88f, 0.58f, 0.41f),
                new Vector3(0.72f, 0.6f, -0.43f),
                new Vector3(0.72f, 0.6f, 0.43f)
            };
            for (int i = 0; i < legs.Length; i++)
            {
                Vector3 position = legs[i] * young;
                TaperedCylinder(
                    $"Leg {i + 1}",
                    parent,
                    position,
                    new Vector3(0.25f, 0.82f, 0.25f) * young,
                    i >= 2 ? palette.Wood : palette.Bison,
                    Vector3.zero,
                    6,
                    0.72f,
                    0.5f);
                Ellipsoid(
                    $"Hoof {i + 1}",
                    parent,
                    new Vector3(
                        position.x + 0.08f,
                        0.15f * young,
                        position.z),
                    new Vector3(0.34f, 0.2f, 0.30f) * young,
                    palette.Basalt,
                    6,
                    3);
            }

            TaperedCylinder(
                "Tail",
                parent,
                new Vector3(-1.53f, 1.18f, 0f) * young,
                new Vector3(0.12f, 0.72f, 0.12f) * young,
                palette.Bison,
                new Vector3(0f, 0f, 58f),
                5,
                0.8f,
                0.35f);
            Ellipsoid(
                "Tail Brush",
                parent,
                new Vector3(-1.84f, 0.86f, 0f) * young,
                new Vector3(0.28f, 0.42f, 0.28f) * young,
                palette.Wood,
                6,
                3);

            if (variation % 3 == 1)
            {
                Ellipsoid(
                    "Warm Shoulder Mark",
                    shoulder,
                    new Vector3(0.83f, 1.82f, -0.44f) * young,
                    new Vector3(0.58f, 0.42f, 0.10f) * young,
                    palette.Bison,
                    6,
                    3);
            }

            return new LowPolyAnimalRig(body, shoulder, head);
        }

        public static LowPolyAnimalRig BuildElk(
            Transform parent,
            ArtPalette palette,
            bool antlered,
            bool calf = false)
        {
            float young = calf ? 0.76f : 1f;
            Transform body = Anchor("Elk Body Rig", parent);
            Ellipsoid(
                "Elk Torso",
                body,
                new Vector3(-0.1f, 1.08f, 0f),
                new Vector3(2.05f, 1.05f, 0.76f) * young,
                palette.Elk,
                8,
                4);
            Ellipsoid(
                "Cream Rump",
                body,
                new Vector3(-0.92f, 1.14f, 0f),
                new Vector3(0.62f, 0.76f, 0.78f) * young,
                palette.Wood,
                7,
                4);
            Transform shoulder = Anchor("Elk Shoulder Rig", parent);
            Ellipsoid(
                "Dark Shoulder",
                shoulder,
                new Vector3(0.55f, 1.2f, 0f),
                new Vector3(0.92f, 1.02f, 0.78f) * young,
                palette.Wood,
                7,
                4);
            TaperedCylinder(
                "Upright Neck",
                shoulder,
                new Vector3(0.9f, 1.75f, 0f) * young,
                new Vector3(0.46f, 1.24f, 0.46f) * young,
                palette.Wood,
                new Vector3(0f, 0f, -22f),
                7,
                0.8f,
                0.58f);
            Transform head = Anchor("Elk Head Rig", parent);
            Ellipsoid(
                "Elk Head",
                head,
                new Vector3(1.3f, 2.28f, 0f) * young,
                new Vector3(0.82f, 0.55f, 0.5f) * young,
                palette.Elk,
                7,
                4);
            Ellipsoid(
                "Elk Muzzle",
                head,
                new Vector3(1.7f, 2.17f, 0f) * young,
                new Vector3(0.48f, 0.3f, 0.38f) * young,
                palette.Wood,
                6,
                3);
            for (int side = -1; side <= 1; side += 2)
            {
                Ellipsoid(
                    $"Elk Eye {side}",
                    head,
                    new Vector3(1.52f, 2.38f, side * 0.23f) * young,
                    Vector3.one * 0.065f,
                    palette.Basalt,
                    5,
                    3);
                Cone(
                    $"Elk Ear {side}",
                    head,
                    new Vector3(1.08f, 2.56f, side * 0.28f) * young,
                    new Vector3(0.16f, 0.42f, 0.16f) * young,
                    palette.Elk,
                    new Vector3(10f, 0f, side * -38f));
                if (antlered && !calf)
                {
                    BuildAntler(head, palette, side);
                }
            }

            BuildSlenderLegs(parent, palette, young, 0.6f, 0.25f);
            return new LowPolyAnimalRig(body, shoulder, head);
        }

        public static LowPolyAnimalRig BuildFox(
            Transform parent,
            ArtPalette palette,
            bool kit = false)
        {
            float young = kit ? 0.72f : 1f;
            Transform body = Anchor("Fox Body Rig", parent);
            Ellipsoid(
                "Fox Torso",
                body,
                new Vector3(-0.1f, 0.6f, 0f),
                new Vector3(1.48f, 0.64f, 0.52f) * young,
                palette.Fox,
                8,
                4);
            Ellipsoid(
                "Fox Chest",
                body,
                new Vector3(0.46f, 0.66f, 0f),
                new Vector3(0.58f, 0.72f, 0.54f) * young,
                palette.Wood,
                7,
                4);
            Transform head = Anchor("Fox Head Rig", parent);
            Ellipsoid(
                "Fox Face",
                head,
                new Vector3(0.86f, 0.85f, 0f) * young,
                new Vector3(0.68f, 0.62f, 0.58f) * young,
                palette.Fox,
                7,
                4);
            TaperedCylinder(
                "Fox Muzzle",
                head,
                new Vector3(1.25f, 0.78f, 0f) * young,
                new Vector3(0.25f, 0.56f, 0.25f) * young,
                palette.Wood,
                new Vector3(0f, 0f, -90f),
                6,
                0.8f,
                0.3f);
            Ellipsoid(
                "Fox Nose",
                head,
                new Vector3(1.54f, 0.78f, 0f) * young,
                Vector3.one * 0.14f * young,
                palette.Basalt,
                5,
                3);
            for (int side = -1; side <= 1; side += 2)
            {
                Cone(
                    $"Fox Ear {side}",
                    head,
                    new Vector3(0.68f, 1.25f, side * 0.24f) * young,
                    new Vector3(0.22f, 0.52f, 0.22f) * young,
                    palette.Basalt,
                    new Vector3(0f, 0f, side * -8f));
                Ellipsoid(
                    $"Fox Eye {side}",
                    head,
                    new Vector3(1.1f, 0.94f, side * 0.27f) * young,
                    Vector3.one * 0.07f,
                    palette.Basalt,
                    5,
                    3);
            }

            Vector3 tailOrigin = new Vector3(-0.92f, 0.69f, 0f) * young;
            for (int segment = 0; segment < 4; segment++)
            {
                Ellipsoid(
                    $"Fox Tail {segment + 1}",
                    parent,
                    tailOrigin +
                    new Vector3(
                        -segment * 0.42f,
                        segment * 0.10f,
                        0f) * young,
                    new Vector3(
                        0.64f - segment * 0.06f,
                        0.42f - segment * 0.025f,
                        0.4f - segment * 0.025f) * young,
                    segment == 3 ? palette.Wood : palette.Fox,
                    7,
                    4);
            }

            BuildFoxLegs(parent, palette, young);
            return new LowPolyAnimalRig(body, body, head);
        }

        public static LowPolyAnimalRig BuildGoose(
            Transform parent,
            ArtPalette palette)
        {
            Transform body = Anchor("Goose Body Rig", parent);
            Ellipsoid(
                "Goose Body",
                body,
                new Vector3(0f, 0.42f, 0f),
                new Vector3(1.12f, 0.7f, 0.66f),
                palette.RegionalGround,
                8,
                4);
            Ellipsoid(
                "White Rump",
                body,
                new Vector3(-0.42f, 0.43f, 0f),
                new Vector3(0.56f, 0.5f, 0.6f),
                palette.Wood,
                7,
                4);
            Transform neck = Anchor("Goose Neck Rig", parent);
            TaperedCylinder(
                "Black Neck",
                neck,
                new Vector3(0.62f, 0.82f, 0f),
                new Vector3(0.2f, 0.95f, 0.2f),
                palette.Basalt,
                new Vector3(0f, 0f, -28f),
                7,
                0.75f,
                0.55f);
            Transform head = Anchor("Goose Head Rig", parent);
            Ellipsoid(
                "Goose Head",
                head,
                new Vector3(0.9f, 1.24f, 0f),
                new Vector3(0.44f, 0.42f, 0.4f),
                palette.Basalt,
                7,
                4);
            Ellipsoid(
                "White Cheek",
                head,
                new Vector3(1.02f, 1.24f, -0.34f),
                new Vector3(0.26f, 0.18f, 0.08f),
                palette.Wood,
                6,
                3);
            TaperedCylinder(
                "Orange Bill",
                head,
                new Vector3(1.27f, 1.2f, 0f),
                new Vector3(0.14f, 0.48f, 0.18f),
                palette.SteamWarm,
                new Vector3(0f, 0f, -90f),
                6,
                0.85f,
                0.25f);
            Transform leftWing = Ellipsoid(
                "Left Wing",
                parent,
                new Vector3(-0.1f, 0.52f, -0.48f),
                new Vector3(0.92f, 0.18f, 0.56f),
                palette.RegionalGround,
                7,
                3);
            Transform rightWing = Ellipsoid(
                "Right Wing",
                parent,
                new Vector3(-0.1f, 0.52f, 0.48f),
                new Vector3(0.92f, 0.18f, 0.56f),
                palette.RegionalGround,
                7,
                3);
            BuildGooseLeg(parent, palette, -0.25f);
            BuildGooseLeg(parent, palette, 0.25f);
            return new LowPolyAnimalRig(
                body,
                neck,
                head,
                leftWing,
                rightWing);
        }

        private static void BuildAntler(
            Transform parent,
            ArtPalette palette,
            int side)
        {
            Vector3 root = new Vector3(1.18f, 2.73f, side * 0.18f);
            TaperedCylinder(
                $"Antler Beam {side}",
                parent,
                root,
                new Vector3(0.07f, 0.88f, 0.07f),
                palette.Wood,
                new Vector3(side * -9f, 0f, side * -18f),
                5,
                1f,
                0.45f);
            for (int tine = 0; tine < 3; tine++)
            {
                TaperedCylinder(
                    $"Antler Tine {side} {tine + 1}",
                    parent,
                    root +
                    new Vector3(
                        -0.05f + tine * 0.08f,
                        0.18f + tine * 0.25f,
                        side * (0.08f + tine * 0.03f)),
                    new Vector3(
                        0.045f,
                        0.42f - tine * 0.04f,
                        0.045f),
                    palette.Wood,
                    new Vector3(
                        side * (28f + tine * 5f),
                        0f,
                        side * -28f),
                    5,
                    0.9f,
                    0.08f);
            }
        }

        private static void BuildSlenderLegs(
            Transform parent,
            ArtPalette palette,
            float scale,
            float foreX,
            float lateral)
        {
            Vector3[] positions =
            {
                new Vector3(-0.68f, 0.48f, -lateral),
                new Vector3(-0.68f, 0.48f, lateral),
                new Vector3(0.58f + foreX * 0.1f, 0.48f, -lateral),
                new Vector3(0.58f + foreX * 0.1f, 0.48f, lateral)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 position = positions[i] * scale;
                TaperedCylinder(
                    $"Elk Leg {i + 1}",
                    parent,
                    position,
                    new Vector3(0.13f, 0.92f, 0.13f) * scale,
                    palette.Basalt,
                    Vector3.zero,
                    5,
                    0.8f,
                    0.52f);
                Ellipsoid(
                    $"Elk Hoof {i + 1}",
                    parent,
                    new Vector3(position.x + 0.04f, 0.1f * scale, position.z),
                    new Vector3(0.2f, 0.12f, 0.18f) * scale,
                    palette.Basalt,
                    5,
                    3);
            }
        }

        private static void BuildFoxLegs(
            Transform parent,
            ArtPalette palette,
            float scale)
        {
            Vector3[] positions =
            {
                new Vector3(-0.48f, 0.28f, -0.19f),
                new Vector3(-0.48f, 0.28f, 0.19f),
                new Vector3(0.45f, 0.28f, -0.19f),
                new Vector3(0.45f, 0.28f, 0.19f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                TaperedCylinder(
                    $"Fox Leg {i + 1}",
                    parent,
                    positions[i] * scale,
                    new Vector3(0.11f, 0.48f, 0.11f) * scale,
                    palette.Basalt,
                    Vector3.zero,
                    5,
                    0.8f,
                    0.5f);
            }
        }

        private static void BuildGooseLeg(
            Transform parent,
            ArtPalette palette,
            float z)
        {
            TaperedCylinder(
                $"Goose Leg {z}",
                parent,
                new Vector3(0f, 0.08f, z),
                new Vector3(0.08f, 0.38f, 0.08f),
                palette.SteamWarm,
                Vector3.zero,
                5,
                0.8f,
                0.65f);
            for (int toe = -1; toe <= 1; toe++)
            {
                TaperedCylinder(
                    $"Goose Toe {z} {toe}",
                    parent,
                    new Vector3(0.18f, -0.08f, z + toe * 0.07f),
                    new Vector3(0.035f, 0.36f, 0.035f),
                    palette.SteamWarm,
                    new Vector3(0f, 0f, -82f),
                    4,
                    0.8f,
                    0.2f);
            }
        }

        private static Transform Anchor(string name, Transform parent)
        {
            GameObject anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            return anchor.transform;
        }

        private static Transform Ellipsoid(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            int segments,
            int rings)
        {
            GameObject part = new GameObject(
                name,
                typeof(MeshFilter),
                typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<MeshFilter>().sharedMesh =
                BuildEllipsoidMesh(segments, rings);
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        private static Transform Cone(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3 euler)
        {
            return TaperedCylinder(
                name,
                parent,
                position,
                scale,
                material,
                euler,
                5,
                1f,
                0f);
        }

        private static Transform TaperedCylinder(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3 euler,
            int sides,
            float bottomRadius,
            float topRadius)
        {
            GameObject part = new GameObject(
                name,
                typeof(MeshFilter),
                typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.Euler(euler);
            part.transform.localScale = scale;
            part.GetComponent<MeshFilter>().sharedMesh =
                BuildTaperedCylinderMesh(
                    sides,
                    bottomRadius,
                    topRadius);
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        private static Mesh BuildEllipsoidMesh(int segments, int rings)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            Vector3 bottom = new Vector3(0f, -0.5f, 0f);
            Vector3 top = new Vector3(0f, 0.5f, 0f);
            Vector3 Point(int ring, int segment)
            {
                float latitude =
                    -Mathf.PI * 0.5f +
                    Mathf.PI * ring / rings;
                float angle = Mathf.PI * 2f * segment / segments;
                float radius = Mathf.Cos(latitude) * 0.5f;
                return new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(latitude) * 0.5f,
                    Mathf.Sin(angle) * radius);
            }

            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                AddFlatTriangle(
                    vertices,
                    triangles,
                    bottom,
                    Point(1, next),
                    Point(1, segment));
                for (int ring = 1; ring < rings - 1; ring++)
                {
                    Vector3 a = Point(ring, segment);
                    Vector3 b = Point(ring, next);
                    Vector3 c = Point(ring + 1, segment);
                    Vector3 d = Point(ring + 1, next);
                    AddFlatTriangle(vertices, triangles, a, b, d);
                    AddFlatTriangle(vertices, triangles, a, d, c);
                }

                AddFlatTriangle(
                    vertices,
                    triangles,
                    Point(rings - 1, segment),
                    Point(rings - 1, next),
                    top);
            }

            Mesh mesh = new Mesh { name = $"Faceted Ellipsoid {segments}x{rings}" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildTaperedCylinderMesh(
            int sides,
            float bottomRadius,
            float topRadius)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            Vector3 bottomCenter = new Vector3(0f, -0.5f, 0f);
            Vector3 topCenter = new Vector3(0f, 0.5f, 0f);
            for (int side = 0; side < sides; side++)
            {
                float angle = Mathf.PI * 2f * side / sides;
                float nextAngle = Mathf.PI * 2f * (side + 1) / sides;
                Vector3 b0 = new Vector3(
                    Mathf.Cos(angle) * bottomRadius,
                    -0.5f,
                    Mathf.Sin(angle) * bottomRadius);
                Vector3 b1 = new Vector3(
                    Mathf.Cos(nextAngle) * bottomRadius,
                    -0.5f,
                    Mathf.Sin(nextAngle) * bottomRadius);
                Vector3 t0 = new Vector3(
                    Mathf.Cos(angle) * topRadius,
                    0.5f,
                    Mathf.Sin(angle) * topRadius);
                Vector3 t1 = new Vector3(
                    Mathf.Cos(nextAngle) * topRadius,
                    0.5f,
                    Mathf.Sin(nextAngle) * topRadius);
                AddFlatTriangle(vertices, triangles, b0, b1, t1);
                AddFlatTriangle(vertices, triangles, b0, t1, t0);
                if (bottomRadius > 0f)
                {
                    AddFlatTriangle(
                        vertices,
                        triangles,
                        bottomCenter,
                        b1,
                        b0);
                }

                if (topRadius > 0f)
                {
                    AddFlatTriangle(
                        vertices,
                        triangles,
                        topCenter,
                        t0,
                        t1);
                }
            }

            Mesh mesh = new Mesh { name = $"Tapered {sides}-sided Form" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddFlatTriangle(
            ICollection<Vector3> vertices,
            ICollection<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
        }
    }
}
