
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Continuous)]
public class QuiverRoot : UdonSharpBehaviour
{
    [SerializeField] private HumanBodyBones attachBone = HumanBodyBones.Head;
    [UdonSynced] private Vector3 position;
    [UdonSynced] private Quaternion rotation;

    void Update()
    {
        if (Networking.IsOwner(gameObject))
        {
            Vector3 bonePos = Networking.LocalPlayer.GetBonePosition(attachBone);
            Quaternion boneRot = Networking.LocalPlayer.GetBoneRotation(attachBone);
            transform.SetPositionAndRotation(bonePos, boneRot);
            position = bonePos;
            rotation = boneRot;
        }
        else
        {
            transform.SetPositionAndRotation(position, rotation);
        }
    }
}
