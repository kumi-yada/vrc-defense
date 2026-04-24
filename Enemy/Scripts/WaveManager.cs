using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class WaveManager : UdonSharpBehaviour
{
    public EnemySpawner spawner;
    public Gate gate;
    public Transform[] playerPositions;
    public float waveTime = 300f;
    private float waveTimer;
    private bool isStarted = false;

    public void Update()
    {
        if (!isStarted) return;

        waveTimer -= Time.deltaTime;
        if (waveTimer <= 0f)
        {
            OnWaveTimeout();
            waveTimer = waveTime;
        }
    }

    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (Networking.LocalPlayer != player) return;
        player.TeleportTo(playerPositions[Random.Range(0, playerPositions.Length)].position, Quaternion.identity);

        if (!isStarted)
        {
            spawner.StartWave();
            waveTimer = waveTime;
            isStarted = true;
        }
    }

    public void OnGateDestroyed()
    {
        Debug.Log("Gate destroyed, ending wave");
        spawner.EndWave();
    }

    public void OnWaveTimeout()
    {
        Debug.Log("Wave ended due to time limit");
        spawner.EndWave();
    }
}
