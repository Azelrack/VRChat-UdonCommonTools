
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace Azelrack.CommonTools
{
    public class SizeUdonSharpBehaviour : UdonSharpBehaviour
    {
        [Header("--- Size Udon Sharp Behavior ---")]
        [SerializeField] protected bool _debugLogs = false;

        [Tooltip("Size we will consider as the default/base for all scaling features and calculations.")]
        [SerializeField] protected float _referenceSize = 1.7f;

        /// <summary>
        /// currentSize divided by <see cref="_referenceSize"/>.
        /// </summary>
        public float GetSizeRatio(float currentSize) => currentSize / _referenceSize;

        public void TryPublishDebug(string message)
        {
            if (_debugLogs)
                Debug.Log($"Player #{Networking.LocalPlayer.playerId}: {message}");
        }
    }
}
