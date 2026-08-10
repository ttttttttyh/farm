using UnityEngine;
using TMPro;
using System.Collections;

public class WeatherManager : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public FarmManager farmManager;
    public RainSpawner rainSpawner;
    public TextMeshProUGUI weatherText;

    [Header("Season Rain Chances")]
    [Range(0f, 1f)] public float springRainChance = 0.35f;
    [Range(0f, 1f)] public float summerRainChance = 0.25f;
    [Range(0f, 1f)] public float autumnRainChance = 0.20f;
    [Range(0f, 1f)] public float winterRainChance = 0.10f;

    [Header("Current Weather")]
    public bool isRainingToday = false;

    IEnumerator Start()
    {
        yield return null;

        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (farmManager == null)
            farmManager = FindObjectOfType<FarmManager>();

        if (rainSpawner == null)
            rainSpawner = FindObjectOfType<RainSpawner>();

        if (rainSpawner != null)
            rainSpawner.StopRain();

        if (gameManager != null)
            gameManager.OnNewDayStarted += OnNewDayStarted;

        GenerateTodayWeather();
        ApplyTodayWeather();
        UpdateWeatherUI();
    }

    void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnNewDayStarted -= OnNewDayStarted;
    }

    void OnNewDayStarted()
    {
        GenerateTodayWeather();
        ApplyTodayWeather();
        UpdateWeatherUI();
    }

    void GenerateTodayWeather()
    {
        if (gameManager == null)
            return;

        int month = gameManager.GetCurrentMonth();
        int day = gameManager.GetCurrentDay();

        int seed = month * 100 + day;
        Random.InitState(seed);

        float chance = GetRainChanceByMonth(month);
        isRainingToday = Random.value < chance;

        Debug.Log($"Weather Generated -> Month: {month}, Day: {day}, RainToday: {isRainingToday}, Chance: {chance}");
    }

    void ApplyTodayWeather()
    {
        if (isRainingToday)
        {
            if (rainSpawner != null)
                rainSpawner.StartRain();

            if (farmManager != null)
                farmManager.ApplyRainToAllDryTiles();
        }
        else
        {
            if (rainSpawner != null)
                rainSpawner.StopRain();
        }
    }

    // 新增：只恢复天气视觉，不改变农田状态
    void ApplyWeatherVisualOnly()
    {
        if (isRainingToday)
        {
            if (rainSpawner != null)
                rainSpawner.StartRain();
        }
        else
        {
            if (rainSpawner != null)
                rainSpawner.StopRain();
        }
    }

    void UpdateWeatherUI()
    {
        if (weatherText == null)
            return;

        string weatherLine = isRainingToday ? "Rainy" : "Sunny";
        string waterLine = isRainingToday ? "No watering needed" : "Watering needed";

        weatherText.text = $"Today's Weather:\n{weatherLine}\n{waterLine}";
    }

    float GetRainChanceByMonth(int month)
    {
        if (month >= 3 && month <= 5)
            return springRainChance;

        if (month >= 6 && month <= 8)
            return summerRainChance;

        if (month >= 9 && month <= 11)
            return autumnRainChance;

        return winterRainChance;
    }

    public bool IsRainingToday()
    {
        return isRainingToday;
    }

    public bool CurrentRainState
    {
        get { return isRainingToday; }
    }

    // 原有功能：手动设置天气，会同时应用到农田
    public void SetRainState(bool value)
    {
        isRainingToday = value;
        ApplyTodayWeather();
        UpdateWeatherUI();
    }

    // 新增：存档时获取天气状态
    public bool GetRainStateForSave()
    {
        return isRainingToday;
    }

    // 新增：读档时恢复天气状态
    // 注意：这里只恢复雨动画和天气文字，不重新给土地浇水
    public void LoadWeatherState(bool raining)
    {
        isRainingToday = raining;

        ApplyWeatherVisualOnly();
        UpdateWeatherUI();

        Debug.Log("Weather loaded. RainToday = " + isRainingToday);
    }
}