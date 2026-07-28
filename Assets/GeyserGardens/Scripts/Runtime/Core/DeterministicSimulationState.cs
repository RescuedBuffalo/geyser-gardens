using System;
using UnityEngine;

namespace GeyserGardens.Core
{
    public sealed class DeterministicSimulationState
    {
        private uint _randomState;

        public DeterministicSimulationState(int seed)
        {
            Restore(0, seed);
        }

        public long Tick { get; private set; }
        public long SerializedRandomState => _randomState;

        public void Advance(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            long steps = Math.Max(
                1,
                Mathf.RoundToInt(deltaTime / ParkTuning.SimulationStep));
            Tick += steps;
        }

        public uint NextUInt()
        {
            uint value = _randomState;
            value ^= value << 13;
            value ^= value >> 17;
            value ^= value << 5;
            _randomState = value == 0 ? 1u : value;
            return _randomState;
        }

        public int NextInt(int exclusiveMaximum)
        {
            if (exclusiveMaximum <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveMaximum));
            }

            return (int)(NextUInt() % (uint)exclusiveMaximum);
        }

        public void Restore(long tick, long serializedRandomState)
        {
            Tick = Math.Max(0, tick);
            uint restored = unchecked((uint)serializedRandomState);
            _randomState = restored == 0 ? 1u : restored;
        }
    }
}
