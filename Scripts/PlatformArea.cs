
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
public class PlatformArea : UdonSharpBehaviour
{
    public PlayerRespawn respawnManager;
    public Transform respawnPoint;

    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (player == null || player != Networking.LocalPlayer) return;
        if (respawnManager == null) return;

        Transform point = respawnPoint;
        if (point == null) point = transform;

        respawnManager.SetLastRespawnPoint(point);
    }
}
