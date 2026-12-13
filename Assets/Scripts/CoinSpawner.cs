using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Prefab e Quantidade")]
    public GameObject coinPrefab;
    public int coinCount = 5;
    public float coinZPosition = 0f;

    [Header("Respawn")]
    public bool respawnCoins = true;
    public float respawnDelay = 4f; // tempo em segundos após coletar

    [Header("Modo de Geração")]
    public Transform[] spawnPoints;
    public Vector2 areaCenter = new Vector2(0f, 1f);
    public Vector2 areaSize = new Vector2(8f, 1f);
    public bool spawnOnStart = true;

    private readonly HashSet<Transform> occupiedSpawnPoints = new HashSet<Transform>();

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnCoins();
        }
    }

    public void SpawnCoins()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("CoinSpawner: arraste um prefab de moeda para 'Coin Prefab'.");
            return;
        }

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                Transform point = spawnPoints[i];
                if (point == null || occupiedSpawnPoints.Contains(point)) continue;
                SpawnAtPoint(point);
            }
            return;
        }

        for (int i = 0; i < coinCount; i++)
        {
            float randomX = Random.Range(areaCenter.x - areaSize.x * 0.5f, areaCenter.x + areaSize.x * 0.5f);
            float randomY = Random.Range(areaCenter.y - areaSize.y * 0.5f, areaCenter.y + areaSize.y * 0.5f);
            Vector3 pos = new Vector3(randomX, randomY, coinZPosition);

            GameObject coinObj = Instantiate(coinPrefab, pos, Quaternion.identity, transform);
            if (coinObj.TryGetComponent(out CollectibleCoin coin))
            {
                coin.OnCollected += HandleCoinCollectedWithoutPoint;
            }
        }
    }

    private void SpawnAtPoint(Transform point)
    {
        occupiedSpawnPoints.Add(point);
        Vector3 pos = new Vector3(point.position.x, point.position.y, coinZPosition);

        GameObject coinObj = Instantiate(coinPrefab, pos, Quaternion.identity, transform);
        if (coinObj.TryGetComponent(out CollectibleCoin coin))
        {
            coin.OnCollected += collectedCoin => HandleCoinCollectedAtPoint(collectedCoin, point);
        }
    }

    private void HandleCoinCollectedAtPoint(CollectibleCoin coin, Transform point)
    {
        coin.OnCollected -= null;
        occupiedSpawnPoints.Remove(point);

        if (respawnCoins && gameObject.activeInHierarchy)
        {
            StartCoroutine(RespawnAtPointRoutine(point));
        }
    }

    private void HandleCoinCollectedWithoutPoint(CollectibleCoin coin)
    {
        // Mantido caso use geração por área sem spawnPoints
    }

    private IEnumerator RespawnAtPointRoutine(Transform point)
    {
        yield return new WaitForSeconds(respawnDelay);

        if (point != null && !occupiedSpawnPoints.Contains(point) && gameObject.activeInHierarchy)
        {
            SpawnAtPoint(point);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (spawnPoints != null && spawnPoints.Length > 0) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector3(areaCenter.x, areaCenter.y, coinZPosition), new Vector3(areaSize.x, areaSize.y, 0.2f));
    }
}