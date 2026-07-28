using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    [DisallowMultipleComponent]
    public sealed class YellowstonePollutionOverlay : MonoBehaviour
    {
        private Mesh _mesh;
        private MeshRenderer _renderer;
        private int _lastSignature = int.MinValue;

        public static YellowstonePollutionOverlay Create(
            Transform parent,
            ArtPalette palette)
        {
            GameObject root = new GameObject("Yellowstone Pollution Map");
            root.transform.SetParent(parent, false);
            MeshFilter filter = root.AddComponent<MeshFilter>();
            MeshRenderer renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[]
            {
                palette.SteamStable,
                palette.SteamWarm,
                palette.Damaged,
                palette.SteamCritical
            };
            YellowstonePollutionOverlay overlay =
                root.AddComponent<YellowstonePollutionOverlay>();
            overlay._mesh = new Mesh
            {
                name = "Yellowstone Pollution Hex Overlay"
            };
            overlay._mesh.MarkDynamic();
            filter.sharedMesh = overlay._mesh;
            overlay._renderer = renderer;
            overlay.SetVisible(false);
            return overlay;
        }

        public void SetVisible(bool visible)
        {
            if (_renderer != null)
            {
                _renderer.enabled = visible;
            }
        }

        public void Refresh(LivingYellowstoneSnapshot snapshot)
        {
            int signature = Signature(snapshot.ParkTiles);
            if (signature == _lastSignature)
            {
                return;
            }

            _lastSignature = signature;
            List<Vector3> vertices = new List<Vector3>();
            List<int>[] triangles =
            {
                new List<int>(),
                new List<int>(),
                new List<int>(),
                new List<int>()
            };
            for (int i = 0; i < snapshot.ParkTiles.Count; i++)
            {
                LivingYellowstoneTileSnapshot tile = snapshot.ParkTiles[i];
                int band = PollutionBand(tile.Pollution);
                if (band < 0)
                {
                    continue;
                }

                Vector2 center =
                    YellowstoneContinuousMap.HexToWorld(tile.Coordinate);
                int start = vertices.Count;
                vertices.Add(WorldVertex(center));
                for (int corner = 0; corner < 6; corner++)
                {
                    float angle =
                        Mathf.Deg2Rad * (60f * corner - 30f);
                    Vector2 point = center +
                        new Vector2(
                            Mathf.Cos(angle),
                            Mathf.Sin(angle)) *
                        YellowstoneContinuousMap.TileRadius * 0.88f;
                    vertices.Add(WorldVertex(point));
                }

                for (int corner = 0; corner < 6; corner++)
                {
                    triangles[band].Add(start);
                    triangles[band].Add(start + corner + 1);
                    triangles[band].Add(
                        start + (corner + 1) % 6 + 1);
                }
            }

            _mesh.Clear();
            _mesh.SetVertices(vertices);
            _mesh.subMeshCount = triangles.Length;
            for (int band = 0; band < triangles.Length; band++)
            {
                _mesh.SetTriangles(triangles[band], band);
            }

            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
        }

        private static Vector3 WorldVertex(Vector2 point)
        {
            return new Vector3(
                point.x,
                YellowstoneContinuousMap.SurfaceHeight(point) + 0.11f,
                point.y);
        }

        private static int PollutionBand(float pollution)
        {
            if (pollution < 5f)
            {
                return -1;
            }

            if (pollution < 20f)
            {
                return 0;
            }

            if (pollution < 45f)
            {
                return 1;
            }

            return pollution < 70f ? 2 : 3;
        }

        private static int Signature(
            IReadOnlyList<LivingYellowstoneTileSnapshot> tiles)
        {
            unchecked
            {
                int signature = 17;
                for (int i = 0; i < tiles.Count; i++)
                {
                    signature =
                        signature * 31 +
                        PollutionBand(tiles[i].Pollution);
                }

                return signature;
            }
        }
    }
}
