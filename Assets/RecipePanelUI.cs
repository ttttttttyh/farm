using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RecipePanelUI : MonoBehaviour
{
    [Header("Recipe Data")]
    public RecipeData[] recipes;

    [Header("UI References")]
    public Transform contentRoot;
    public GameObject recipeItemPrefab;
    public Button closeButton;
    public TextMeshProUGUI messageText;

    [Header("Message Settings")]
    public string successMessagePrefix = "Cooking successful: ";
    public string lackIngredientPrefix = "Cooking failed. Missing ingredient: ";
    public string lackGoldMessage = "Cooking failed. Not enough gold.";
    public string inventoryFullMessage = "Cooking failed. Inventory full.";

    private bool hasGenerated = false;
    private List<RecipeItemUI> recipeItemUIs = new List<RecipeItemUI>();

    void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        GenerateRecipeItems();
    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);

        if (!hasGenerated)
        {
            GenerateRecipeItems();
        }

        RefreshAllRecipeItems();

        if (messageText != null)
            messageText.text = "";

        Debug.Log("RecipePanelUI OpenPanel called.");
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }

    void GenerateRecipeItems()
    {
        if (hasGenerated)
            return;

        if (contentRoot == null)
        {
            Debug.LogWarning("RecipePanelUI: Content Root is missing.");
            return;
        }

        if (recipeItemPrefab == null)
        {
            Debug.LogWarning("RecipePanelUI: Recipe Item Prefab is missing.");
            return;
        }

        for (int i = contentRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(contentRoot.GetChild(i).gameObject);
        }

        recipeItemUIs.Clear();

        if (recipes == null || recipes.Length == 0)
        {
            Debug.LogWarning("RecipePanelUI: No recipes assigned.");
            return;
        }

        foreach (RecipeData recipe in recipes)
        {
            if (recipe == null)
                continue;

            GameObject itemObj = Instantiate(recipeItemPrefab, contentRoot);
            RecipeItemUI itemUI = itemObj.GetComponent<RecipeItemUI>();

            if (itemUI != null)
            {
                itemUI.Init(recipe, this);
                recipeItemUIs.Add(itemUI);
            }
            else
            {
                Debug.LogWarning("RecipeItem prefab does not have RecipeItemUI component.");
            }
        }

        hasGenerated = true;
    }

    public void TryCook(RecipeData recipe)
    {
        if (recipe == null)
            return;

        if (InventoryManager.Instance == null)
        {
            ShowMessage("Cooking failed. InventoryManager is missing.");
            return;
        }

        if (GoldManager.Instance == null)
        {
            ShowMessage("Cooking failed. GoldManager is missing.");
            return;
        }

        if (recipe.requiredCrop == null)
        {
            ShowMessage("Cooking failed. No required ingredient set.");
            return;
        }

        if (!InventoryManager.Instance.HasCrop(recipe.requiredCrop))
        {
            ShowMessage(lackIngredientPrefix + recipe.requiredCrop.cropName);
            Debug.Log("Cooking failed. Missing ingredient: " + recipe.requiredCrop.cropName);
            return;
        }

        if (!GoldManager.Instance.HasEnough(recipe.goldCost))
        {
            ShowMessage(lackGoldMessage);
            Debug.Log("Cooking failed. Not enough gold.");
            return;
        }

        bool consumed = InventoryManager.Instance.TryConsumeCrop(recipe.requiredCrop);
        if (!consumed)
        {
            ShowMessage(lackIngredientPrefix + recipe.requiredCrop.cropName);
            return;
        }

        bool spent = GoldManager.Instance.TrySpendGold(recipe.goldCost);
        if (!spent)
        {
            ShowMessage(lackGoldMessage);
            return;
        }

        InventoryManager.Instance.AddFood(recipe);

        ShowMessage(successMessagePrefix + recipe.recipeName);

        RefreshAllRecipeItems();

        Debug.Log("Cooking successful and added to inventory: " + recipe.recipeName);
    }

    void RefreshAllRecipeItems()
    {
        foreach (RecipeItemUI itemUI in recipeItemUIs)
        {
            if (itemUI != null)
            {
                itemUI.RefreshUI();
            }
        }
    }

    void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;

        Debug.Log(message);
    }
}