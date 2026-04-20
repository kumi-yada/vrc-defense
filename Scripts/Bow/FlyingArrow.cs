
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class FlyingArrow : UdonSharpBehaviour
{
    [SerializeField] private float returnDelay = 5f;

    private Rigidbody rb;

    // [UdonSynced] private Vector3 spawnPosition;
    // [UdonSynced] private Vector3 direction;
    // [UdonSynced] private float startSpeed;
    private bool hasHit = false;

    private VRCObjectPool pool;
    // private bool isInitialized = false;
    // private GameObject hitObject;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // public override void OnDeserialization()
    // {
    //     Initialize();
    //     if (hasHit)
    //     {
    //         rb.isKinematic = true;
    //         // if (hitObject != null)
    //         // {
    //         //     transform.SetParent(hitObject.transform);
    //         // }
    //     }
    // }

    // private void Initialize()
    // {
    //     if (isInitialized) return;
    //     if (rb == null) rb = GetComponent<Rigidbody>();

    //     isInitialized = true;
    //     transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(direction));
    //     rb.velocity = direction * startSpeed;
    // }

    private void Update()
    {
        if (!hasHit)
        {
            if (rb != null && rb.velocity != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(rb.velocity);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        OnHit(collision.collider);
        // hitObject = collision.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        OnHit(other);
        // hitObject = other.gameObject;
    }

    private void OnHit(Collider other)
    {
        if (hasHit) return;
        hasHit = true;
        rb.isKinematic = true;

        if (!Networking.IsOwner(gameObject)) return;
        Debug.Log("Hit: " + other.name);
        // SendCustomEventDelayedSeconds(nameof(ReturnToPool), returnDelay);
        ReturnToPool();
    }

    public void ApplyForce(Vector3 spawnPosition, Vector3 direction, float speed, VRCObjectPool pool)
    {
        if (!Networking.IsOwner(gameObject)) return;

        this.pool = pool;
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(Fire), spawnPosition, direction * speed);
    }

    [NetworkCallable]
    public void Fire(Vector3 spawnPosition, Vector3 force)
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(force));
        Debug.Log("Firing arrow from " + spawnPosition + " with force " + force);

        this.force = force;
        SendCustomEventDelayedFrames(nameof(Move), 1);
    }

    private Vector3 force;

    public void Move()
    {
        rb.isKinematic = false;
        rb.velocity = force;
    }

    private void ReturnToPool()
    {
        if (pool != null)
        {
            pool.Return(gameObject);
        }
    }
}
