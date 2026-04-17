
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common;

public class Arrow : UdonSharpBehaviour
{
    public HumanBodyBones trackedBone = HumanBodyBones.RightHand;

    private VRCPlayerApi playerApi;
    private bool isInEditor;
    private VRCObjectPool pool;

    void Start()
    {
        playerApi = Networking.LocalPlayer;
        isInEditor = playerApi == null;
    }

    public override void InputGrab(bool value, UdonInputEventArgs args)
    {
        if (value || isInEditor || !Networking.IsOwner(gameObject)) return;
        if (args.handType == HandType.LEFT && trackedBone != HumanBodyBones.LeftHand) return;
        if (args.handType == HandType.RIGHT && trackedBone != HumanBodyBones.RightHand) return;
        ReturnToQuiver();
    }

    void Update()
    {
        if (isInEditor || !Networking.IsOwner(gameObject))
            return;

        Vector3 bonePos = playerApi.GetBonePosition(trackedBone);
        Quaternion boneRot = playerApi.GetBoneRotation(trackedBone);
        transform.SetPositionAndRotation(bonePos, boneRot);
    }

    public void Initialize(HumanBodyBones handBone, VRCObjectPool pool)
    {
        trackedBone = handBone;
        this.pool = pool;
    }

    public void ReturnToQuiver()
    {
        pool.Return(gameObject);
    }
}
