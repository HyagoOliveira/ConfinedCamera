using System;
using UnityEngine;

namespace ActionCode.ConfinedCamera
{
    /// <summary>
    /// Generates shake notifications with configurable strength and duration.
    /// </summary>
    /// <remarks>Automatically generates a shake when the component is enabled.</remarks>
    [DisallowMultipleComponent]
    public sealed class ShakeGenerator : MonoBehaviour
    {
        [Tooltip("The strength of the shake effect in world units.")]
        public Vector2 Strength = Vector2.one * 0.1f;
        [Min(0f), Tooltip("The duration of the shake effect in seconds.")]
        public float Time = 0.5f;

        /// <summary>
        /// Event fired when a shake is generated, providing its strength and duration.
        /// </summary>
        public static event Action<Vector2, float> OnShaked;

        private void OnEnable() => Shake();

        public void Shake() => OnShaked?.Invoke(Strength, Time);
    }
}