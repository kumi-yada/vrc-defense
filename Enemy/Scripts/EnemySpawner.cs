using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class EnemySpawner : UdonSharpBehaviour
{
    [SerializeField] private VRCObjectPool enemyPool;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform target;
    [SerializeField] private float spawnInterval = 5f;

    private float timer;
    private bool isSpawning = false;

    void Update()
    {
        if (spawnInterval <= 0f || !isSpawning) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    public void EndWave()
    {
        if (!Networking.IsMaster) return;
        isSpawning = false;

        foreach (GameObject enemy in enemyPool.Pool)
        {
            Debug.Log("Returning enemy to pool: " + enemy.name);
            enemyPool.Return(enemy);
        }

        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(ToSpawn));
    }

    [NetworkCallable]
    public void ToSpawn()
    {
        Networking.LocalPlayer.Respawn();
    }

    public void StartWave()
    {
        if (!Networking.IsMaster) return;
        if (isSpawning) return;

        timer = spawnInterval;
        isSpawning = true;
    }

    private void SpawnEnemy()
    {
        if (!Networking.IsMaster) return;

        GameObject enemyPrefab = enemyPool.TryToSpawn();
        if (enemyPrefab != null)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            SkeletonEnemy enemy = enemyPrefab.GetComponent<SkeletonEnemy>();
            if (enemy != null)
            {
                enemy.Initialize(spawnPoint, target, enemyPool);
            }
        }
    }
}
