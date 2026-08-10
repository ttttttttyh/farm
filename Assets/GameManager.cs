using UnityEngine;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI References")]
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI timeText;

    [Header("Day Night Effect")]
    public SpriteRenderer nightOverlay;

    [Range(0, 255)]
    public int nightAlphaByte = 193;

    [Header("System References")]
    public SeasonManager seasonManager;
    public FarmManager farmManager;

    [Header("Time Settings")]
    [Tooltip("现实多少秒 = 游戏一天")]
    public float realSecondsPerGameDay = 5f;

    public int startDay = 1;
    public int startHour = 8;
    public int startMonth = 3;

    private int currentMonth;
    private int currentDay;
    private int currentHour;
    private int currentMinute;

    private int currentYear = 1;
    private int currentSeasonIndex = -1;

    public event Action OnDayPassed;
    public event Action OnNewDayStarted;

    // 新增：时间变化事件，后面床上休息每10分钟恢复体力会用到
    public event Action<int, int> OnTimeChanged;

    private int[] daysInMonth = new int[]
    {
        31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31
    };

    private string[] monthNames = new string[]
    {
        "Jan.", "Feb.", "Mar.", "Apr.", "May.", "Jun.",
        "Jul.", "Aug.", "Sep.", "Oct.", "Nov.", "Dec."
    };

    private float minuteAccumulator = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentMonth = startMonth;
        currentDay = startDay;
        currentHour = startHour;
        currentMinute = 0;

        if (seasonManager == null)
        {
            Debug.LogError("SeasonManager reference is missing!");
        }

        if (farmManager == null)
        {
            farmManager = FindObjectOfType<FarmManager>();
            if (farmManager == null)
                Debug.LogWarning("FarmManager reference is missing!");
        }

        UpdateSeasonLogic();
        UpdateUI();
        UpdateDayNightEffect();

        OnTimeChanged?.Invoke(currentHour, currentMinute);
    }

    void Update()
    {
        float gameMinutesPerSecond = (24f * 60f) / realSecondsPerGameDay;

        minuteAccumulator += Time.deltaTime * gameMinutesPerSecond;

        while (minuteAccumulator >= 1f)
        {
            minuteAccumulator -= 1f;
            currentMinute++;

            // 新增：每过1个游戏分钟，通知其他系统
            OnTimeChanged?.Invoke(currentHour, currentMinute);

            if (currentMinute >= 60)
            {
                currentMinute = 0;
                currentHour++;

                OnTimeChanged?.Invoke(currentHour, currentMinute);

                if (currentHour >= 24)
                {
                    currentHour = 0;
                    AdvanceDay();

                    OnTimeChanged?.Invoke(currentHour, currentMinute);
                }

                UpdateDayNightEffect();
            }
        }

        UpdateUI();
    }

    void AdvanceDay()
    {
        currentDay++;
        int maxDays = daysInMonth[currentMonth - 1];

        if (currentDay > maxDays)
        {
            currentDay = 1;
            currentMonth++;

            if (currentMonth > 12)
            {
                currentMonth = 1;
                currentYear++;
                Debug.Log("One year passed!");
            }

            UpdateSeasonLogic();
        }

        OnDayPassed?.Invoke();

        // 先按“昨天是否浇水”来生长，再清空昨天的浇水状态
        if (farmManager != null)
        {
            farmManager.GrowWateredCropsOneDay();
            farmManager.ClearAllWater();
            Debug.Log("New day passed -> only watered crops grew, and all watered state cleared");
        }

        // 到这里，才算“今天正式开始”，天气系统可在这里应用今天的雨天逻辑
        OnNewDayStarted?.Invoke();
    }

    // ================================
    // 新增：睡觉跳到第二天早上八点
    // ================================
    public void SleepToNextMorning()
    {
        Debug.Log("SleepToNextMorning called");

        // 清空分钟累积，避免睡醒后时间突然跳动
        minuteAccumulator = 0f;

        // 进入下一天，复用原来的日期、作物、天气逻辑
        AdvanceDay();

        // 设置为第二天早上 08:00
        currentHour = 8;
        currentMinute = 0;

        // 睡觉后恢复满体力
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.RestoreFullEnergy();
        }
        else
        {
            Debug.LogWarning("EnergyManager.Instance is missing, cannot restore energy.");
        }

        UpdateSeasonLogic();
        UpdateUI();
        UpdateDayNightEffect();

        OnTimeChanged?.Invoke(currentHour, currentMinute);

        Debug.Log("Sleep finished -> next day 08:00, energy full");
    }

    // 新增：用于后面判断床上休息是否过了10分钟
    public int GetCurrentTotalMinutesInDay()
    {
        return currentHour * 60 + currentMinute;
    }

    void UpdateSeasonLogic()
    {
        int newSeasonIndex;

        if (currentMonth >= 3 && currentMonth <= 5)
            newSeasonIndex = 0;
        else if (currentMonth >= 6 && currentMonth <= 8)
            newSeasonIndex = 1;
        else if (currentMonth >= 9 && currentMonth <= 11)
            newSeasonIndex = 2;
        else
            newSeasonIndex = 3;

        if (newSeasonIndex != currentSeasonIndex)
        {
            currentSeasonIndex = newSeasonIndex;

            if (seasonManager != null)
            {
                seasonManager.ChangeSeason(currentSeasonIndex);
            }
        }
    }

    void UpdateUI()
    {
        string daySuffix = GetDaySuffix(currentDay);
        string monthStr = monthNames[currentMonth - 1];

        if (dateText != null)
            dateText.text = $"{monthStr} {currentDay}{daySuffix}";

        if (timeText != null)
            timeText.text = $"{currentHour:D2}:{currentMinute:D2}";
    }

    void UpdateDayNightEffect()
    {
        if (nightOverlay == null) return;

        bool isNight = (currentHour >= 20 || currentHour < 6);

        Color color = nightOverlay.color;
        color.r = 0f;
        color.g = 0f;
        color.b = 0f;
        color.a = isNight ? (nightAlphaByte / 255f) : 0f;
        nightOverlay.color = color;
    }

    string GetDaySuffix(int day)
    {
        if (day >= 11 && day <= 13) return "th";

        switch (day % 10)
        {
            case 1: return "st";
            case 2: return "nd";
            case 3: return "rd";
            default: return "th";
        }
    }

    public int GetTotalDayCount()
    {
        int totalDays = (currentYear - 1) * 365;

        for (int i = 0; i < currentMonth - 1; i++)
        {
            totalDays += daysInMonth[i];
        }

        totalDays += currentDay;
        return totalDays;
    }

    public int GetCurrentHour()
    {
        return currentHour;
    }

    public int GetCurrentMinute()
    {
        return currentMinute;
    }

    public int GetCurrentMonth()
    {
        return currentMonth;
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }
    public int GetCurrentYear()
    {
        return currentYear;
    }

    public void SetDateTime(int year, int month, int day, int hour, int minute)
    {
        currentYear = Mathf.Max(1, year);
        currentMonth = Mathf.Clamp(month, 1, 12);

        int maxDays = daysInMonth[currentMonth - 1];
        currentDay = Mathf.Clamp(day, 1, maxDays);

        currentHour = Mathf.Clamp(hour, 0, 23);
        currentMinute = Mathf.Clamp(minute, 0, 59);

        // 防止读取后时间累积器继续把时间突然推进
        minuteAccumulator = 0f;

        UpdateSeasonLogic();
        UpdateUI();
        UpdateDayNightEffect();

        OnTimeChanged?.Invoke(currentHour, currentMinute);

        Debug.Log("Game time loaded: Year " + currentYear +
                  ", Month " + currentMonth +
                  ", Day " + currentDay +
                  ", Time " + currentHour.ToString("D2") + ":" + currentMinute.ToString("D2"));
    }
}