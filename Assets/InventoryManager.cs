using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public InventorySlot[] slots;

    [Header("For Save/Load Lookup")]
    public SeedData[] allSeeds;
    public CropData[] allCrops;
    public RecipeData[] allFoods;

    void Awake()
    {
        Instance = this;
    }

    public void AddSeed(SeedData seed)
    {
        if (seed == null || slots == null || slots.Length == 0)
            return;

        Debug.Log("Add seed: " + seed.seedName);

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameSeed(seed))
            {
                Debug.Log("Stack seed into slot: " + slot.name);
                slot.Add(1);
                return;
            }
        }

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsEmpty())
            {
                Debug.Log("Put seed into empty slot: " + slot.name);
                slot.SetSeedItem(seed, 1);
                return;
            }
        }

        Debug.Log("Inventory full!");
    }

    public void AddCrop(CropData crop)
    {
        if (crop == null || slots == null || slots.Length == 0)
            return;

        Debug.Log("Add crop: " + crop.cropName);

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameCrop(crop))
            {
                Debug.Log("Stack crop into slot: " + slot.name);
                slot.Add(1);
                return;
            }
        }

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsEmpty())
            {
                Debug.Log("Put crop into empty slot: " + slot.name);
                slot.SetCropItem(crop, 1);
                return;
            }
        }

        Debug.Log("Inventory full!");
    }

    public void AddFood(RecipeData food)
    {
        if (food == null || slots == null || slots.Length == 0)
            return;

        Debug.Log("Add food: " + food.recipeName);

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameFood(food))
            {
                Debug.Log("Stack food into slot: " + slot.name);
                slot.Add(1);
                return;
            }
        }

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsEmpty())
            {
                Debug.Log("Put food into empty slot: " + slot.name);
                slot.SetFoodItem(food, 1);
                return;
            }
        }

        Debug.Log("Inventory full!");
    }

    public void AddSeed(SeedData seed, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            AddSeed(seed);
        }
    }

    public void AddCrop(CropData crop, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            AddCrop(crop);
        }
    }

    public void AddFood(RecipeData food, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            AddFood(food);
        }
    }

    public void ConsumeSeed(SeedData seed)
    {
        if (seed == null || slots == null) return;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameSeed(seed))
            {
                slot.ConsumeOne();
                return;
            }
        }
    }

    public void ConsumeCrop(CropData crop)
    {
        if (crop == null || slots == null) return;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameCrop(crop))
            {
                slot.ConsumeOne();
                return;
            }
        }
    }

    public void ConsumeFood(RecipeData food)
    {
        if (food == null || slots == null) return;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameFood(food))
            {
                slot.ConsumeOne();
                return;
            }
        }
    }

    public bool HasCrop(CropData crop)
    {
        if (crop == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameCrop(crop))
            {
                return true;
            }
        }

        return false;
    }

    public bool TryConsumeCrop(CropData crop)
    {
        if (crop == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameCrop(crop))
            {
                slot.ConsumeOne();
                Debug.Log("Consume crop for cooking: " + crop.cropName);
                return true;
            }
        }

        Debug.Log("No required crop in inventory: " + crop.cropName);
        return false;
    }

    public bool HasSeed(SeedData seed)
    {
        if (seed == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameSeed(seed))
            {
                return true;
            }
        }

        return false;
    }

    public bool TryConsumeSeed(SeedData seed)
    {
        if (seed == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameSeed(seed))
            {
                slot.ConsumeOne();
                Debug.Log("Consume seed: " + seed.seedName);
                return true;
            }
        }

        Debug.Log("No seed in inventory: " + seed.seedName);
        return false;
    }

    public bool HasFood(RecipeData food)
    {
        if (food == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameFood(food))
            {
                return true;
            }
        }

        return false;
    }

    public bool TryConsumeFood(RecipeData food)
    {
        if (food == null || slots == null)
            return false;

        foreach (var slot in slots)
        {
            if (slot != null && slot.IsSameFood(food))
            {
                slot.ConsumeOne();
                Debug.Log("Consume food: " + food.recipeName);
                return true;
            }
        }

        Debug.Log("No food in inventory: " + food.recipeName);
        return false;
    }

    public List<InventoryItemSaveData> GetSaveData()
    {
        List<InventoryItemSaveData> list = new List<InventoryItemSaveData>();

        foreach (var slot in slots)
        {
            if (slot == null) continue;
            if (slot.IsEmpty()) continue;

            InventoryItemSaveData data = slot.GetSaveData();
            if (data != null)
            {
                list.Add(data);
            }
        }

        return list;
    }

    public void LoadFromSaveData(List<InventoryItemSaveData> dataList)
    {
        ClearAllSlots();

        if (dataList == null) return;

        foreach (var data in dataList)
        {
            if (data.itemType == "Seed")
            {
                SeedData seed = FindSeedByName(data.itemName);
                if (seed != null)
                    AddSeed(seed, data.amount);
            }
            else if (data.itemType == "Crop")
            {
                CropData crop = FindCropByName(data.itemName);
                if (crop != null)
                    AddCrop(crop, data.amount);
            }
            else if (data.itemType == "Food")
            {
                RecipeData food = FindFoodByName(data.itemName);
                if (food != null)
                    AddFood(food, data.amount);
            }
        }
    }

    public void ClearAllSlots()
    {
        foreach (var slot in slots)
        {
            if (slot != null)
                slot.ClearSlot();
        }
    }

    SeedData FindSeedByName(string name)
    {
        foreach (var seed in allSeeds)
        {
            if (seed != null && seed.seedName == name)
                return seed;
        }

        return null;
    }

    CropData FindCropByName(string name)
    {
        foreach (var crop in allCrops)
        {
            if (crop != null && crop.cropName == name)
                return crop;
        }

        return null;
    }

    RecipeData FindFoodByName(string name)
    {
        foreach (var food in allFoods)
        {
            if (food != null && food.recipeName == name)
                return food;
        }

        return null;
    }
}