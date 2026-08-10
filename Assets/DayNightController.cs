using UnityEngine;
using UnityEngine.UI;

public class DayNightController : MonoBehaviour
{
    [Header("Night Overlay")]
    public Image nightOverlay;

    [Range(0f, 1f)]
    public float nightAlpha = 0.45f;   // 夜晚黑度，可自己调

    [Header("Current Time")]
    [Range(0, 23)]
    public int currentHour = 12;       // 测试用：当前小时

    void Update()
    {
        UpdateDayNight();
    }

    void UpdateDayNight()
    {
        if (nightOverlay == null) return;

        // 20:00 ~ 23:59 或 00:00 ~ 05:59 为夜晚
        bool isNight = (currentHour >= 20 || currentHour < 6);

        Color c = nightOverlay.color;
        c.a = isNight ? nightAlpha : 0f;
        nightOverlay.color = c;
    }

    // 给外部时间系统调用
    public void SetHour(int hour)
    {
        currentHour = hour;
        UpdateDayNight();
    }
}