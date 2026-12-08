
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class SizeUdonSharpBehavior : UdonSharpBehaviour
{
    [SerializeField] protected bool _extraLogs = false;

    [Tooltip("Size we will consider as the default/base for all scaling features and calculations.")]
    [SerializeField] protected float _referenceSize = 1.7f;

    protected void TryPublishDebug(string message)
    {
        if (_extraLogs)
            Debug.Log($"Player #{Networking.LocalPlayer.playerId}: {message}");
    }
}
