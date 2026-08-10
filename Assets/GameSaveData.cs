using System;
using System.Collections.Generic;

[Serializable]
public class InventoryItemSaveData
{
    public string itemType;   // "Seed" or "Crop" or "Food"
    public string itemName;
    public int amount;
}

[Serializable]
public class FarmTileSaveData
{
    public int x;
    public int y;

    public bool isTilled;
    public bool isWatered;

    public string seedName;
    public int plantedDay;
    public int displayDay;
    public bool isMature;
}

[Serializable]
public class GameSaveData
{
    public int gold;
    public int energy;

    public float playerPosX;
    public float playerPosY;

    // 时间存档
    public int year;
    public int month;
    public int day;
    public int hour;
    public int minute;

    // 天气存档
    public bool hasWeatherData;
    public bool isRaining;

    public List<InventoryItemSaveData> inventoryItems = new List<InventoryItemSaveData>();

    public List<FarmTileSaveData> farmTiles = new List<FarmTileSaveData>();
}