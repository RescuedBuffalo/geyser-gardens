using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    internal static class YellowstoneContinuousWorldRenderer
    {
        private static readonly YellowstoneHexCoordinate[] EdgeNeighbors =
        {
            new YellowstoneHexCoordinate(0, 1),
            new YellowstoneHexCoordinate(-1, 1),
            new YellowstoneHexCoordinate(-1, 0),
            new YellowstoneHexCoordinate(0, -1),
            new YellowstoneHexCoordinate(1, -1),
            new YellowstoneHexCoordinate(1, 0)
        };

        public static void Build(Transform parent, ArtPalette palette)
        {
            BuildTileField(parent, palette);

            IReadOnlyList<YellowstoneRegionDefinition> definitions =
                YellowstoneWorldLayout.Regions;
            for (int i = 0; i < definitions.Count; i++)
            {
                YellowstoneRegionDefinition region = definitions[i];
                BuildRegionDetails(parent, region, palette, i);
            }

            BuildRiver(parent, palette);
            BuildLakeIslands(parent, palette);
            BuildSouthGate(parent, palette);
        }

        private static void BuildTileField(
            Transform parent,
            ArtPalette palette)
        {
            IReadOnlyList<YellowstoneWorldTile> tiles =
                YellowstoneContinuousMap.Tiles;
            List<Vector3> vertices = new List<Vector3>(tiles.Count * 7);
            List<int>[] triangles = new List<int>[6];
            for (int i = 0; i < triangles.Length; i++)
            {
                triangles[i] = new List<int>(tiles.Count * 6);
            }

            for (int tileIndex = 0; tileIndex < tiles.Count; tileIndex++)
            {
                YellowstoneWorldTile tile = tiles[tileIndex];
                int start = vertices.Count;
                vertices.Add(WorldVertex(tile.WorldCenter, 0f));
                for (int corner = 0; corner < 6; corner++)
                {
                    vertices.Add(
                        WorldVertex(
                            HexCorner(tile.WorldCenter, corner),
                            0f));
                }

                List<int> biomeTriangles = triangles[(int)tile.Biome];
                for (int corner = 0; corner < 6; corner++)
                {
                    biomeTriangles.Add(start);
                    biomeTriangles.Add(start + (corner + 1) % 6 + 1);
                    biomeTriangles.Add(start + corner + 1);
                }
            }

            GameObject field = new GameObject(
                "Yellowstone Continuous Tile Field");
            field.transform.SetParent(parent, false);
            MeshFilter filter = field.AddComponent<MeshFilter>();
            MeshRenderer renderer = field.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[]
            {
                palette.RegionalMeadow,
                palette.RegionalForest,
                palette.RegionalHighlands,
                palette.RegionalThermal,
                palette.RegionalCanyon,
                palette.RegionalWater
            };
            Mesh mesh = new Mesh { name = "Yellowstone Continuous Hex Terrain" };
            mesh.SetVertices(vertices);
            mesh.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++)
            {
                mesh.SetTriangles(triangles[i], i);
            }

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            field.isStatic = true;

            BuildTileBorders(parent, palette, tiles);
        }

        private static void BuildTileBorders(
            Transform parent,
            ArtPalette palette,
            IReadOnlyList<YellowstoneWorldTile> tiles)
        {
            Dictionary<YellowstoneHexCoordinate, YellowstoneWorldTile> lookup =
                new Dictionary<YellowstoneHexCoordinate, YellowstoneWorldTile>(
                    tiles.Count);
            for (int i = 0; i < tiles.Count; i++)
            {
                lookup.Add(tiles[i].Coordinate, tiles[i]);
            }

            List<Vector3> vertices = new List<Vector3>(tiles.Count * 12);
            List<int> gridTriangles = new List<int>(tiles.Count * 6);
            List<int> borderTriangles = new List<int>(tiles.Count * 3);
            List<int> shorelineTriangles = new List<int>(tiles.Count * 3);
            for (int tileIndex = 0; tileIndex < tiles.Count; tileIndex++)
            {
                YellowstoneWorldTile tile = tiles[tileIndex];
                for (int edge = 0; edge < 6; edge++)
                {
                    YellowstoneHexCoordinate direction = EdgeNeighbors[edge];
                    YellowstoneHexCoordinate neighborCoordinate =
                        new YellowstoneHexCoordinate(
                            tile.Coordinate.Q + direction.Q,
                            tile.Coordinate.R + direction.R);
                    bool hasNeighbor = lookup.TryGetValue(
                        neighborCoordinate,
                        out YellowstoneWorldTile neighbor);
                    if (hasNeighbor &&
                        CompareCoordinates(
                            tile.Coordinate,
                            neighborCoordinate) > 0)
                    {
                        continue;
                    }

                    if (hasNeighbor &&
                        YellowstoneContinuousMap.ShareLandscapeFeature(
                            tile,
                            neighbor))
                    {
                        continue;
                    }

                    bool major =
                        !hasNeighbor ||
                        !string.Equals(
                            tile.RegionId,
                            neighbor.RegionId,
                            StringComparison.Ordinal);
                    bool shoreline =
                        hasNeighbor &&
                        (YellowstoneContinuousMap.LandscapeFeatureFor(
                             tile.Biome) ==
                         YellowstoneLandscapeFeature.Water) !=
                        (YellowstoneContinuousMap.LandscapeFeatureFor(
                             neighbor.Biome) ==
                         YellowstoneLandscapeFeature.Water);
                    List<int> edgeTriangles = shoreline
                        ? shorelineTriangles
                        : major
                            ? borderTriangles
                            : gridTriangles;
                    AddBorderQuad(
                        vertices,
                        edgeTriangles,
                        HexCorner(tile.WorldCenter, edge),
                        HexCorner(tile.WorldCenter, (edge + 1) % 6),
                        shoreline ? 0.28f : major ? 0.34f : 0.14f);
                }
            }

            GameObject borders = new GameObject(
                "Yellowstone Light Tile Borders");
            borders.transform.SetParent(parent, false);
            MeshFilter filter = borders.AddComponent<MeshFilter>();
            MeshRenderer renderer = borders.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[]
            {
                palette.RegionalGrid,
                palette.RegionalBorder,
                palette.Path
            };
            Mesh mesh = new Mesh
            {
                name = "Yellowstone Feature Boundaries"
            };
            mesh.SetVertices(vertices);
            mesh.subMeshCount = 3;
            mesh.SetTriangles(gridTriangles, 0);
            mesh.SetTriangles(borderTriangles, 1);
            mesh.SetTriangles(shorelineTriangles, 2);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            borders.isStatic = true;
        }

        private static void BuildRegionDetails(
            Transform parent,
            YellowstoneRegionDefinition region,
            ArtPalette palette,
            int index)
        {
            if (region.Kind == YellowstoneRegionKind.Highlands)
            {
                BuildMountainCluster(
                    parent,
                    region.WorldPosition,
                    palette,
                    index);
            }
            else if (region.Kind == YellowstoneRegionKind.GeyserBasin)
            {
                Vector3 position = region.WorldPosition;
                position.y = YellowstoneContinuousMap.SurfaceHeight(
                                 new Vector2(position.x, position.z)) +
                             0.16f;
                CreatePrimitive(
                    $"{region.DisplayName} Thermal Marker",
                    PrimitiveType.Cylinder,
                    parent,
                    position,
                    new Vector3(5.5f, 0.18f, 5.5f),
                    palette.SteamWarm);
            }

            BuildRegionLabel(parent, region);
        }

        private static void BuildMountainCluster(
            Transform parent,
            Vector3 center,
            ArtPalette palette,
            int seed)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = (seed * 43f + i * 88f) * Mathf.Deg2Rad;
                float radius = 8f + i * 3f;
                Vector3 position = center +
                                   new Vector3(
                                       Mathf.Cos(angle) * radius,
                                       0f,
                                       Mathf.Sin(angle) * radius);
                position.y =
                    YellowstoneContinuousMap.SurfaceHeight(
                        new Vector2(position.x, position.z)) +
                    1.5f +
                    i * 0.4f;
                CreatePrimitive(
                    $"Mountain {seed + 1}-{i + 1}",
                    PrimitiveType.Cylinder,
                    parent,
                    position,
                    new Vector3(
                        7f + (i % 2) * 3f,
                        3f + i * 1.2f,
                        7f + ((i + 1) % 2) * 3f),
                    i % 2 == 0 ? palette.Basalt : palette.Pine);
            }
        }

        private static void BuildRegionLabel(
            Transform parent,
            YellowstoneRegionDefinition region)
        {
            GameObject labelObject =
                new GameObject($"Map Label - {region.DisplayName}");
            labelObject.transform.SetParent(parent, false);
            Vector3 position =
                region.WorldPosition + new Vector3(0f, 0f, -13f);
            position.y =
                YellowstoneContinuousMap.SurfaceHeight(
                    new Vector2(position.x, position.z)) +
                0.18f;
            labelObject.transform.localPosition = position;
            labelObject.transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            labelObject.AddComponent<AtlasScaleVisibility>();
            label.text = region.DisplayName.ToUpperInvariant();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 64;
            label.characterSize =
                region.Id == "hayden-valley" ? 0.58f : 0.44f;
            label.color = region.Id == "hayden-valley"
                ? new Color(0.9f, 1f, 0.74f)
                : new Color(0.76f, 0.78f, 0.62f);
            Renderer renderer = labelObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 2;
            }
        }

        private static void BuildRiver(
            Transform parent,
            ArtPalette palette)
        {
            Vector3[] points =
            {
                new Vector3(-72f, 0f, -118f),
                new Vector3(-46f, 0f, -86f),
                new Vector3(-26f, 0f, -44f),
                new Vector3(-8f, 0f, -10f),
                new Vector3(3f, 0f, 20f),
                new Vector3(24f, 0f, 55f)
            };
            for (int i = 0; i < points.Length - 1; i++)
            {
                BuildRibbon(
                    parent,
                    $"Yellowstone River {i + 1}",
                    points[i],
                    points[i + 1],
                    2.2f,
                    0.045f,
                    palette.RegionalWater);
            }
        }

        private static void BuildLakeIslands(
            Transform parent,
            ArtPalette palette)
        {
            Vector3 center = YellowstoneWorldLayout.MapToWorld(
                new Vector2(23f, -70f));
            CreatePrimitive(
                "Stevenson Island",
                PrimitiveType.Cylinder,
                parent,
                center + new Vector3(-5f, -0.32f, 2f),
                new Vector3(3.6f, 0.12f, 2.4f),
                palette.RegionalForest,
                new Vector3(0f, 22f, 0f));
            CreatePrimitive(
                "Frank Island",
                PrimitiveType.Cylinder,
                parent,
                center + new Vector3(15f, -0.31f, -9f),
                new Vector3(2.8f, 0.11f, 4.6f),
                palette.RegionalForest,
                new Vector3(0f, -34f, 0f));
        }

        private static void BuildSouthGate(
            Transform parent,
            ArtPalette palette)
        {
            Vector2 center = YellowstoneContinuousMap.HexToWorld(
                LivingYellowstoneSystem.VisitorEntrance);
            GameObject gate = new GameObject("South Gate Visitor Entrance");
            gate.transform.SetParent(parent, false);
            gate.transform.localPosition = WorldVertex(center, 0.06f);

            CreatePrimitive(
                "South Gate Arrival Court",
                PrimitiveType.Cylinder,
                gate.transform,
                new Vector3(0f, 0.04f, 0f),
                new Vector3(5.6f, 0.08f, 4.1f),
                palette.Path);
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePrimitive(
                    $"South Gate Post {side}",
                    PrimitiveType.Cube,
                    gate.transform,
                    new Vector3(side * 2.55f, 1.55f, 0f),
                    new Vector3(0.68f, 3.1f, 0.68f),
                    palette.Wood);
            }

            CreatePrimitive(
                "South Gate Beam",
                PrimitiveType.Cube,
                gate.transform,
                new Vector3(0f, 3.05f, 0f),
                new Vector3(5.8f, 0.62f, 0.72f),
                palette.Wood);
            CreatePrimitive(
                "South Gate Ranger Light",
                PrimitiveType.Sphere,
                gate.transform,
                new Vector3(0f, 3.58f, 0f),
                Vector3.one * 0.62f,
                palette.SteamStable);
            CreatePrimitive(
                "South Gate Booth",
                PrimitiveType.Cube,
                gate.transform,
                new Vector3(-3.8f, 0.72f, 1.8f),
                new Vector3(1.45f, 1.44f, 1.25f),
                palette.RegionalThermal);

            GameObject labelObject = new GameObject("Map Label - South Gate");
            labelObject.transform.SetParent(gate.transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 0.16f, -5.2f);
            labelObject.transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            labelObject.AddComponent<AtlasScaleVisibility>();
            label.text = "SOUTH GATE";
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 64;
            label.characterSize = 0.42f;
            label.color = new Color(0.96f, 0.87f, 0.58f);
            Renderer renderer = labelObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 3;
            }
        }

        private static void BuildRibbon(
            Transform parent,
            string name,
            Vector3 from,
            Vector3 to,
            float width,
            float yOffset,
            Material material)
        {
            Vector2 start = new Vector2(from.x, from.z);
            Vector2 end = new Vector2(to.x, to.z);
            Vector2 direction = (end - start).normalized;
            Vector2 side =
                new Vector2(-direction.y, direction.x) * width * 0.5f;
            int segments = Mathf.Max(
                1,
                Mathf.CeilToInt(Vector2.Distance(start, end) / 9f));
            Vector3[] vertices = new Vector3[(segments + 1) * 2];
            for (int i = 0; i <= segments; i++)
            {
                Vector2 center = Vector2.Lerp(
                    start,
                    end,
                    i / (float)segments);
                vertices[i * 2] = WorldVertex(center - side, yOffset);
                vertices[i * 2 + 1] = WorldVertex(center + side, yOffset);
            }

            int[] triangles = new int[segments * 6];
            for (int i = 0; i < segments; i++)
            {
                int startIndex = i * 2;
                int triangle = i * 6;
                triangles[triangle] = startIndex;
                triangles[triangle + 1] = startIndex + 1;
                triangles[triangle + 2] = startIndex + 2;
                triangles[triangle + 3] = startIndex + 1;
                triangles[triangle + 4] = startIndex + 3;
                triangles[triangle + 5] = startIndex + 2;
            }

            GameObject ribbon = new GameObject(name);
            ribbon.transform.SetParent(parent, false);
            MeshFilter filter = ribbon.AddComponent<MeshFilter>();
            MeshRenderer renderer = ribbon.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            Mesh mesh = new Mesh { name = $"{name} Ribbon" };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            ribbon.isStatic = true;
        }

        private static Vector2 HexCorner(Vector2 center, int corner)
        {
            float angle = (30f + corner * 60f) * Mathf.Deg2Rad;
            return center +
                   new Vector2(
                       Mathf.Cos(angle),
                       Mathf.Sin(angle)) *
                   YellowstoneContinuousMap.TileRadius;
        }

        private static Vector3 WorldVertex(Vector2 point, float yOffset)
        {
            return new Vector3(
                point.x,
                YellowstoneContinuousMap.SurfaceHeight(point) + yOffset,
                point.y);
        }

        private static int CompareCoordinates(
            YellowstoneHexCoordinate left,
            YellowstoneHexCoordinate right)
        {
            int qComparison = left.Q.CompareTo(right.Q);
            return qComparison != 0
                ? qComparison
                : left.R.CompareTo(right.R);
        }

        private static void AddBorderQuad(
            List<Vector3> vertices,
            List<int> triangles,
            Vector2 from,
            Vector2 to,
            float width)
        {
            Vector2 direction = (to - from).normalized;
            Vector2 side =
                new Vector2(-direction.y, direction.x) * width * 0.5f;
            int start = vertices.Count;
            vertices.Add(WorldVertex(from - side, 0.035f));
            vertices.Add(WorldVertex(from + side, 0.035f));
            vertices.Add(WorldVertex(to - side, 0.035f));
            vertices.Add(WorldVertex(to + side, 0.035f));
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start + 1);
            triangles.Add(start + 3);
            triangles.Add(start + 2);
        }

        private static GameObject CreatePrimitive(
            string name,
            PrimitiveType primitive,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3? euler = null)
        {
            GameObject gameObject = GameObject.CreatePrimitive(primitive);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            gameObject.transform.localScale = scale;
            gameObject.transform.localRotation =
                Quaternion.Euler(euler ?? Vector3.zero);
            gameObject.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = gameObject.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.Destroy(collider);
            }

            gameObject.isStatic = true;
            return gameObject;
        }
    }

    [DisallowMultipleComponent]
    internal sealed class AtlasScaleVisibility : MonoBehaviour
    {
        private const float AtlasOrthographicThreshold = 75f;

        private Renderer _renderer;
        private Camera _camera;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            RefreshVisibility();
        }

        private void LateUpdate()
        {
            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            if (_renderer == null)
            {
                return;
            }

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            bool visible =
                _camera != null &&
                _camera.orthographic &&
                _camera.orthographicSize >= AtlasOrthographicThreshold;
            if (_renderer.enabled != visible)
            {
                _renderer.enabled = visible;
            }
        }
    }
}
