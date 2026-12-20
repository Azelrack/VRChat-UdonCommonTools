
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
        public float _GetSizeRatio(float currentSize) => currentSize / _referenceSize;

        public void _TryPublishDebug(string message)
        {
            if (_debugLogs)
                Debug.Log($"Player #{Networking.LocalPlayer.playerId}: {message}");
        }

        public void _PublishDebug(string message)
            => Debug.Log($"Player #{Networking.LocalPlayer.playerId}: {message}");

        public override void OnPlayerJoined(VRCPlayerApi player)
        {
            base.OnPlayerJoined(player);
            if (!Utilities.IsValid(player) || !!Networking.IsOwner(gameObject))
                return;
            OnFirstPlayerConnected(player);
        }

        protected virtual void OnFirstPlayerConnected(VRCPlayerApi player) {}
    }
}
