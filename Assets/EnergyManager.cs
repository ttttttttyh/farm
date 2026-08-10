using UnityEngine;
using UnityEngine.UI;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance;

    [Header("Energy Settings")]
    public int maxEnergy = 100;
    public int currentEnergy = 100;

    [Header("UI")]
    public Slider energySlider;
    public Image fillImage;

    [Header("Colors")]
    public Color normalColor = Color.green;
    public Color midColor = new Color(1f, 0.5f, 0f);
    public Color lowColor = Color.red;

    [Header("Thresholds")]
    public int midThreshold = 50;
    public int lowThreshold = 20;

    [Header("Animation")]
    public float smoothSpeed = 5f;

    private float targetValue;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        targetValue = currentEnergy;

        if (energySlider != null)
        {
            energySlider.minValue = 0;
            energySlider.maxValue = maxEnergy;
            energySlider.value = currentEnergy;
            energySlider.interactable = false;
        }

        RefreshColor();
    }

    void Update()
    {
        if (energySlider != null)
        {
            energySlider.value = Mathf.Lerp(
                energySlider.value,
                targetValue,
                Time.deltaTime * smoothSpeed
            );

            if (Mathf.Abs(energySlider.value - targetValue) < 0.05f)
            {
                energySlider.value = targetValue;
            }
        }
    }

    public bool HasEnoughEnergy(int amount)
    {
        return currentEnergy >= amount;
    }

    public void UseEnergy(int amount)
    {
        if (amount <= 0) return;

        currentEnergy -= amount;
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        targetValue = currentEnergy;
        RefreshColor();

        Debug.Log("Energy used: -" + amount + ", current = " + currentEnergy);
    }

    public void RestoreEnergy(int amount)
    {
        if (amount <= 0) return;

        currentEnergy += amount;
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        targetValue = currentEnergy;
        RefreshColor();

        Debug.Log("Energy restored: +" + amount + ", current = " + currentEnergy);
    }

    public int CurrentEnergy
    {
        get { return currentEnergy; }
    }

    public void SetEnergy(int value)
    {
        currentEnergy = Mathf.Clamp(value, 0, maxEnergy);
        targetValue = currentEnergy;
        RefreshColor();

        if (energySlider != null)
            energySlider.value = currentEnergy;
    }

    // ================================
    // Ë¯¾õ / ÐÝÏ¢ / Åëâ¿Ïà¹Ø½Ó¿Ú
    // ================================

    public bool IsEnergyEmpty()
    {
        return currentEnergy <= 0;
    }

    public bool IsEnergyFull()
    {
        return currentEnergy >= maxEnergy;
    }

    public void RestoreFullEnergy()
    {
        currentEnergy = maxEnergy;
        targetValue = currentEnergy;
        RefreshColor();

        if (energySlider != null)
            energySlider.value = currentEnergy;

        SaveEnergyToPrefs();

        Debug.Log("Energy restored to full: " + currentEnergy);
    }

    public void RestoreOneEnergy()
    {
        if (IsEnergyFull())
            return;

        RestoreEnergy(1);
        SaveEnergyToPrefs();

        Debug.Log("Resting restored 1 energy, current = " + currentEnergy);
    }

    public void RestoreEnergyAndSave(int amount)
    {
        RestoreEnergy(amount);
        SaveEnergyToPrefs();
    }

    public void UseEnergyAndSave(int amount)
    {
        UseEnergy(amount);
        SaveEnergyToPrefs();
    }

    // PlayerPrefs ¸¨Öú´æ´¢
    public void SaveEnergyToPrefs()
    {
        PlayerPrefs.SetInt("EnergyCache", currentEnergy);
        PlayerPrefs.Save();
    }

    public void LoadEnergyFromPrefs()
    {
        currentEnergy = PlayerPrefs.GetInt("EnergyCache", currentEnergy);
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        targetValue = currentEnergy;
        RefreshColor();

        if (energySlider != null)
            energySlider.value = currentEnergy;
    }

    void RefreshColor()
    {
        if (fillImage == null)
            return;

        if (currentEnergy <= lowThreshold)
        {
            fillImage.color = lowColor;
        }
        else if (currentEnergy <= midThreshold)
        {
            fillImage.color = midColor;
        }
        else
        {
            fillImage.color = normalColor;
        }
    }
}