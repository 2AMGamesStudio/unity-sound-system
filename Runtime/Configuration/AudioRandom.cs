using System;

namespace TwoAMGames.SoundSystem.Configuration
{
    /// <summary>Package-owned random state that does not consume Unity's gameplay random stream.</summary>
    internal static class AudioRandom
    {
        private static uint _state = CreateSeed();

        private static uint CreateSeed()
        {
            uint seed = unchecked((uint)Environment.TickCount);
            return seed == 0u ? 0xA341316Cu : seed;
        }

        /// <summary>Returns a uniformly distributed integer in [0, exclusiveMaximum).</summary>
        public static int Next(int exclusiveMaximum)
        {
            if (exclusiveMaximum <= 1)
            {
                return 0;
            }

            uint bound = (uint)exclusiveMaximum;
            uint threshold = unchecked(0u - bound) % bound;
            uint value;
            do { value = NextUInt(); } while (value < threshold);
            return (int)(value % bound);
        }

        /// <summary>Samples one inclusive float value from a validated range.</summary>
        public static float Sample(AudioValueRange range)
        {
            if (range.IsFixed)
            {
                return range.Minimum;
            }

            return range.Minimum + (range.Maximum - range.Minimum) * NextUnitFloat();
        }

        private static float NextUnitFloat()
        {
            uint value = NextUInt();
            return (value & 0x00FFFFFFu) / 16777215f;
        }

        private static uint NextUInt()
        {
            // xorshift32; Unity audio entry points are main-thread-only.
            uint value = _state;
            value ^= value << 13;
            value ^= value >> 17;
            value ^= value << 5;
            _state = value == 0u ? 0xA341316Cu : value;
            return _state;
        }
    }
}
