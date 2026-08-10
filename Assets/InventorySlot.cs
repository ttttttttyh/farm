using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI amountText;

    [Header("Item Data")]
    public SeedData seedData;
    public CropData cropData;
    public RecipeData foodData;

    private int amount = 0;

    void Awake()
    {
        ClearWithoutCursorRefresh();
    }

    public void OnClick()
    {
        Debug.Log("Slot clicked!!! name = " + gameObject.name);

        ToolManager tm = FindObjectOfType<ToolManager>();

        if (ShopDialogueUIController.Instance != null &&
            ShopDialogueUIController.Instance.isSellMode)
        {
            if (IsEmpty())
                return;

            if (cropData != null)
            {
                CropData soldCrop = cropData;
                int sellMoney = Mathf.Max(0, soldCrop.sellPrice);
                string soldCropName = soldCrop.cropName;

                amount--;

                bool soldOut = amount <= 0;

                if (soldOut)
                    Clear();
                else
                    UpdateUI();

                GoldManager.Instance?.AddGold(sellMoney);
                CursorManager.Instance?.ClearCursor();

                Debug.Log("Sold crop: " + soldCropName + ", +" + sellMoney);
                return;
            }

            if (seedData != null)
            {
                if (HintUI.Instance != null)
                    HintUI.Instance.ShowHint("这里只能出售作物", 2f);

                Debug.Log("Sell mode: seed cannot be sold");
                return;
            }

            if (foodData != null)
            {
                if (HintUI.Instance != null)
                    HintUI.Instance.ShowHint("食物不能出售", 2f);

                Debug.Log("Sell mode: food cannot be sold");
                return;
            }
        }

        if (IsEmpty())
        {
            Debug.Log("Clicked slot but item is null");

            if (CursorManager.Instance != null)
                CursorManager.Instance.ClearCursor();

            if (tm != null)
                tm.ClearTool();

            return;
        }

        if (foodData != null)
        {
            if (CursorManager.Instance != null &&
                CursorManager.Instance.GetSelectedFood() == foodData &&
                CursorManager.Instance.GetSelectedSlot() == this)
            {
                Debug.Log("Food toggled OFF: " + foodData.recipeName);
                CursorManager.Instance.ClearCursor();
                return;
            }

            Debug.Log("Selected food item: " + foodData.recipeName);

            if (tm != null)
                tm.ClearTool();

            if (CursorManager.Instance != null)
                CursorManager.Instance.SetFood(foodData, this);

            return;
        }

        if (cropData != null)
        {
            if (CursorManager.Instance != null &&
                CursorManager.Instance.GetSelectedCrop() == cropData &&
                CursorManager.Instance.GetSelectedSlot() == this)
            {
                Debug.Log("Crop toggled OFF: " + cropData.cropName);
                CursorManager.Instance.ClearCursor();
                return;
            }

            Debug.Log("Selected crop item: " + cropData.cropName);

            if (tm != null)
                tm.ClearTool();

            if (CursorManager.Instance != null)
                CursorManager.Instance.SetCrop(cropData, this);

            return;
        }

        if (seedData != null)
        {
            if (CursorManager.Instance != null &&
                CursorManager.Instance.GetSelectedSeed() == seedData &&
                CursorManager.Instance.GetSelectedSlot() == this)
            {
                Debug.Log("Seed toggled OFF: " + seedData.seedName);
                CursorManager.Instance.ClearCursor();
                return;
            }

            if (tm != null)
                tm.ClearTool();

            if (CursorManager.Instance != null)
                CursorManager.Instance.SetSeed(seedData, this);

            Debug.Log("Selected seed: " + seedData.seedName);
        }
    }

    public void SetSeedItem(SeedData seed, int value)
    {
        if (seed == null)
        {
            Debug.LogWarning($"{name} SetSeedItem failed: seed is null");
            return;
        }

        seedData = seed;
        cropData = null;
        foodData = null;
        amount = value;

        if (icon != null)
        {
            icon.gameObject.SetActive(true);
            icon.enabled = true;
            icon.sprite = seed.icon;
            icon.preserveAspect = true;
        }

        if (amountText != null)
            amountText.gameObject.SetActive(true);

        UpdateUI();
        Debug.Log($"SetSeedItem: {seed.seedName} -> {name}");
    }

    public void SetCropItem(CropData crop, int value)
    {
        if (crop == null)
        {
            Debug.LogWarning($"{name} SetCropItem failed: crop is null");
            return;
        }

        cropData = crop;
        seedData = null;
        foodData = null;
        amount = value;

        if (icon != null)
        {
            icon.gameObject.SetActive(true);
            icon.enabled = true;
            icon.sprite = crop.icon;
            icon.preserveAspect = true;
        }

        if (amountText != null)
            amountText.gameObject.SetActive(true);

        UpdateUI();
        Debug.Log($"SetCropItem: {crop.cropName} -> {name}");
    }

    public void SetFoodItem(RecipeData food, int value)
    {
        if (food == null)
        {
            Debug.LogWarning($"{name} SetFoodItem failed: food is null");
            return;
        }

        foodData = food;
        seedData = null;
        cropData = null;
        amount = value;

        if (icon != null)
        {
            icon.gameObject.SetActive(true);
            icon.enabled = true;
            icon.sprite = food.icon;
            icon.preserveAspect = true;
        }

        if (amountText != null)
            amountText.gameObject.SetActive(true);

        UpdateUI();
        Debug.Log($"SetFoodItem: {food.recipeName} -> {name}");
    }

    public void Add(int value)
    {
        amount += value;
        UpdateUI();
    }

    public bool IsSameSeed(SeedData seed)
    {
        return seedData != null && seedData == seed;
    }

    public bool IsSameCrop(CropData crop)
    {
        return cropData != null && cropData == crop;
    }

    public bool IsSameFood(RecipeData food)
    {
        return foodData != null && foodData == food;
    }

    public bool IsEmpty()
    {
        return seedData == null && cropData == null && foodData == null;
    }

    public int GetAmount()
    {
        return amount;
    }

    public void ConsumeOne()
    {
        if (amount <= 0)
            return;

        amount--;

        if (amount <= 0)
            Clear();
        else
            UpdateUI();

        CursorManager.Instance?.RefreshCursorAfterItemUse();
    }

    public InventoryItemSaveData GetSaveData()
    {
        if (IsEmpty()) return null;

        InventoryItemSaveData data = new InventoryItemSaveData();

        if (seedData != null)
        {
            data.itemType = "Seed";
            data.itemName = seedData.seedName;
            data.amount = amount;
        }
        else if (cropData != null)
        {
            data.itemType = "Crop";
            data.itemName = cropData.cropName;
            data.amount = amount;
        }
        else if (foodData != null)
        {
            data.itemType = "Food";
            data.itemName = foodData.recipeName;
            data.amount = amount;
        }
        else
        {
            return null;
        }

        return data;
    }

    public void ClearSlot()
    {
        seedData = null;
        cropData = null;
        foodData = null;
        amount = 0;

        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }

        if (amountText != null)
            amountText.text = "";
    }

    void UpdateUI()
    {
        if (amountText != null)
            amountText.text = amount > 1 ? amount.ToString() : "";
    }

    void Clear()
    {
        seedData = null;
        cropData = null;
        foodData = null;
        amount = 0;

        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }

        if (amountText != null)
            amountText.text = "";
    }

    void ClearWithoutCursorRefresh()
    {
        seedData = null;
        cropData = null;
        foodData = null;
        amount = 0;

        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }

        if (amountText != null)
            amountText.text = "";
    }
}