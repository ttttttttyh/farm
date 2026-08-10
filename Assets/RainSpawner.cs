using UnityEngine;
using System.Collections.Generic;

public class RainSpawner : MonoBehaviour
{
    [Header("Rain Prefab")]
    public GameObject rainDropPrefab;

    [Header("Spawn Settings")]
    public int rainCount = 100;
    public Vector2 areaSize = new Vector2(22f, 14f);
    public Vector2 spawnCenterOffset = Vector2.zero;

    [Header("Sorting")]
    public int sortingOrder = 6;

    [Header("Random Scale")]
    public Vector2 scaleRange = new Vector2(0.8f, 1.2f);

    private List<GameObject> spawnedRainDrops = new List<GameObject>();
    private bool hasGenerated = false;

    void Start()
    {
        StopRain();
    }

    public void GenerateRain()
    {
        ClearRain();

        if (rainDropPrefab == null)
        {
            Debug.LogWarning("Rain Drop Prefab is missing!");
            return;
        }

        Vector3 center = transform.position + new Vector3(spawnCenterOffset.x, spawnCenterOffset.y, 0f);

        for (int i = 0; i < rainCount; i++)
        {
            float randomX = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
            float randomY = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);

            Vector3 spawnPos = center + new Vector3(randomX, randomY, 0f);

            GameObject rainObj = Instantiate(rainDropPrefab, spawnPos, Quaternion.identity, transform);

            float randomScale = Random.Range(scaleRange.x, scaleRange.y);
            rainObj.transform.localScale = new Vector3(randomScale, randomScale, 1f);

            SpriteRenderer sr = rainObj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingOrder = sortingOrder;
            }

            spawnedRainDrops.Add(rainObj);
        }

        hasGenerated = true;
    }

    public void ClearRain()
    {
        for (int i = 0; i < spawnedRainDrops.Count; i++)
        {
            if (spawnedRainDrops[i] != null)
            {
                Destroy(spawnedRainDrops[i]);
            }
        }

        spawnedRainDrops.Clear();
        hasGenerated = false;
    }

    public void StartRain()
    {
        if (!hasGenerated)
        {
            GenerateRain();
        }

        for (int i = 0; i < spawnedRainDrops.Count; i++)
        {
            if (spawnedRainDrops[i] != null)
            {
                spawnedRainDrops[i].SetActive(true);
            }
        }
    }

    public void StopRain()
    {
        for (int i = 0; i < spawnedRainDrops.Count; i++)
        {
            if (spawnedRainDrops[i] != null)
            {
                spawnedRainDrops[i].SetActive(false);
            }
        }
    }
}