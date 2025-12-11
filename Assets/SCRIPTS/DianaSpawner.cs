using Fusion;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DianaSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject targetPrefab; // Prefab de la diana
    [SerializeField] private float minSpawnTime = 1f;    // Tiempo mínimo entre spawns
    [SerializeField] private float maxSpawnTime = 5f;    // Tiempo máximo entre spawns

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);
            Debug.Log("Spawning target...");
            SpawnTarget();
        }
    }

    private void SpawnTarget()
    {
        Vector3 spawnPos = GetSpawnPosition();

        Runner.Spawn(
            targetPrefab,
            spawnPos,
            Quaternion.Euler(90f, 0f, 0f),
            Object.InputAuthority
        );
    }

    private Vector3 GetSpawnPosition()
    {

        float randomX = UnityEngine.Random.Range(-30f, 30f);

        float randomZ = UnityEngine.Random.Range(-30f, 30f);

        float randomY = UnityEngine.Random.Range(5, 10);

        return new Vector3(randomX, randomY, randomZ);
    }
}
