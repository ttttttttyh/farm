using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    [Header("References")]
    public Transform player;
    public GoldManager goldManager;
    public EnergyManager energyManager;
    public InventoryManager inventoryManager;
    public FarmManager farmManager;
    public GameManager gameManager;
    public WeatherManager weatherManager;

    private string savePath;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        savePath = Path.Combine(Application.persistentDataPath, "saveData.json");

        Debug.Log("Persistent Path = " + Application.persistentDataPath);
        Debug.Log("Save Path = " + savePath);
    }

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (farmManager == null)
            farmManager = FindObjectOfType<FarmManager>();

        if (weatherManager == null)
            weatherManager = FindObjectOfType<WeatherManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            SaveGame();
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadGame();
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            OpenSaveFolder();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            PrintSaveFileContent();
        }
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        if (goldManager != null)
            data.gold = goldManager.CurrentGold;

        if (energyManager != null)
            data.energy = energyManager.CurrentEnergy;

        if (player != null)
        {
            data.playerPosX = player.position.x;
            data.playerPosY = player.position.y;
        }

        // 保存时间
        if (gameManager != null)
        {
            data.year = gameManager.GetCurrentYear();
            data.month = gameManager.GetCurrentMonth();
            data.day = gameManager.GetCurrentDay();
            data.hour = gameManager.GetCurrentHour();
            data.minute = gameManager.GetCurrentMinute();
        }

        // 保存天气
        if (weatherManager != null)
        {
            data.hasWeatherData = true;
            data.isRaining = weatherManager.GetRainStateForSave();
        }

        if (inventoryManager != null)
            data.inventoryItems = inventoryManager.GetSaveData();

        if (farmManager != null)
            data.farmTiles = farmManager.GetSaveData();

        string json = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(savePath, json);

            PlayerPrefs.SetInt("HasSave", 1);

            if (goldManager != null)
                PlayerPrefs.SetInt("GoldCache", goldManager.CurrentGold);

            if (energyManager != null)
                PlayerPrefs.SetInt("EnergyCache", energyManager.CurrentEnergy);

            PlayerPrefs.SetString("LastSaveTime", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            PlayerPrefs.Save();

            Debug.Log("游戏已保存：" + savePath);
            Debug.Log("文件是否存在: " + File.Exists(savePath));
            Debug.Log("保存内容：\n" + json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("保存失败：" + e.Message);
        }
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            try
            {
                string json = File.ReadAllText(savePath);
                GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

                if (goldManager != null)
                    goldManager.SetGold(data.gold);

                if (energyManager != null)
                    energyManager.SetEnergy(data.energy);

                if (player != null)
                    player.position = new Vector3(data.playerPosX, data.playerPosY, player.position.z);

                // 读取时间
                if (gameManager != null)
                {
                    if (data.month > 0 && data.day > 0)
                    {
                        int loadYear = data.year <= 0 ? 1 : data.year;
                        gameManager.SetDateTime(loadYear, data.month, data.day, data.hour, data.minute);
                    }
                }

                // 读取背包
                if (inventoryManager != null)
                    inventoryManager.LoadFromSaveData(data.inventoryItems);

                // 读取农田
                if (farmManager != null)
                    farmManager.LoadFromSaveData(data.farmTiles);

                // 读取天气
                // 放在农田之后，只恢复雨动画和天气文字，不重复触发雨天浇水
                if (weatherManager != null && data.hasWeatherData)
                    weatherManager.LoadWeatherState(data.isRaining);

                Debug.Log("游戏已读取：" + savePath);
                Debug.Log("读取内容：\n" + json);
                return;
            }
            catch (System.Exception e)
            {
                Debug.LogError("读取 JSON 存档失败：" + e.Message);
            }
        }

        if (PlayerPrefs.GetInt("HasSave", 0) == 1)
        {
            if (goldManager != null)
                goldManager.SetGold(PlayerPrefs.GetInt("GoldCache", 1000));

            if (energyManager != null)
                energyManager.SetEnergy(PlayerPrefs.GetInt("EnergyCache", 100));

            Debug.Log("未找到 JSON 存档，已从 PlayerPrefs 辅助数据恢复部分状态");
        }
        else
        {
            Debug.LogWarning("没有找到任何存档数据");
        }
    }

    public void OpenSaveFolder()
    {
        string folderPath = Application.persistentDataPath;

        Debug.Log("打开存档目录：" + folderPath);

        if (Directory.Exists(folderPath))
        {
            Application.OpenURL("file://" + folderPath);
        }
        else
        {
            Debug.LogWarning("存档目录不存在：" + folderPath);
        }
    }

    public void PrintSaveFileContent()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("当前没有 JSON 存档文件可打印：" + savePath);
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            Debug.Log("当前 JSON 存档文件内容：\n" + json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("读取存档文件内容失败：" + e.Message);
        }
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}