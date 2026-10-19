
using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.AI;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

public class SkeletonEnemy : UdonSharpBehaviour
{
    [Header("Movement")]
    public Transform target;
    public float pathUpdateInterval = 0.25f;
    public HurtBox hurtBox;
    public SkeletonAnimation skeletonAnimation;
    public float deathCleanUpTime = 4f;

    private NavMeshAgent _agent;
    private float _pathUpdateTimer;
    private bool isDead = false;
    private float deathTimer = 0f;
    private VRCObjectPool pool;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Networking.IsOwner(gameObject) && !skeletonAnimation.IsSpawning())
        {
            // UpdatePath();
            skeletonAnimation.SetWalking(_agent.velocity.magnitude > 0.1f);
        }

        if (isDead)
        {
            deathTimer -= Time.deltaTime;
            if (deathTimer <= 0f)
            {
                CleanUp();
            }
        }
    }

    private void UpdatePath()
    {
        if (target == null) return;
        if (_agent == null) _agent = GetComponent<NavMeshAgent>();
        if (_agent == null || !_agent.isOnNavMesh) return;

        // _pathUpdateTimer -= Time.deltaTime;
        // if (_pathUpdateTimer > 0f) return;

        // _pathUpdateTimer = pathUpdateInterval;
        _agent.SetDestination(target.position);
    }

    public void Initialize(Transform spawnTransform, Transform newTarget, VRCObjectPool objectPool)
    {
        pool = objectPool;
        target = newTarget;
        _agent = GetComponent<NavMeshAgent>();

        transform.rotation = spawnTransform.rotation;

        if (_agent == null || !_agent.Warp(spawnTransform.position))
        {
            transform.position = spawnTransform.position;
            Debug.LogWarning("[SkeletonEnemy] Spawn point is not on the NavMesh: " + spawnTransform.name);
        }

        _pathUpdateTimer = 0f;
        skeletonAnimation.ResetAnimation();
        UpdatePath();
        if (hurtBox != null)
        {
            hurtBox.Reset();
        }
    }

    public void OnDied()
    {
        CleanUp();
        // skeletonAnimation.Died();
        // _agent.isStopped = true;
        // deathTimer = deathCleanUpTime;
        // isDead = true;
    }

    public void CleanUp()
    {
        if (pool != null && Networking.IsOwner(gameObject))
        {
            pool.Return(gameObject);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (!Networking.IsOwner(gameObject)) return;

        if (other.name.Contains("Gate"))
        {
            var gate = other.GetComponent<Gate>();
            if (gate != null)
            {
                gate.TakeDamage(10);
                CleanUp();
            }
        }
    }
}
