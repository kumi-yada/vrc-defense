
using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.AI;
using VRC.SDKBase;
using VRC.Udon;

public class SkeletonEnemy : UdonSharpBehaviour
{
    [Header("Movement")]
    public Transform target;
    public float pathUpdateInterval = 0.25f;
    public HurtBox hurtBox;
    public SkeletonAnimation skeletonAnimation;

    private NavMeshAgent _agent;
    private float _pathUpdateTimer;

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
    }

    private void UpdatePath()
    {
        if (target == null) return;
        if (_agent == null) _agent = GetComponent<NavMeshAgent>();

        // _pathUpdateTimer -= Time.deltaTime;
        // if (_pathUpdateTimer > 0f) return;

        // _pathUpdateTimer = pathUpdateInterval;
        _agent.SetDestination(target.position);
    }

    public void Initialize(Transform spawnTransform, Transform newTarget)
    {
        transform.position = spawnTransform.position;
        transform.rotation = spawnTransform.rotation;
        target = newTarget;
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
        gameObject.SetActive(false);
        skeletonAnimation.Died();
    }
}
