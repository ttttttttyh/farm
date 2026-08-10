using UnityEngine;
using TMPro;

public class EatConfirmUI : MonoBehaviour
{
    public static EatConfirmUI Instance;

    [Header("UI")]
    public GameObject rootPanel;
    public TextMeshProUGUI messageText;

    private CropData pendingCrop;
    private RecipeData pendingFood;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Close();
    }

    public void Open(CropData crop)
    {
        if (crop == null)
            return;

        pendingCrop = crop;
        pendingFood = null;

        if (rootPanel != null)
            rootPanel.SetActive(true);

        if (messageText != null)
            messageText.text = $"Do you want to eat {crop.cropName}?\nEnergy +{crop.energyRestore}";
    }

    public void Open(RecipeData food)
    {
        if (food == null)
            return;

        pendingFood = food;
        pendingCrop = null;

        if (rootPanel != null)
            rootPanel.SetActive(true);

        if (messageText != null)
            messageText.text = $"Do you want to eat {food.recipeName}?\nEnergy +{food.restoreEnergy}";
    }

    public void OnClickYes()
    {
        if (pendingCrop != null)
        {
            CropData cropToEat = pendingCrop;

            Close();

            InventoryManager.Instance?.ConsumeCrop(cropToEat);
            EnergyManager.Instance?.RestoreEnergyAndSave(cropToEat.energyRestore);
            CursorManager.Instance?.RefreshCursorAfterItemUse();

            Debug.Log("Eat crop: " + cropToEat.cropName);
            return;
        }

        if (pendingFood != null)
        {
            RecipeData foodToEat = pendingFood;

            Close();

            InventoryManager.Instance?.TryConsumeFood(foodToEat);
            EnergyManager.Instance?.RestoreEnergyAndSave(foodToEat.restoreEnergy);
            CursorManager.Instance?.RefreshCursorAfterItemUse();

            Debug.Log("Eat food: " + foodToEat.recipeName);
            return;
        }

        Close();
    }

    public void OnClickNo()
    {
        Close();
    }

    public void Close()
    {
        pendingCrop = null;
        pendingFood = null;

        if (rootPanel != null)
            rootPanel.SetActive(false);
    }
}