
using BestHTTP.SecureProtocol.Org.BouncyCastle.Ocsp;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Continuous)]
public class FlyingArrow : UdonSharpBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float returnDelay = 5f;

    private Rigidbody rb;

    [UdonSynced] private Vector3 spawnPosition;
    [UdonSynced] private Vector3 direction;
    [UdonSynced] private float startSpeed;
    [UdonSynced] private bool hasHit = false;

    private VRCObjectPool pool;
    private bool isInitialized = false;
    private GameObject hitObject;

    private bool EnsureOwnership()
    {
        if (Networking.LocalPlayer == null) return true;
        if (Networking.IsOwner(gameObject)) return true;
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        return Networking.IsOwner(gameObject);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnDeserialization()
    {
        Initialize();
        if (hasHit)
        {
            rb.isKinematic = true;
            // if (hitObject != null)
            // {
            //     transform.SetParent(hitObject.transform);
            // }
        }
    }

    private void Initialize()
    {
        if (isInitialized) return;
        if (rb == null) rb = GetComponent<Rigidbody>();

        isInitialized = true;
        transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(direction));
        rb.velocity = direction * startSpeed;
    }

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
        hitObject = collision.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        OnHit(other);
        hitObject = other.gameObject;
    }

    private void OnHit(Collider other)
    {
        if (!Networking.IsOwner(gameObject)) return;
        if (hasHit) return;

        hasHit = true;
        rb.isKinematic = true;
        Debug.Log("Hit: " + other.name);

        // SendCustomEventDelayedSeconds(nameof(ReturnToPool), returnDelay);
        ReturnToPool();
        RequestSerialization();
    }

    public void ApplyForce(Vector3 spawnPosition, Vector3 direction, float speed, VRCObjectPool pool)
    {
        if (!Networking.IsOwner(gameObject)) return;
        if (rb == null) rb = GetComponent<Rigidbody>();

        isInitialized = false;
        hasHit = false;
        rb.isKinematic = false;
        startSpeed = speed;
        this.spawnPosition = spawnPosition;
        this.direction = direction;
        this.pool = pool;
        RequestSerialization();
        Initialize();
    }

    private void ReturnToPool()
    {
        if (pool != null)
        {
            pool.Return(gameObject);
        }
    }
}
