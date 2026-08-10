using UnityEngine;

public class CropInstance : MonoBehaviour
{
    public SeedData seedData;

    [Header("Runtime State")]
    public int plantedDay = 0;     // 已完成多少次“有效浇水日”
    public int displayDay = 0;     // 当前显示推进到了第几天
    public bool isMature = false;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr == null)
        {
            Debug.LogError("CropInstance requires a SpriteRenderer on the same GameObject.");
        }
    }

    public void Init(SeedData data)
    {
        seedData = data;
        plantedDay = 0;
        displayDay = 0;
        isMature = false;

        RefreshVisual();

        Debug.Log("Crop Init: " + (seedData != null ? seedData.seedName : "NULL") +
                  ", plantedDay = " + plantedDay +
                  ", displayDay = " + displayDay);
    }

    /// <summary>
    /// 当天第一次浇水时调用：
    /// plantedDay + 1
    /// 如果这是第一次有效浇水，则当天立刻进入 displayDay = 1（显示第一天）
    /// </summary>
    public void RegisterWateredToday()
    {
        if (seedData == null || isMature)
            return;

        plantedDay++;

        if (displayDay == 0)
        {
            displayDay = 1;
            RefreshVisual();
        }

        Debug.Log(seedData.seedName + " RegisterWateredToday -> plantedDay = " + plantedDay +
                  ", displayDay = " + displayDay);
    }

    /// <summary>
    /// 跨天时调用：
    /// 如果昨天浇过水，则外观推进一天
    /// plantedDay 不在这里增加，只在浇水当天增加
    /// </summary>
    public void AdvanceVisualOneDay()
    {
        if (seedData == null || isMature)
            return;

        if (displayDay > 0)
        {
            displayDay++;
        }

        if (displayDay >= GetMatureStartDay())
        {
            isMature = true;
        }

        Debug.Log(seedData.seedName + " AdvanceVisualOneDay -> plantedDay = " + plantedDay +
                  ", displayDay = " + displayDay +
                  ", isMature = " + isMature);

        RefreshVisual();
    }

    public void RefreshVisual()
    {
        if (sr == null || seedData == null)
            return;

        if (seedData.growthSprites == null || seedData.growthSprites.Length == 0)
            return;

        int spriteIndex = CalculateGrowthStage();
        spriteIndex = Mathf.Clamp(spriteIndex, 0, seedData.growthSprites.Length - 1);

        sr.sprite = seedData.growthSprites[spriteIndex];

        Debug.Log(seedData.seedName + " RefreshVisual -> stage = " + spriteIndex +
                  ", sprite = " + (sr.sprite != null ? sr.sprite.name : "NULL"));
    }

    /// <summary>
    /// 支持两种配置方式：
    ///
    /// 1) growthStageDays.Length == growthSprites.Length
    ///    表示每张图片“从第几天开始显示”
    ///    例：
    ///    sprites = [seed1, carrot1, carrot2, carrot3]
    ///    days    = [1,     2,       4,       6]
    ///
    /// 2) growthStageDays.Length == growthSprites.Length - 1
    ///    表示前 N-1 张图的开始天数，
    ///    最后一张图默认从 growDays 开始显示
    ///    例：
    ///    sprites = [seed1, carrot1, carrot2, carrot3, carrot4]
    ///    days    = [1,     2,       4,       6]
    ///    growDays = 7
    ///    => 实际开始天数视为 [1, 2, 4, 6, 7]
    /// </summary>
    int CalculateGrowthStage()
    {
        if (displayDay <= 0)
            return 0;

        int[] startDays = BuildStageStartDays();
        if (startDays != null && startDays.Length > 0)
        {
            int stage = 0;

            for (int i = 0; i < startDays.Length; i++)
            {
                if (displayDay >= startDays[i])
                {
                    stage = i;
                }
            }

            return stage;
        }

        // 如果没配置 growthStageDays，就按总天数平均分配
        int stageCount = seedData.growthSprites.Length;
        int totalDays = Mathf.Max(1, seedData.growDays);

        if (displayDay >= totalDays)
            return stageCount - 1;

        float progress = (float)(displayDay - 1) / totalDays;
        int index = Mathf.FloorToInt(progress * stageCount);
        index = Mathf.Clamp(index, 0, stageCount - 1);

        return index;
    }

    int GetMatureStartDay()
    {
        int[] startDays = BuildStageStartDays();

        if (startDays != null && startDays.Length > 0)
        {
            return Mathf.Max(1, startDays[startDays.Length - 1]);
        }

        if (seedData == null)
            return 1;

        return Mathf.Max(1, seedData.growDays);
    }

    /// <summary>
    /// 统一构造“每张图开始显示的天数”
    /// </summary>
    int[] BuildStageStartDays()
    {
        if (seedData == null || seedData.growthSprites == null || seedData.growthSprites.Length == 0)
            return null;

        int spriteCount = seedData.growthSprites.Length;
        int[] raw = seedData.growthStageDays;

        if (raw == null || raw.Length == 0)
            return null;

        // 情况1：长度完全相等
        if (raw.Length == spriteCount)
        {
            int[] result = new int[spriteCount];
            for (int i = 0; i < spriteCount; i++)
            {
                result[i] = Mathf.Max(1, raw[i]);
            }
            return result;
        }

        // 情况2：少一个，最后一张图默认从 growDays 开始
        if (raw.Length == spriteCount - 1)
        {
            int[] result = new int[spriteCount];
            for (int i = 0; i < raw.Length; i++)
            {
                result[i] = Mathf.Max(1, raw[i]);
            }

            result[spriteCount - 1] = Mathf.Max(1, seedData.growDays);
            return result;
        }

        // 其他长度视为无效，走备用逻辑
        Debug.LogWarning(seedData.seedName + " growthStageDays length mismatch. " +
                         "Sprites = " + spriteCount + ", StageDays = " + raw.Length);
        return null;
    }

    public bool CanHarvest()
    {
        return isMature && seedData != null && seedData.crop != null;
    }
}