
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class DesktopBowGrip : UdonSharpBehaviour
{
    [SerializeField] private Bow bow;
    [SerializeField] private float minForce = 0f;
    [SerializeField] private float maxForce = 1f;
    [SerializeField] private float chargeRate = 1.0f;

    private float fireForce;
    private bool charging;

    void Start()
    {
        fireForce = minForce;
        charging = false;
    }

    public void StartCharging()
    {
        charging = true;
    }

    public void StopCharging()
    {
        charging = false;
        fireForce = 0.0f;
    }

    void Update()
    {
        if (charging)
        {
            fireForce += chargeRate * Time.deltaTime;
            if (fireForce > maxForce) fireForce = maxForce;
            bow.SetPullDistance(fireForce);
        }
    }

}
