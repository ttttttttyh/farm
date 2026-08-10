using UnityEngine;

[CreateAssetMenu(fileName = "NewSeedData", menuName = "Farm/Seed Data")]
public class SeedData : ScriptableObject
{
    public string seedName;
    public int price;
    public Sprite icon;

    [Header("Growth")]
    public Sprite[] growthSprites;     // 第0张就是 seed1
    public int[] growthStageDays;      // 例：[0,3,6,10]
    public int growDays;               // 总成熟天数

    [Header("Harvest")]
    public CropData crop;

    [Header("Knowledge Info")]
    [TextArea(1, 3)]
    public string suitableSeason;

    [TextArea(2, 5)]
    public string nutritionValue;

    [TextArea(2, 5)]
    public string recommendedRecipe;
}