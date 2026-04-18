
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class HurtBox : UdonSharpBehaviour
{
    public int maxHealth = 100;
    public UdonBehaviour onHitTarget;
    public string onHitEvent = "OnHit";

    public UdonBehaviour onDiedTarget;
    public string onDiedEvent = "OnDied";
    public Slider healthBarSlider;

    [UdonSynced] private bool _isDead;
    [UdonSynced] private int _currentHealth;

    private Collider _collider;

    void Start()
    {
        _collider = GetComponent<Collider>();
        _currentHealth = maxHealth;
        _isDead = false;
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = _currentHealth;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isDead || !Networking.IsOwner(gameObject)) return;
        // if ((triggerLayers.value & (1 << other.gameObject.layer)) == 0) return;

        HitBox hitBox = other.GetComponent<HitBox>();
        if (hitBox == null) return;

        Debug.Log($"Hit by {other.gameObject.name} with damage {hitBox.damage}");
        _currentHealth -= hitBox.damage;

        if (onHitTarget != null)
            onHitTarget.SendCustomEvent(onHitEvent);

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            _isDead = true;
            EmitDeath();
        }

        Physics.IgnoreCollision(_collider, other);
        UpdateHealth();
        RequestSerialization();
    }

    public void Reset()
    {
        _currentHealth = maxHealth;
        _isDead = false;
        if (healthBarSlider != null)
        {
            healthBarSlider.value = _currentHealth;
        }
        RequestSerialization();
    }

    public override void OnDeserialization()
    {
        if (_isDead)
        {
            EmitDeath();
        }

        UpdateHealth();
    }

    private void EmitDeath()
    {
        if (onDiedTarget != null)
            onDiedTarget.SendCustomEvent(onDiedEvent);
    }

    private void UpdateHealth()
    {
        if (healthBarSlider != null)
        {
            healthBarSlider.value = _currentHealth;
        }
    }
}
