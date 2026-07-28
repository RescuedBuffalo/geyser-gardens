using System;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public sealed class WorldFeedback : MonoBehaviour
    {
        private ParkWorld _world;
        private ArtPalette _palette;
        private AudioSource _audioSource;
        private AudioClip _ventClip;
        private AudioClip _eruptionClip;
        private AudioClip _photoClip;
        private AudioClip _objectiveClip;

        public void Initialize(ParkWorld world, ArtPalette palette)
        {
            _world = world;
            _palette = palette;
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.spatialBlend = 0f;
            _audioSource.volume = 0.55f;
            _ventClip = CreateNoiseClip("Vent Whoosh", 0.55f, 0.22f, 31);
            _eruptionClip = CreateNoiseClip("Eruption Rumble", 1.2f, 0.36f, 77);
            _photoClip = CreateToneClip("Perfect View Chime", 880f, 0.32f, 0.28f);
            _objectiveClip = CreateToneClip("Objective Chime", 520f, 0.22f, 0.18f);
        }

        public void Handle(ParkEvent parkEvent)
        {
            switch (parkEvent.Kind)
            {
                case ParkEventKind.ManualVent:
                case ParkEventKind.RangerAutoVent:
                    _audioSource.PlayOneShot(_ventClip);
                    if (_world.TryGetStructurePosition(parkEvent.StructureId, out Vector3 ventPosition))
                    {
                        Color color = parkEvent.Kind == ParkEventKind.RangerAutoVent
                            ? new Color(0.25f, 0.72f, 1f)
                            : new Color(0.55f, 1f, 1f);
                        SpawnBurst(ventPosition + Vector3.up * 2f, color, 36, 2.5f);
                    }

                    break;
                case ParkEventKind.Eruption:
                    _audioSource.PlayOneShot(_eruptionClip);
                    SpawnBurst(Vector3.up * 0.5f, new Color(0.9f, 0.18f, 1f), 110, 6.5f);
                    break;
                case ParkEventKind.PerfectView:
                case ParkEventKind.WildlifeView:
                    _audioSource.PlayOneShot(_photoClip);
                    if (_world.TryGetPlatformPosition(out Vector3 platformPosition))
                    {
                        SpawnBurst(platformPosition + Vector3.up * 1.2f, new Color(1f, 0.85f, 0.2f), 55, 3.8f);
                    }

                    break;
                case ParkEventKind.ObjectiveAdvanced:
                case ParkEventKind.ResearchPurchased:
                case ParkEventKind.BasinCertified:
                case ParkEventKind.BloomMatured:
                case ParkEventKind.IncidentResolved:
                case ParkEventKind.ParkRatingChanged:
                case ParkEventKind.RewildingStarted:
                case ParkEventKind.RestorationProjectCompleted:
                case ParkEventKind.WildlifeMigrated:
                case ParkEventKind.Victory:
                    _audioSource.PlayOneShot(_objectiveClip);
                    break;
            }
        }

        private void SpawnBurst(
            Vector3 position,
            Color color,
            int count,
            float speed)
        {
            GameObject burstObject = new GameObject("World Feedback Burst");
            burstObject.transform.SetParent(transform, false);
            burstObject.transform.position = position;
            ParticleSystem particles = burstObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 1.25f;
            main.startSpeed = speed;
            main.startSize = 0.28f;
            main.startColor = color;
            main.gravityModifier = 0.35f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.45f;
            ParticleSystemRenderer renderer = burstObject.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _palette.Particle;
            particles.Play();
            particles.Emit(count);
        }

        private static AudioClip CreateToneClip(
            string name,
            float frequency,
            float duration,
            float volume)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)sampleRate;
                float envelope = Mathf.Sin(Mathf.PI * i / sampleCount);
                float overtone = Mathf.Sin(time * frequency * Mathf.PI * 4f) * 0.18f;
                samples[i] = (Mathf.Sin(time * frequency * Mathf.PI * 2f) + overtone) *
                             envelope *
                             volume;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateNoiseClip(
            string name,
            float duration,
            float volume,
            int seed)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];
            System.Random random = new System.Random(seed);
            float filtered = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                filtered = Mathf.Lerp(filtered, white, 0.12f);
                float envelope = Mathf.Sin(Mathf.PI * i / sampleCount);
                samples[i] = filtered * envelope * volume;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
