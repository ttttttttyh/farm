using UnityEngine;

public class FarmTile : MonoBehaviour
{
    public SpriteRenderer cropRenderer;

    private SeedData currentSeed;
    private int currentDay = 0;

    private bool isPlanted = false;
    private bool isReadyToHarvest = false;

    public void Plant(SeedData seed)
    {
        if (isPlanted) return;

        currentSeed = seed;
        currentDay = 0;

        isPlanted = true;
        isReadyToHarvest = false;

        //consume seed
        InventoryManager.Instance.ConsumeSeed(seed);

        UpdateVisual();
    }

    public void Grow()
    {
        if (!isPlanted) return;

        currentDay++;

        if (currentDay >= currentSeed.growDays)
        {
            currentDay = currentSeed.growDays;
            isReadyToHarvest = true;
        }

        UpdateVisual();
    }

    public void Harvest()
    {
        if (!isReadyToHarvest) return;

        Debug.Log("Harvest: " + currentSeed.seedName);

        GoldManager.Instance.AddGold(currentSeed.price * 2);

        Clear();
    }

    void UpdateVisual()
    {
        if (currentSeed == null || currentSeed.growthSprites.Length == 0)
            return;

        int index = Mathf.Clamp(currentDay, 0, currentSeed.growthSprites.Length - 1);
        cropRenderer.sprite = currentSeed.growthSprites[index];
    }

    void Clear()
    {
        currentSeed = null;
        isPlanted = false;
        isReadyToHarvest = false;
        currentDay = 0;

        cropRenderer.sprite = null;
    }

    private void OnMouseDown()
    {
        if (!isPlanted)
        {
            SeedData seed = CursorManager.Instance.GetSelectedSeed();

            if (seed != null)
            {
                Plant(seed);
            }
        }
        else if (isReadyToHarvest)
        {
            Harvest();
        }
    }
}