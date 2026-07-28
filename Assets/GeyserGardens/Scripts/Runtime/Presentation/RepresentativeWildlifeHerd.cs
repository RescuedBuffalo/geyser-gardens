using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    [DisallowMultipleComponent]
    public sealed class RepresentativeWildlifeHerd : MonoBehaviour
    {
        private sealed class Member
        {
            public Transform Transform;
            public Vector3 BasePosition;
            public Vector3 BaseScale;
            public Quaternion BaseRotation;
            public float Phase;
        }

        private readonly List<Member> _followers = new List<Member>();
        private WildlifeSpecies _species;

        public int VisibleMemberCount { get; private set; } = 1;
        public int MaximumMemberCount => _followers.Count + 1;

        public static int CountForPopulation(
            WildlifeSpecies species,
            float population,
            bool available)
        {
            if (!available || population < 0.15f)
            {
                return 0;
            }

            switch (species)
            {
                case WildlifeSpecies.Bison:
                    return Mathf.Clamp(
                        5 + Mathf.FloorToInt(
                            Mathf.Max(0f, population - 1f) / 4f),
                        5,
                        10);
                case WildlifeSpecies.Elk:
                    return Mathf.Clamp(
                        7 + Mathf.FloorToInt(
                            Mathf.Max(0f, population - 1f) / 3f),
                        7,
                        14);
                default:
                    return Mathf.Clamp(
                        2 + Mathf.FloorToInt(
                            Mathf.Max(0f, population - 1f) / 5f),
                        2,
                        4);
            }
        }

        public void Initialize(
            WildlifeSpecies species,
            IReadOnlyList<Transform> followers)
        {
            _species = species;
            _followers.Clear();
            for (int i = 0; i < followers.Count; i++)
            {
                Transform follower = followers[i];
                _followers.Add(
                    new Member
                    {
                        Transform = follower,
                        BasePosition = follower.localPosition,
                        BaseScale = follower.localScale,
                        BaseRotation = follower.localRotation,
                        Phase = i * 1.73f + (int)species * 0.91f
                    });
            }

            SetVisibleCount(1);
        }

        public void SetPopulation(float population, bool available)
        {
            SetVisibleCount(
                CountForPopulation(_species, population, available));
        }

        public void SetVisibleCount(int count)
        {
            VisibleMemberCount = Mathf.Clamp(
                count,
                0,
                MaximumMemberCount);
            int visibleFollowers = Mathf.Max(0, VisibleMemberCount - 1);
            for (int i = 0; i < _followers.Count; i++)
            {
                GameObject follower = _followers[i].Transform.gameObject;
                bool visible = i < visibleFollowers;
                if (follower.activeSelf != visible)
                {
                    follower.SetActive(visible);
                }
            }
        }

        private void LateUpdate()
        {
            int visibleFollowers = Mathf.Max(0, VisibleMemberCount - 1);
            float time = Time.unscaledTime;
            for (int i = 0; i < visibleFollowers; i++)
            {
                Member member = _followers[i];
                float gait =
                    Mathf.Sin(time * (1.35f + i % 3 * 0.11f) + member.Phase);
                member.Transform.localPosition =
                    member.BasePosition +
                    new Vector3(
                        Mathf.Sin(time * 0.31f + member.Phase) * 0.08f,
                        gait * 0.035f,
                        Mathf.Cos(time * 0.27f + member.Phase) * 0.06f);
                member.Transform.localRotation =
                    member.BaseRotation *
                    Quaternion.Euler(0f, gait * 4.5f, 0f);
                float breathe =
                    1f + Mathf.Sin(time * 1.9f + member.Phase) * 0.018f;
                member.Transform.localScale =
                    new Vector3(
                        member.BaseScale.x,
                        member.BaseScale.y * breathe,
                        member.BaseScale.z);
            }
        }
    }
}
