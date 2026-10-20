using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
public class JumpPad : UdonSharpBehaviour
{
    public Transform target;
    public float flightTime = 1.2f;
    public float cooldown = 1.5f;

    private float nextLaunchTime;

    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (player == null || player != Networking.LocalPlayer) return;
        if (target == null) return;
        if (Time.time < nextLaunchTime) return;

        nextLaunchTime = Time.time + cooldown;

        Vector3 delta = target.position - player.GetPosition();
        float t = Mathf.Max(0.05f, flightTime);
        float gravity = -Physics.gravity.y;

        Vector3 horizontalVelocity = new Vector3(delta.x, 0f, delta.z) / t;
        float verticalVelocity = (delta.y + 0.5f * gravity * t * t) / t;

        player.SetVelocity(new Vector3(
            horizontalVelocity.x,
            verticalVelocity,
            horizontalVelocity.z
        ));
    }
}
