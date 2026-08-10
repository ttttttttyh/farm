using UnityEngine;
using UnityEngine.EventSystems;

public class KitchenInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public float interactDistance = 3f;

    [Header("UI")]
    public RecipePanelUI recipePanelUI;

    [Header("Optional")]
    [Tooltip("如果勾选，则必须点中 Kitchen 的 Collider 才能打开食谱；如果不勾选，只要靠近厨房点击即可打开")]
    public bool requireClickOnKitchenCollider = false;

    private Collider2D kitchenCollider;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        kitchenCollider = GetComponent<Collider2D>();

        if (recipePanelUI == null)
            Debug.LogWarning("KitchenInteraction: RecipePanelUI is missing.");

        if (requireClickOnKitchenCollider && kitchenCollider == null)
            Debug.LogWarning("KitchenInteraction: requireClickOnKitchenCollider is true, but Kitchen has no Collider2D.");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryOpenRecipePanel();
        }
    }

    void TryOpenRecipePanel()
    {
        // 点在 UI 上，不触发厨房
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (player == null)
        {
            Debug.LogWarning("KitchenInteraction: Player is missing.");
            return;
        }

        if (recipePanelUI == null)
        {
            Debug.LogWarning("KitchenInteraction: RecipePanelUI is missing.");
            return;
        }

        // 手上拿着种子、作物或食物时，不打开食谱
        // 这样拿着食物点击人物时，就不会误打开食谱
        if (CursorManager.Instance != null)
        {
            if (CursorManager.Instance.HasSelectedSeed() ||
                CursorManager.Instance.HasSelectedCrop() ||
                CursorManager.Instance.HasSelectedFood())
            {
                Debug.Log("Kitchen ignored because player is holding an item.");
                return;
            }
        }

        float distance = Vector2.Distance(player.position, transform.position);

        if (distance > interactDistance)
        {
            Debug.Log("Too far from kitchen. Distance = " + distance);
            return;
        }

        // 可选：是否必须点中厨房碰撞体
        if (requireClickOnKitchenCollider)
        {
            if (mainCamera == null)
            {
                Debug.LogWarning("KitchenInteraction: Main Camera is missing.");
                return;
            }

            if (kitchenCollider == null)
            {
                Debug.LogWarning("KitchenInteraction: Kitchen Collider is missing.");
                return;
            }

            Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPos);

            bool clickedKitchen = false;

            foreach (Collider2D hit in hits)
            {
                if (hit == kitchenCollider || hit.gameObject == gameObject)
                {
                    clickedKitchen = true;
                    break;
                }
            }

            if (!clickedKitchen)
            {
                Debug.Log("Did not click kitchen collider.");
                return;
            }
        }

        recipePanelUI.OpenPanel();

        Debug.Log("Recipe panel opened by KitchenInteraction.");
    }
}