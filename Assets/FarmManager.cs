using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FarmManager : MonoBehaviour
{
    [Header("Reference Tilemap")]
    public Tilemap groundMap;

    [Header("Visual Tilemaps")]
    public Tilemap grassMap;
    public Tilemap dryTileMap;

    [Header("Weather")]
    public WeatherManager weatherManager;

    [Header("Crop")]
    public GameObject cropPrefab;

    [Header("Save / Load Lookup")]
    public SeedData[] allSeeds;

    private HashSet<Vector3Int> tilledTiles = new HashSet<Vector3Int>();
    private HashSet<Vector3Int> wateredTiles = new HashSet<Vector3Int>();
    private Dictionary<Vector3Int, CropInstance> plantedCrops = new Dictionary<Vector3Int, CropInstance>();

    private Dictionary<Vector3Int, TileBase> dryTileCache = new Dictionary<Vector3Int, TileBase>();

    // 新增：缓存锄地前的草地瓦片，用于回档恢复未锄地外观
    private Dictionary<Vector3Int, TileBase> grassTileCache = new Dictionary<Vector3Int, TileBase>();

    public bool IsTilled(Vector3Int pos)
    {
        return tilledTiles.Contains(pos);
    }

    public bool IsWatered(Vector3Int pos)
    {
        return wateredTiles.Contains(pos);
    }

    public bool HasSeed(Vector3Int pos)
    {
        return plantedCrops.ContainsKey(pos);
    }

    public bool TillGround(Vector3Int pos)
    {
        if (tilledTiles.Contains(pos))
            return false;

        tilledTiles.Add(pos);

        if (dryTileMap != null && !dryTileCache.ContainsKey(pos))
        {
            TileBase originalDryTile = dryTileMap.GetTile(pos);
            dryTileCache[pos] = originalDryTile;
        }

        // 新增：锄地前缓存 grassMap 上的原始草地瓦片
        if (grassMap != null && !grassTileCache.ContainsKey(pos))
        {
            TileBase originalGrassTile = grassMap.GetTile(pos);
            grassTileCache[pos] = originalGrassTile;
        }

        if (grassMap != null)
            grassMap.SetTile(pos, null);

        if (weatherManager != null && weatherManager.IsRainingToday())
        {
            ApplyRainToSingleTile(pos);
            Debug.Log("Tilled during rainy day -> auto watered at: " + pos);
        }

        Debug.Log("Tilled at: " + pos);
        return true;
    }

    public bool WaterGround(Vector3Int pos)
    {
        if (!tilledTiles.Contains(pos))
            return false;

        bool firstWaterToday = wateredTiles.Add(pos);
        if (!firstWaterToday)
            return false;

        if (dryTileMap != null)
            dryTileMap.SetTile(pos, null);

        if (plantedCrops.TryGetValue(pos, out CropInstance crop) && crop != null)
        {
            crop.RegisterWateredToday();
        }

        Debug.Log("Watered at: " + pos + ", firstWaterToday = " + firstWaterToday);
        return true;
    }

    public void ClearWater(Vector3Int pos)
    {
        wateredTiles.Remove(pos);
        RestoreDryTile(pos);
    }

    public void ClearAllWater()
    {
        wateredTiles.Clear();

        foreach (Vector3Int pos in tilledTiles)
        {
            RestoreDryTile(pos);
        }
    }

    public void GrowWateredCropsOneDay()
    {
        foreach (var kv in plantedCrops)
        {
            Vector3Int pos = kv.Key;
            CropInstance crop = kv.Value;

            if (crop == null)
                continue;

            if (wateredTiles.Contains(pos))
            {
                crop.AdvanceVisualOneDay();
                Debug.Log("Crop visual advanced one day at: " + pos);
            }
            else
            {
                Debug.Log("Crop did not advance because it was not watered: " + pos);
            }
        }
    }

    public void PlantSeed(Vector3Int pos, SeedData seed)
    {
        if (cropPrefab == null)
        {
            Debug.LogWarning("CropPrefab is not assigned!");
            return;
        }

        if (seed == null)
        {
            Debug.LogWarning("Seed is null!");
            return;
        }

        if (plantedCrops.ContainsKey(pos))
        {
            Debug.Log("Already planted at: " + pos);
            return;
        }

        if (!tilledTiles.Contains(pos))
        {
            Debug.Log("Cannot plant: tile is not tilled -> " + pos);
            return;
        }

        Vector3 worldPos = groundMap.GetCellCenterWorld(pos);

        GameObject cropObj = Instantiate(cropPrefab, worldPos, Quaternion.identity);
        CropInstance crop = cropObj.GetComponent<CropInstance>();

        if (crop == null)
        {
            Debug.LogError("CropPrefab does not have CropInstance!");
            Destroy(cropObj);
            return;
        }

        crop.Init(seed);
        plantedCrops[pos] = crop;

        Debug.Log("Planted seed: " + seed.seedName + " at " + pos);
    }

    public CropInstance GetCropAt(Vector3Int pos)
    {
        plantedCrops.TryGetValue(pos, out CropInstance crop);
        return crop;
    }

    public void RemoveCrop(Vector3Int pos)
    {
        if (plantedCrops.TryGetValue(pos, out CropInstance crop))
        {
            if (crop != null)
                Destroy(crop.gameObject);

            plantedCrops.Remove(pos);
        }
    }

    public void ApplyRainToAllDryTiles()
    {
        foreach (Vector3Int pos in tilledTiles)
        {
            ApplyRainToSingleTile(pos);
        }

        Debug.Log("Rain applied: all tilled tiles are watered today.");
    }

    private void ApplyRainToSingleTile(Vector3Int pos)
    {
        if (!tilledTiles.Contains(pos))
            return;

        wateredTiles.Add(pos);

        if (dryTileMap != null)
            dryTileMap.SetTile(pos, null);

        if (plantedCrops.TryGetValue(pos, out CropInstance crop) && crop != null)
        {
            crop.RegisterWateredToday();
        }
    }

    private void RestoreDryTile(Vector3Int pos)
    {
        if (dryTileMap == null)
            return;

        if (dryTileCache.TryGetValue(pos, out TileBase cachedTile))
        {
            dryTileMap.SetTile(pos, cachedTile);
        }
    }

    // 新增：恢复 grassMap 上被清掉的草地瓦片
    private void RestoreGrassTile(Vector3Int pos)
    {
        if (grassMap == null)
            return;

        if (grassTileCache.TryGetValue(pos, out TileBase cachedTile))
        {
            grassMap.SetTile(pos, cachedTile);
        }
    }

    // =========================================================
    // 农田存档
    // =========================================================

    public List<FarmTileSaveData> GetSaveData()
    {
        List<FarmTileSaveData> list = new List<FarmTileSaveData>();

        foreach (Vector3Int pos in tilledTiles)
        {
            FarmTileSaveData data = new FarmTileSaveData();

            data.x = pos.x;
            data.y = pos.y;
            data.isTilled = true;
            data.isWatered = wateredTiles.Contains(pos);

            if (plantedCrops.TryGetValue(pos, out CropInstance crop) && crop != null && crop.seedData != null)
            {
                data.seedName = crop.seedData.seedName;
                data.plantedDay = crop.plantedDay;
                data.displayDay = crop.displayDay;
                data.isMature = crop.isMature;
            }
            else
            {
                data.seedName = "";
                data.plantedDay = 0;
                data.displayDay = 0;
                data.isMature = false;
            }

            list.Add(data);
        }

        Debug.Log("Farm save data count = " + list.Count);
        return list;
    }

    public void LoadFromSaveData(List<FarmTileSaveData> dataList)
    {
        ClearFarmRuntimeState();

        if (dataList == null)
        {
            Debug.Log("Farm load data is null.");
            return;
        }

        foreach (FarmTileSaveData data in dataList)
        {
            Vector3Int pos = new Vector3Int(data.x, data.y, 0);

            if (data.isTilled)
            {
                tilledTiles.Add(pos);

                if (dryTileMap != null && !dryTileCache.ContainsKey(pos))
                {
                    TileBase originalDryTile = dryTileMap.GetTile(pos);
                    dryTileCache[pos] = originalDryTile;
                }

                if (grassMap != null && !grassTileCache.ContainsKey(pos))
                {
                    TileBase originalGrassTile = grassMap.GetTile(pos);
                    grassTileCache[pos] = originalGrassTile;
                }

                // 恢复为锄地状态：草地层清空
                if (grassMap != null)
                    grassMap.SetTile(pos, null);

                if (data.isWatered)
                {
                    wateredTiles.Add(pos);

                    if (dryTileMap != null)
                        dryTileMap.SetTile(pos, null);
                }
                else
                {
                    RestoreDryTile(pos);
                }
            }

            if (!string.IsNullOrEmpty(data.seedName))
            {
                SeedData seed = FindSeedByName(data.seedName);

                if (seed != null)
                {
                    RestoreCropAt(pos, seed, data.plantedDay, data.displayDay, data.isMature);
                }
                else
                {
                    Debug.LogWarning("Cannot find seed when loading farm: " + data.seedName);
                }
            }
        }

        Debug.Log("Farm loaded. Tile count = " + dataList.Count);
    }

    private void ClearFarmRuntimeState()
    {
        foreach (var kv in plantedCrops)
        {
            if (kv.Value != null)
                Destroy(kv.Value.gameObject);
        }

        plantedCrops.Clear();
        wateredTiles.Clear();

        // 关键修改：恢复所有当前锄过地块的外观
        foreach (Vector3Int pos in tilledTiles)
        {
            RestoreDryTile(pos);
            RestoreGrassTile(pos);
        }

        tilledTiles.Clear();
        dryTileCache.Clear();
        grassTileCache.Clear();

        Debug.Log("Farm runtime state cleared.");
    }

    private void RestoreCropAt(Vector3Int pos, SeedData seed, int plantedDay, int displayDay, bool isMature)
    {
        if (cropPrefab == null)
        {
            Debug.LogWarning("RestoreCropAt failed: cropPrefab is missing.");
            return;
        }

        if (groundMap == null)
        {
            Debug.LogWarning("RestoreCropAt failed: groundMap is missing.");
            return;
        }

        Vector3 worldPos = groundMap.GetCellCenterWorld(pos);

        GameObject cropObj = Instantiate(cropPrefab, worldPos, Quaternion.identity);
        CropInstance crop = cropObj.GetComponent<CropInstance>();

        if (crop == null)
        {
            Debug.LogWarning("RestoreCropAt failed: cropPrefab has no CropInstance.");
            Destroy(cropObj);
            return;
        }

        crop.Init(seed);
        crop.plantedDay = plantedDay;
        crop.displayDay = displayDay;
        crop.isMature = isMature;
        crop.RefreshVisual();

        plantedCrops[pos] = crop;

        Debug.Log("Restored crop: " + seed.seedName + " at " + pos +
                  ", plantedDay = " + plantedDay +
                  ", displayDay = " + displayDay +
                  ", isMature = " + isMature);
    }

    private SeedData FindSeedByName(string seedName)
    {
        if (allSeeds != null)
        {
            foreach (SeedData seed in allSeeds)
            {
                if (seed != null && seed.seedName == seedName)
                    return seed;
            }
        }

        if (InventoryManager.Instance != null && InventoryManager.Instance.allSeeds != null)
        {
            foreach (SeedData seed in InventoryManager.Instance.allSeeds)
            {
                if (seed != null && seed.seedName == seedName)
                    return seed;
            }
        }

        return null;
    }
}