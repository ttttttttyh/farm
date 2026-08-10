using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipeData", menuName = "Farm Game/Recipe Data")]
public class RecipeData : ScriptableObject
{
    [Header("Basic Info")]
    public string recipeName;
    public Sprite icon;

    [Header("Required Ingredient")]
    public CropData requiredCrop;

    [Header("Cost")]
    public int goldCost = 0;

    [Header("Effect")]
    public int restoreEnergy = 0;

    [TextArea]
    public string description;
}