
using System.Net.Http.Headers;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;

public class EnemySpawner : UdonSharpBehaviour
{
    [SerializeField] private VRCObjectPool enemyPool;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform target;
    [SerializeField] private float spawnInterval = 5f;
    private float timer;

    void Start()
    {
        timer = spawnInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemyPrefab = enemyPool.TryToSpawn();
        if (enemyPrefab != null)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            SkeletonEnemy enemy = enemyPrefab.GetComponent<SkeletonEnemy>();
            if (enemy != null)
            {
                enemy.Initialize(spawnPoint, target);
            }
        }
    }
}
