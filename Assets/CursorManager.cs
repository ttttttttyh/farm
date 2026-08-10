using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    private SeedData currentSeed;
    private CropData currentCrop;
    private RecipeData currentFood;
    private InventorySlot currentSlot;

    [Header("Default Cursor")]
    public Texture2D defaultCursor;
    public Vector2 defaultCursorHotspot = Vector2.zero;

    [Header("Seed Cursor")]
    public Texture2D defaultSeedCursor;
    public Vector2 seedCursorHotspot = Vector2.zero;

    [Header("Food Cursor")]
    public Texture2D defaultFoodCursor;
    public Vector2 foodCursorHotspot = Vector2.zero;

    void Awake()
    {
        Instance = this;
    }

    public void SetSeed(SeedData seed, InventorySlot slot)
    {
        currentSeed = seed;
        currentCrop = null;
        currentFood = null;
        currentSlot = slot;

        Debug.Log("SetSeed called: " + (seed != null ? seed.seedName : "null"));

        if (defaultSeedCursor != null)
        {
            Cursor.SetCursor(defaultSeedCursor, seedCursorHotspot, CursorMode.ForceSoftware);
        }
        else
        {
            ApplyDefaultCursor();
        }
    }

    public void SetCrop(CropData crop, InventorySlot slot)
    {
        currentCrop = crop;
        currentSeed = null;
        currentFood = null;
        currentSlot = slot;

        Debug.Log("SetCrop called: " + (crop != null ? crop.cropName : "null"));

        if (crop != null && crop.cursorTexture != null)
        {
            Cursor.SetCursor(crop.cursorTexture, crop.cursorHotspot, CursorMode.ForceSoftware);
        }
        else
        {
            ApplyDefaultCursor();
        }
    }

    // 新增：选中烹饪食物
    public void SetFood(RecipeData food, InventorySlot slot)
    {
        currentFood = food;
        currentSeed = null;
        currentCrop = null;
        currentSlot = slot;

        Debug.Log("SetFood called: " + (food != null ? food.recipeName : "null"));

        if (defaultFoodCursor != null)
        {
            Cursor.SetCursor(defaultFoodCursor, foodCursorHotspot, CursorMode.ForceSoftware);
        }
        else
        {
            ApplyDefaultCursor();
        }
    }

    public SeedData GetSelectedSeed()
    {
        return currentSeed;
    }

    public CropData GetSelectedCrop()
    {
        return currentCrop;
    }

    // 新增：获取当前选中的食物
    public RecipeData GetSelectedFood()
    {
        return currentFood;
    }

    public InventorySlot GetSelectedSlot()
    {
        return currentSlot;
    }

    public bool HasSelectedSeed()
    {
        return currentSeed != null;
    }

    public bool HasSelectedCrop()
    {
        return currentCrop != null;
    }

    // 新增：判断是否选中了食物
    public bool HasSelectedFood()
    {
        return currentFood != null;
    }

    public void RefreshCursorAfterItemUse()
    {
        if (currentSlot == null || currentSlot.IsEmpty())
        {
            ClearCursor();
            return;
        }

        // 还拿着种子
        if (currentSeed != null &&
            currentSlot.seedData == currentSeed &&
            currentSlot.GetAmount() > 0)
        {
            if (defaultSeedCursor != null)
                Cursor.SetCursor(defaultSeedCursor, seedCursorHotspot, CursorMode.ForceSoftware);
            else
                ApplyDefaultCursor();

            return;
        }

        // 还拿着作物
        if (currentCrop != null &&
            currentSlot.cropData == currentCrop &&
            currentSlot.GetAmount() > 0)
        {
            if (currentCrop.cursorTexture != null)
                Cursor.SetCursor(currentCrop.cursorTexture, currentCrop.cursorHotspot, CursorMode.ForceSoftware);
            else
                ApplyDefaultCursor();

            return;
        }

        // 新增：还拿着食物
        if (currentFood != null &&
            currentSlot.foodData == currentFood &&
            currentSlot.GetAmount() > 0)
        {
            if (defaultFoodCursor != null)
                Cursor.SetCursor(defaultFoodCursor, foodCursorHotspot, CursorMode.ForceSoftware);
            else
                ApplyDefaultCursor();

            return;
        }

        ClearCursor();
    }

    public void ClearCursor()
    {
        currentSeed = null;
        currentCrop = null;
        currentFood = null;
        currentSlot = null;

        ApplyDefaultCursor();

        Debug.Log("Cursor cleared");
    }

    private void ApplyDefaultCursor()
    {
        if (defaultCursor != null)
            Cursor.SetCursor(defaultCursor, defaultCursorHotspot, CursorMode.ForceSoftware);
        else
            Cursor.SetCursor(null, Vector2.zero, CursorMode.ForceSoftware);
    }
}