using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeItemUI : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TextMeshProUGUI recipeNameText;
    public TextMeshProUGUI ingredientText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI effectText;

    private Button itemButton;

    private RecipeData recipeData;
    private RecipePanelUI recipePanelUI;

    public void Init(RecipeData data, RecipePanelUI panelUI)
    {
        recipeData = data;
        recipePanelUI = panelUI;

        itemButton = GetComponent<Button>();

        if (itemButton != null)
        {
            itemButton.onClick.RemoveAllListeners();
            itemButton.onClick.AddListener(OnItemClicked);
        }
        else
        {
            Debug.LogWarning("RecipeItemUI: RecipeItem has no Button component.");
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (recipeData == null)
            return;

        if (icon != null)
            icon.sprite = recipeData.icon;

        if (recipeNameText != null)
            recipeNameText.text = recipeData.recipeName;

        if (ingredientText != null)
        {
            if (recipeData.requiredCrop != null)
                ingredientText.text = recipeData.requiredCrop.cropName;
            else
                ingredientText.text = "None";
        }

        if (costText != null)
            costText.text = recipeData.goldCost.ToString();

        if (effectText != null)
            effectText.text = "+" + recipeData.restoreEnergy.ToString();
    }

    void OnItemClicked()
    {
        if (recipePanelUI != null && recipeData != null)
        {
            recipePanelUI.TryCook(recipeData);
        }
    }
}