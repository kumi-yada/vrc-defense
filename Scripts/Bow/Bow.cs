using System;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class Bow : PlatformBehaviour
{
    [SerializeField] private VRBowGrip vrBowGrip;
    [SerializeField] private DesktopBowGrip desktopGrip;
    [SerializeField] private VRCObjectPool arrowPool;
    [SerializeField] private BowVisuals bowVisuals;
    [SerializeField] private QuiverRoot quiverRoot;
    [SerializeField] private float minForceToShoot = 0.2f;
    [SerializeField] private float arrowSpeed = 30f;
    [SerializeField] private HumanBodyBones stashBone = HumanBodyBones.Chest;
    [SerializeField] private Transform stashOffset;
    [SerializeField] private HandInputHandler stashHandler;

    [UdonSynced] private bool isStashed = true;

    private VRCPickup pickup;

    void Start()
    {
        pickup = GetComponent<VRCPickup>();
        bowVisuals.SetArrowActive(false);
        bowVisuals.SetPullDistance(0.0f);
        pickup.pickupable = Networking.IsOwner(gameObject);

        if (IsVR())
        {
            pickup.AutoHold = VRC_Pickup.AutoHoldMode.No;
            pickup.orientation = VRC_Pickup.PickupOrientation.Any;
            vrBowGrip.gameObject.SetActive(true);
            desktopGrip.gameObject.SetActive(false);
        }
        else
        {
            pickup.AutoHold = VRC_Pickup.AutoHoldMode.Yes;
            pickup.orientation = VRC_Pickup.PickupOrientation.Grip;
            vrBowGrip.gameObject.SetActive(false);
            desktopGrip.gameObject.SetActive(true);
        }
    }

    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
        quiverRoot.gameObject.SetActive(active);

        var owner = Networking.GetOwner(gameObject);
        vrBowGrip.gameObject.SetActive(owner.IsUserInVR() && active);
        desktopGrip.gameObject.SetActive(!owner.IsUserInVR() && active);

        if (Networking.IsOwner(gameObject))
        {
            isStashed = true;
        }
    }

    public bool IsHeld()
    {
        return pickup.IsHeld;
    }

    public void SetLoaded(bool loaded)
    {
        if (!Networking.IsOwner(gameObject)) return;
        bowVisuals.SetArrowActive(loaded);
    }

    public void SetPullDistance(float pull)
    {
        bowVisuals.SetPullDistance(pull);
    }

    void Update()
    {
        if (isStashed)
        {
            var owner = Networking.GetOwner(gameObject);
            var bonePos = owner.GetBonePosition(stashBone);
            var boneRot = owner.GetBoneRotation(stashBone);
            transform.SetPositionAndRotation(bonePos + stashOffset.localPosition, boneRot * stashOffset.localRotation);
        }

        if (!Networking.IsOwner(gameObject)) return;

        if (!IsVR() && Input.GetKeyDown(KeyCode.T))
        {
            if (isStashed)
            {
                UnstashBow();
            }
            else
            {
                StashBow();
            }
        }
    }

    private void UnstashBow()
    {
        pickup.Drop();
        isStashed = false;
        var owner = Networking.GetOwner(gameObject);
        var rot = owner.GetBoneRotation(stashBone);
        var pos = owner.GetBonePosition(stashBone) + rot * Vector3.forward;
        transform.position = pos;
        RequestSerialization();
    }

    private void StashBow()
    {
        pickup.Drop();
        isStashed = true;
        RequestSerialization();
    }

    public override void OnPickup()
    {
        isStashed = false;
        pickup.pickupable = false;
    }

    public override void OnDrop()
    {
        pickup.pickupable = true;
        desktopGrip.StopCharging();
        vrBowGrip.Release();

        if (!isStashed && stashHandler != null && stashHandler.IsHandInside())
        {
            StashBow();
        }
    }


    public override void OnPickupUseDown()
    {
        if (!Networking.IsOwner(gameObject) || IsVR()) return;
        SetLoaded(true);
        desktopGrip.StartCharging();
    }

    public override void OnPickupUseUp()
    {
        if (!Networking.IsOwner(gameObject) || IsVR()) return;
        desktopGrip.StopCharging();
        ShootArrow();
    }

    public void ShootArrow()
    {
        if (!Networking.IsOwner(gameObject)) return;

        var force = bowVisuals.GetPullDistance();
        if (!bowVisuals.IsLoaded()) return;

        if (force < minForceToShoot) return;

        GameObject spawned = arrowPool.TryToSpawn();
        if (!Utilities.IsValid(spawned)) return;

        Networking.SetOwner(Networking.GetOwner(gameObject), spawned);

        var appliedForce = Mathf.Lerp(0f, arrowSpeed, force);
        var shootDir = vrBowGrip.gameObject.activeSelf ? (transform.position - vrBowGrip.transform.position).normalized : transform.forward;
        spawned.GetComponent<FlyingArrow>().ApplyForce(transform.position, shootDir, appliedForce, arrowPool);
        SetLoaded(false);
    }

}
