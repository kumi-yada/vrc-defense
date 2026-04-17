
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class FlyingArrow : UdonSharpBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float returnDelay = 5f;

    private Rigidbody rb;

    [UdonSynced] private Vector3 spawnPosition;
    [UdonSynced] private Vector3 direction;
    [UdonSynced] private float startSpeed;

    private VRCObjectPool pool;
    private bool isInitialized = false;
    private bool hasHit = false;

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

    public void ApplyForce(Vector3 spawnPosition,Vector3 direction, float speed, VRCObjectPool pool)
    {
        if (!EnsureOwnership()) return;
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

    public override void OnDeserialization()
    {
        Initialize();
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
        if (!hasHit && rb != null && rb.velocity != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(rb.velocity);
    }

    private void OnCollisionEnter(Collision collision)
    {
        OnHit(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnHit(other);
    }

    private void OnHit(Collider other)
    {
        if (!Networking.IsOwner(gameObject)) return;
        if (hasHit) return;

        hasHit = true;
        rb.isKinematic = true;
        SendCustomEventDelayedSeconds(nameof(ReturnToPool), returnDelay);
        Debug.Log("Hit: " + other.name);
    }

    public void ReturnToPool()
    {
        if (pool != null)
        {
            pool.Return(gameObject);
        }
    }
}
