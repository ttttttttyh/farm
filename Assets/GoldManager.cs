using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;

    public int gold = 1000;
    public TMP_Text goldText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public bool HasEnough(int amount)
    {
        return gold >= amount;
    }

    public void SpendGold(int amount)
    {
        gold -= amount;
        UpdateUI();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI();
    }

    public int CurrentGold
    {
        get { return gold; }
    }

    public void SetGold(int value)
    {
        gold = value;
        UpdateUI();
    }

    // 新增：尝试扣除金币，成功返回 true，金币不足返回 false
    public bool TrySpendGold(int amount)
    {
        if (amount <= 0)
            return true;

        if (!HasEnough(amount))
        {
            Debug.Log("Not enough gold!");
            return false;
        }

        SpendGold(amount);
        SaveGoldToPrefs();

        Debug.Log("Gold spent: -" + amount + ", current = " + gold);
        return true;
    }

    // PlayerPrefs 辅助存储
    public void SaveGoldToPrefs()
    {
        PlayerPrefs.SetInt("GoldCache", gold);
        PlayerPrefs.Save();
    }

    public void LoadGoldFromPrefs()
    {
        gold = PlayerPrefs.GetInt("GoldCache", gold);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (goldText != null)
            goldText.text = gold.ToString("D8");
    }
}