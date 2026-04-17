
using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.Animations;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

public class Bow : PlatformBehaviour
{
    [SerializeField] private VRBowGrip vrBowGrip;
    [SerializeField] private DesktopBowGrip desktopGrip;
    [SerializeField] private VRCObjectPool arrowPool;
    [SerializeField] private BowVisuals bowVisuals;
    [SerializeField] private float minForceToShoot = 0.2f;
    [SerializeField] private float arrowSpeed = 30f;

    [UdonSynced] private bool isLoaded = false;
    [UdonSynced] private float pullDistance = 0f;

    private VRCPickup pickup;

    void Start()
    {
        SetLoaded(false);
        SetPullDistance(0f);

        pickup = GetComponent<VRCPickup>();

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

    public bool IsHeld()
    {
        return pickup.IsHeld;
    }

    public void SetLoaded(bool loaded)
    {
        isLoaded = loaded;
        bowVisuals.SetArrowActive(isLoaded);
        RequestSerialization();
    }

    public void SetPullDistance(float pull)
    {
        pullDistance = Math.Max(pull, 0f);
        bowVisuals.SetPullDistance(pullDistance);
        RequestSerialization();
    }

    public override void OnDeserialization()
    {
        bowVisuals.SetArrowActive(isLoaded);
        bowVisuals.SetPullDistance(pullDistance);
    }

    void Update()
    {
        UpdatePlatforms();
    }

    protected override void UpdateEditor()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SetLoaded(true);
            pickup.orientation = VRC_Pickup.PickupOrientation.Any;
            vrBowGrip.gameObject.SetActive(true);
            vrBowGrip.Freeze();
        }
        else if (Input.GetKeyUp(KeyCode.E))
        {
            vrBowGrip.OnReleaseLeftHand();
            vrBowGrip.gameObject.SetActive(false);
            pickup.orientation = VRC_Pickup.PickupOrientation.Grip;
        }
    }

    public override void OnPickup()
    {
        pickup.pickupable = false;
    }

    public override void OnDrop()
    {
        pickup.pickupable = true;
        desktopGrip.StopCharging();
        vrBowGrip.Release();
        SetPullDistance(0f);
    }

    public override void OnPickupUseDown()
    {
        if (IsVR()) return;
        desktopGrip.StartCharging();
        SetLoaded(true);
    }

    public override void OnPickupUseUp()
    {
        if (IsVR()) return;
        desktopGrip.StopCharging();
        ShootArrow();
    }

    public void ShootArrow()
    {
        var force = pullDistance;
        bowVisuals.SetPullDistance(0f);
        if (!isLoaded) return;

        if (force < minForceToShoot) return;
        GameObject spawned = arrowPool.TryToSpawn();
        if (!Utilities.IsValid(spawned)) return;

        var appliedForce = Mathf.Lerp(0f, arrowSpeed, force);
        var shootDir = vrBowGrip.gameObject.activeSelf ? (transform.position - vrBowGrip.transform.position).normalized : transform.forward;
        spawned.GetComponent<FlyingArrow>().ApplyForce(transform.position, shootDir, appliedForce, arrowPool);
        SetLoaded(false);
    }

}
