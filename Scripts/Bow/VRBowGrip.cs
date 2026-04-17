
using UdonSharp;
using UnityEngine;
using UnityEngine.Animations;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class VRBowGrip : PlatformBehaviour
{

    [SerializeField] private Bow bow;
    [SerializeField] private GameObject followTarget;
    [SerializeField] private float maxPullDistance = 1.0f;
    [SerializeField] private float handYOffset = 0.1f;
    [SerializeField] private AimConstraint aimConstraint;

    [UdonSynced] private Vector3 position;
    [UdonSynced] private bool isPulling = false;

    private HumanBodyBones trackedBone = HumanBodyBones.LeftHand;
    private Vector3 freezePosition = Vector3.zero;

    private bool EnsureOwnership()
    {
        if (Networking.LocalPlayer == null) return true;
        if (Networking.IsOwner(gameObject)) return true;
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        return Networking.IsOwner(gameObject);
    }

    public override void OnDeserialization()
    {
        aimConstraint.constraintActive = isPulling;
    }

    public void Update()
    {
        if (isPulling)
        {
            var isOwner = Networking.IsOwner(gameObject);
            if (isOwner)
            {
                if (freezePosition != Vector3.zero)
                {
                    position = freezePosition;
                }
                else
                {
                    var bonePos = Networking.LocalPlayer.GetBonePosition(trackedBone);
                    var boneRot = Networking.LocalPlayer.GetBoneRotation(trackedBone);
                    position = bonePos + boneRot * Vector3.up * handYOffset;
                }
                RequestSerialization();
            }

            transform.position = position;

            if (isOwner)
            {
                var distance = Vector3.Distance(transform.position, followTarget.transform.position);
                bow.SetPullDistance(distance / maxPullDistance);
            }
        }
        else
        {
            transform.position = followTarget.transform.position;
        }
    }

    public void Freeze()
    {
        if (!EnsureOwnership()) return;
        isPulling = true;
        aimConstraint.constraintActive = true;
        freezePosition = followTarget.transform.position;
        position = freezePosition;
        RequestSerialization();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (!EnsureOwnership()) return;
        if (!other.name.ToLower().Contains("quiverarrow")) return;
        bow.SetLoaded(true);
        other.GetComponent<Arrow>().ReturnToQuiver();
    }

    public void OnGrabLeftHand()
    {
        StartGrab(HumanBodyBones.LeftHand);
    }

    public void OnGrabRightHand()
    {
        StartGrab(HumanBodyBones.RightHand);
    }

    private void StartGrab(HumanBodyBones bone)
    {
        if (isPulling || !bow.IsHeld()) return;
        if (!EnsureOwnership()) return;
        trackedBone = bone;
        isPulling = true;
        aimConstraint.constraintActive = true;
        RequestSerialization();
    }

    public void OnReleaseLeftHand()
    {
        if (trackedBone == HumanBodyBones.LeftHand && isPulling)
        {
            ShootBow();
        }
    }

    public void OnReleaseRightHand()
    {
        if (trackedBone == HumanBodyBones.RightHand && isPulling)
        {
            ShootBow();
        }
    }

    private void ShootBow()
    {
        bow.ShootArrow();
        Release();
    }

    public void Release()
    {
        if (!EnsureOwnership()) return;
        isPulling = false;
        freezePosition = Vector3.zero;
        aimConstraint.constraintActive = false;
        position = followTarget.transform.position;
        RequestSerialization();
    }
}
