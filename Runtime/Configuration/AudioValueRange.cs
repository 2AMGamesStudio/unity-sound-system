using System;

namespace TwoAMGames.SoundSystem.Configuration
{
    /// <summary>Reusable minimum and maximum values used to vary one playback setting.</summary>
    [Serializable]
    public readonly struct AudioValueRange : IEquatable<AudioValueRange>
    {
        /// <summary>Minimum: Finite and within the supported range for the value kind.</summary>
        public float Minimum { get; }

        /// <summary>Maximum: Finite, within the supported range, and greater than or equal to Minimum.</summary>
        public float Maximum { get; }

        /// <summary>Creates a range. Supported-value bounds are validated when a request is made.</summary>
        public AudioValueRange(float minimum, float maximum)
        {
            Minimum = minimum;
            Maximum = maximum;
        }

        internal bool IsValid(float supportedMinimum, float supportedMaximum)
        {
            return AudioNumericUtility.IsFinite(Minimum) &&
                   AudioNumericUtility.IsFinite(Maximum) &&
                   Minimum >= supportedMinimum &&
                   Maximum <= supportedMaximum &&
                   Maximum >= Minimum;
        }

        /// <summary>Sample: One value sampled per accepted playback request. Equal endpoints resolve to that fixed value.</summary>
        public bool IsFixed => Minimum.Equals(Maximum);

        /// <inheritdoc />
        public bool Equals(AudioValueRange other) => Minimum.Equals(other.Minimum) && Maximum.Equals(other.Maximum);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is AudioValueRange other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => unchecked((Minimum.GetHashCode() * 397) ^ Maximum.GetHashCode());
    }
}
