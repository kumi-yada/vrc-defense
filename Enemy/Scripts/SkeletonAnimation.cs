
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class SkeletonAnimation : UdonSharpBehaviour
{

    [UdonSynced] private bool isWalking;
    [UdonSynced] private bool isAlive;
    [UdonSynced] private bool isSpawning;

    public float spawningDuration = 2f;

    private Animator _animator;
    private float _spawningTimer;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetWalking(bool walking)
    {
        isWalking = walking;
        _animator.SetBool("IsWalking", isWalking);
        RequestSerialization();
    }

    public void Died()
    {
        isAlive = false;
        _animator.SetBool("IsAlive", isAlive);
        RequestSerialization();
    }

    public bool IsSpawning()
    {
        return isSpawning;
    }

    public void Update()
    {
        if (isSpawning)
        {
            _spawningTimer += Time.deltaTime;
            if (_spawningTimer >= spawningDuration)
            {
                isSpawning = false;
                _animator.SetBool("IsSpawning", isSpawning);
                RequestSerialization();
            }
        }
    }

    public void ResetAnimation()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }

        isWalking = false;
        isAlive = true;
        isSpawning = true;
        _spawningTimer = 0f;
        _animator.SetBool("IsSpawning", isSpawning);
        _animator.SetBool("IsWalking", isWalking);
        _animator.SetBool("IsAlive", isAlive);
        RequestSerialization();
    }

    public override void OnDeserialization()
    {
        _animator.SetBool("IsWalking", isWalking);
        _animator.SetBool("IsAlive", isAlive);
        _animator.SetBool("IsSpawning", isSpawning);
    }
}
