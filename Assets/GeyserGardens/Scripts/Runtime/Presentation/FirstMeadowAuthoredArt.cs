using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    internal sealed class FirstMeadowAuthoredArt
    {
        private const string ResourceRoot = "FirstMeadowArt/";

        private readonly GameObject[] _springStates;
        private readonly GameObject[] _sparseForage;
        private readonly GameObject[] _recoveringForage;
        private readonly GameObject[] _healthyForage;
        private readonly GameObject[] _youngWindbreak;
        private readonly GameObject[] _restoredWindbreak;
        private readonly GameObject[] _fallenLogs;

        private FirstMeadowAuthoredArt(
            Transform root,
            IReadOnlyDictionary<string, GameObject> prefabs)
        {
            _springStates = BuildSpringStates(root, prefabs);
            _sparseForage = BuildForageLayer(
                root,
                prefabs["NativeMeadow_Sparse"],
                "Sparse Forage",
                new[]
                {
                    new Vector3(7f, 0.025f, 8.5f),
                    new Vector3(4.8f, 0.025f, 7.1f),
                    new Vector3(9.4f, 0.025f, 10.2f)
                },
                0.92f);
            _recoveringForage = BuildForageLayer(
                root,
                prefabs["NativeMeadow_Recovering"],
                "Recovering Forage",
                new[]
                {
                    new Vector3(6.2f, 0.025f, 10.7f),
                    new Vector3(9.6f, 0.025f, 7.2f),
                    new Vector3(3.8f, 0.025f, 9.4f),
                    new Vector3(7.7f, 0.025f, 5.6f)
                },
                0.96f);
            _healthyForage = BuildForageLayer(
                root,
                prefabs["NativeMeadow_Healthy"],
                "Healthy Forage",
                new[]
                {
                    new Vector3(5.1f, 0.025f, 5.3f),
                    new Vector3(10.8f, 0.025f, 9.1f),
                    new Vector3(6.9f, 0.025f, 12.1f),
                    new Vector3(2.7f, 0.025f, 7.2f),
                    new Vector3(9f, 0.025f, 4.7f)
                },
                1f);
            BuildWindbreak(
                root,
                prefabs,
                out _youngWindbreak,
                out _restoredWindbreak,
                out _fallenLogs);
            SetAllActive(_springStates, false);
            SetAllActive(_sparseForage, false);
            SetAllActive(_recoveringForage, false);
            SetAllActive(_healthyForage, false);
            SetAllActive(_youngWindbreak, false);
            SetAllActive(_restoredWindbreak, false);
            SetAllActive(_fallenLogs, true);
        }

        public static bool TryCreate(
            Transform parent,
            out FirstMeadowAuthoredArt authoredArt)
        {
            authoredArt = null;
            string[] required =
            {
                "MineralSpring_Dry",
                "MineralSpring_Recovering",
                "MineralSpring_Restored",
                "NativeMeadow_Sparse",
                "NativeMeadow_Recovering",
                "NativeMeadow_Healthy",
                "LodgepolePine_Young",
                "LodgepolePine_Mature_Optimized",
                "LodgepolePine_WindScoured",
                "LodgepolePine_Fallen"
            };
            Dictionary<string, GameObject> prefabs =
                new Dictionary<string, GameObject>();
            for (int i = 0; i < required.Length; i++)
            {
                GameObject prefab = Resources.Load<GameObject>(
                    $"{ResourceRoot}{required[i]}_Prefab");
                if (prefab == null)
                {
                    Debug.LogWarning(
                        $"First Meadow authored art is missing " +
                        $"{required[i]}_Prefab. Procedural art remains active.");
                    return false;
                }

                prefabs.Add(required[i], prefab);
            }

            GameObject root = new GameObject("Authored First Meadow Art");
            root.transform.SetParent(parent, false);
            authoredArt = new FirstMeadowAuthoredArt(root.transform, prefabs);
            return true;
        }

        public void Refresh(FirstMeadowSnapshot snapshot)
        {
            RefreshSpring(snapshot.SpringProgress);
            RefreshForage(snapshot.ForageProgress);
            RefreshWindbreak(snapshot.WindbreakProgress);
        }

        private void RefreshSpring(float progress)
        {
            int activeState = progress <= 0.001f
                ? 0
                : progress < 0.72f
                    ? 1
                    : 2;
            for (int i = 0; i < _springStates.Length; i++)
            {
                SetActive(_springStates[i], i == activeState);
            }

            float growth = activeState == 1
                ? Mathf.Lerp(0.82f, 1f, Mathf.InverseLerp(0.001f, 0.72f, progress))
                : 1f;
            _springStates[activeState].transform.localScale =
                Vector3.one * (1.42f * growth);
        }

        private void RefreshForage(float progress)
        {
            RefreshLayer(_sparseForage, progress, 0.02f, 0.34f, 0.76f);
            RefreshLayer(_recoveringForage, progress, 0.26f, 0.72f, 0.82f);
            RefreshLayer(_healthyForage, progress, 0.62f, 1f, 0.86f);
        }

        private void RefreshWindbreak(float progress)
        {
            SetAllActive(_fallenLogs, true);
            for (int i = 0; i < _youngWindbreak.Length; i++)
            {
                float threshold =
                    0.03f + i / (float)_youngWindbreak.Length * 0.53f;
                float matureThreshold =
                    0.59f + (i + 1f) / _youngWindbreak.Length * 0.37f;
                bool mature = progress >= matureThreshold;
                bool young = progress >= threshold && !mature;
                SetActive(_youngWindbreak[i], young);
                SetActive(_restoredWindbreak[i], mature);

                if (young)
                {
                    float growth = Mathf.InverseLerp(
                        threshold,
                        matureThreshold,
                        progress);
                    _youngWindbreak[i].transform.localScale =
                        Vector3.one * Mathf.Lerp(0.42f, 0.92f, growth);
                }

                if (mature)
                {
                    float growth = Mathf.InverseLerp(
                        matureThreshold,
                        1f,
                        progress);
                    float targetScale =
                        i % 3 == 1 ? 0.82f : 0.68f;
                    _restoredWindbreak[i].transform.localScale =
                        Vector3.one * Mathf.Lerp(
                            targetScale * 0.72f,
                            targetScale,
                            growth);
                }
            }
        }

        private static GameObject[] BuildSpringStates(
            Transform root,
            IReadOnlyDictionary<string, GameObject> prefabs)
        {
            string[] names =
            {
                "MineralSpring_Dry",
                "MineralSpring_Recovering",
                "MineralSpring_Restored"
            };
            GameObject[] states = new GameObject[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                states[i] = CreateInstance(
                    prefabs[names[i]],
                    root,
                    $"Authored Spring - {StateName(i)}",
                    new Vector3(-10f, 0.025f, 7f),
                    14f,
                    1.42f);
            }

            return states;
        }

        private static GameObject[] BuildForageLayer(
            Transform root,
            GameObject prefab,
            string name,
            Vector3[] positions,
            float scale)
        {
            GameObject[] layer = new GameObject[positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                layer[i] = CreateInstance(
                    prefab,
                    root,
                    $"{name} {i + 1}",
                    positions[i],
                    29f + i * 73f,
                    scale * (0.92f + (i % 3) * 0.06f));
            }

            return layer;
        }

        private static void BuildWindbreak(
            Transform root,
            IReadOnlyDictionary<string, GameObject> prefabs,
            out GameObject[] young,
            out GameObject[] restored,
            out GameObject[] fallen)
        {
            young = new GameObject[7];
            restored = new GameObject[7];
            for (int i = 0; i < young.Length; i++)
            {
                Vector3 position =
                    new Vector3(
                        13f + (i % 2) * 1.4f,
                        0.025f,
                        -12f + i * 2.4f);
                float rotation = -22f + i * 41f;
                young[i] = CreateInstance(
                    prefabs["LodgepolePine_Young"],
                    root,
                    $"Authored Young Windbreak Pine {i + 1}",
                    position,
                    rotation,
                    0.9f);
                string restoredKey =
                    i % 3 == 1
                        ? "LodgepolePine_WindScoured"
                        : "LodgepolePine_Mature_Optimized";
                restored[i] = CreateInstance(
                    prefabs[restoredKey],
                    root,
                    $"Authored Restored Windbreak Pine {i + 1}",
                    position,
                    rotation + (i % 2 == 0 ? 7f : -9f),
                    i % 3 == 1 ? 0.82f : 0.68f);
            }

            Vector3[] fallenPositions =
            {
                new Vector3(10.8f, 0.025f, -10.8f),
                new Vector3(15.4f, 0.025f, -4.9f),
                new Vector3(11.8f, 0.025f, 0.6f)
            };
            fallen = new GameObject[fallenPositions.Length];
            for (int i = 0; i < fallen.Length; i++)
            {
                fallen[i] = CreateInstance(
                    prefabs["LodgepolePine_Fallen"],
                    root,
                    $"Authored Shelter Log {i + 1}",
                    fallenPositions[i],
                    24f + i * 63f,
                    0.76f + i * 0.04f);
            }
        }

        private static GameObject CreateInstance(
            GameObject prefab,
            Transform parent,
            string name,
            Vector3 position,
            float yRotation,
            float scale)
        {
            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = name;
            instance.transform.localPosition = position;
            instance.transform.localRotation =
                Quaternion.Euler(0f, yRotation, 0f);
            instance.transform.localScale = Vector3.one * scale;
            return instance;
        }

        private static void RefreshLayer(
            GameObject[] layer,
            float progress,
            float start,
            float end,
            float minimumScale)
        {
            for (int i = 0; i < layer.Length; i++)
            {
                float threshold = Mathf.Lerp(
                    start,
                    end,
                    (i + 1f) / layer.Length);
                bool visible = progress >= threshold;
                SetActive(layer[i], visible);
                if (!visible)
                {
                    continue;
                }

                float growth = Mathf.InverseLerp(
                    threshold,
                    Mathf.Min(1f, threshold + 0.18f),
                    progress);
                layer[i].transform.localScale =
                    Vector3.one * Mathf.Lerp(minimumScale, 1f, growth);
            }
        }

        private static void SetAllActive(GameObject[] objects, bool active)
        {
            for (int i = 0; i < objects.Length; i++)
            {
                SetActive(objects[i], active);
            }
        }

        private static void SetActive(GameObject gameObject, bool active)
        {
            if (gameObject.activeSelf != active)
            {
                gameObject.SetActive(active);
            }
        }

        private static string StateName(int index)
        {
            switch (index)
            {
                case 0:
                    return "Dry";
                case 1:
                    return "Recovering";
                default:
                    return "Restored";
            }
        }
    }
}
