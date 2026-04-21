
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
public class OwnerFollower : UdonSharpBehaviour
{
    public HumanBodyBones trackedBone;

    void Update()
    {
        var owner = Networking.GetOwner(gameObject);
        if (Utilities.IsValid(owner))
        {
            transform.SetPositionAndRotation(owner.GetBonePosition(trackedBone), owner.GetBoneRotation(trackedBone));
        }
    }
}
