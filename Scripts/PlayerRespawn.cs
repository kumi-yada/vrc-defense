
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
public class PlayerRespawn : UdonSharpBehaviour
{
    public Transform defaultRespawnPoint;

    private Transform lastRespawnPoint;

    public void SetLastRespawnPoint(Transform point)
    {
        if (point == null) return;
        lastRespawnPoint = point;
    }

    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (player == null || player != Networking.LocalPlayer) return;

        Transform target = lastRespawnPoint;
        if (target == null) target = defaultRespawnPoint;
        if (target == null) return;

        player.TeleportTo(target.position, player.GetRotation());
        player.SetVelocity(Vector3.zero);
    }
}
