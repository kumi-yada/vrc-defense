
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class Billboard : UdonSharpBehaviour
{
    public void Update()
    {
        if (!Utilities.IsValid(Networking.LocalPlayer)) return;
        // Make this object face the local player like a billboard.
        // Vector3 playerPos = Networking.LocalPlayer.GetPosition();
        // Vector3 toPlayer = playerPos - transform.position;
        // // Keep the bar upright: only rotate around the Y axis.
        // toPlayer.y = 0f;
        // if (toPlayer.sqrMagnitude > 0.0001f)
        // {
        //     transform.rotation = Quaternion.LookRotation(toPlayer, Vector3.up);
        // }

        VRCPlayerApi.TrackingData localHeadReference = Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
        transform.rotation = Quaternion.LookRotation(localHeadReference.position - transform.position, Vector3.up);
    }

}
