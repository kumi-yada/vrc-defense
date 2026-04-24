
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Gate : UdonSharpBehaviour
{
    public int health = 100;
    public WaveManager waveManager;

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            waveManager.OnGateDestroyed();
        }
    }

    public void Reset()
    {
        health = 100;
    }
}
