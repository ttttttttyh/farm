using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

public class PlayerTileInteractor : MonoBehaviour
{
    public Camera cam;
    public Tilemap groundMap;

    public FarmManager farmManager;
    public ToolManager toolManager;

    [Header("Player")]
    public Transform player;
    public float selfClickRadius = 0.8f;

    [Header("Door Settings")]
    public Vector3Int doorTilePos;
    public Transform exitPoint;
    public int doorRange = 2;
    public ShopDialogueUIController shopUIController;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        if (toolManager == null)
            toolManager = FindObjectOfType<ToolManager>();

        if (farmManager == null)
            farmManager = FindObjectOfType<FarmManager>();
    }

    void Update()
    {
        bool isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (Input.GetMouseButtonDown(0))
        {
            if (isPointerOverUI)
                return;

            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -cam.transform.position.z;

            Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);
            worldPos.z = 0;

            Vector3Int gridPos = groundMap.WorldToCell(worldPos);

            Debug.Log("Click grid: " + gridPos);

            // ================================
            // 新增/修改：拿着作物或食物点击人物，弹出食用确认框
            // ================================
            CropData selectedCrop = CursorManager.Instance != null
                ? CursorManager.Instance.GetSelectedCrop()
                : null;

            RecipeData selectedFood = CursorManager.Instance != null
                ? CursorManager.Instance.GetSelectedFood()
                : null;

            if (selectedCrop != null && IsClickOnPlayer(worldPos))
            {
                Debug.Log("Clicked player while holding crop: " + selectedCrop.cropName);
                EatConfirmUI.Instance?.Open(selectedCrop);
                return;
            }

            if (selectedFood != null && IsClickOnPlayer(worldPos))
            {
                Debug.Log("Clicked player while holding food: " + selectedFood.recipeName);
                EatConfirmUI.Instance?.Open(selectedFood);
                return;
            }

            // ================================
            // 原有：离开商店 / 房间门逻辑
            // ================================
            if (Vector3Int.Distance(gridPos, doorTilePos) <= doorRange)
            {
                ExitShop();
                return;
            }

            // ================================
            // 原有：成熟作物收获
            // ================================
            CropInstance crop = farmManager.GetCropAt(gridPos);
            if (crop != null && crop.CanHarvest())
            {
                HarvestCrop(gridPos, crop);
                return;
            }

            // ================================
            // 原有：工具逻辑
            // ================================
            if (toolManager != null && toolManager.CurrentTool != ToolManager.ToolType.None)
            {
                var tool = toolManager.CurrentTool;

                if (tool == ToolManager.ToolType.Hoe || tool == ToolManager.ToolType.WateringCan)
                {
                    if (EnergyManager.Instance != null && !EnergyManager.Instance.HasEnoughEnergy(1))
                    {
                        Debug.Log("Not enough energy!");

                        if (HintUI.Instance != null)
                            HintUI.Instance.ShowHint("体力不足", 2f);

                        return;
                    }
                }

                if (tool == ToolManager.ToolType.Hoe)
                {
                    bool success = farmManager.TillGround(gridPos);
                    if (success)
                        EnergyManager.Instance?.UseEnergy(1);
                }
                else if (tool == ToolManager.ToolType.WateringCan)
                {
                    bool success = farmManager.WaterGround(gridPos);
                    if (success)
                        EnergyManager.Instance?.UseEnergy(1);
                }

                return;
            }

            // ================================
            // 原有：种子逻辑
            // ================================
            SeedData seed = CursorManager.Instance?.GetSelectedSeed();
            if (seed != null)
            {
                TryPlant(gridPos, seed);
            }
        }
    }

    bool IsClickOnPlayer(Vector3 worldPos)
    {
        if (player == null)
            return false;

        return Vector2.Distance(worldPos, player.position) <= selfClickRadius;
    }

    void TryPlant(Vector3Int pos, SeedData seed)
    {
        if (!farmManager.IsTilled(pos))
        {
            Debug.Log("Need to till first!");

            if (HintUI.Instance != null)
                HintUI.Instance.ShowHint("请先锄地", 2f);

            return;
        }

        if (farmManager.HasSeed(pos))
        {
            Debug.Log("Already planted!");

            if (HintUI.Instance != null)
                HintUI.Instance.ShowHint("这里已经播种了", 2f);

            return;
        }

        farmManager.PlantSeed(pos, seed);
        InventoryManager.Instance?.ConsumeSeed(seed);
    }

    void HarvestCrop(Vector3Int pos, CropInstance crop)
    {
        if (crop == null || crop.seedData == null || crop.seedData.crop == null)
        {
            Debug.LogWarning("Harvest failed: crop data missing");
            return;
        }

        InventoryManager.Instance?.AddCrop(crop.seedData.crop);
        farmManager.RemoveCrop(pos);

        Debug.Log("Harvested crop: " + crop.seedData.crop.cropName + " at " + pos);
    }

    void ExitShop()
    {
        if (player == null || exitPoint == null)
        {
            Debug.LogError("Missing player or exitPoint!");
            return;
        }

        if (shopUIController != null)
            shopUIController.CloseAll();

        player.position = exitPoint.position;

        Animator anim = player.GetComponent<Animator>();
        if (anim != null)
        {
            anim.Play("MeIdle");
        }

        Debug.Log("Exited shop!");
    }
}