using UnityEngine;
using TMPro;

public class KnowledgeTooltipUI : MonoBehaviour
{
    public static KnowledgeTooltipUI Instance;

    [Header("Panel")]
    public GameObject panel;

    [Header("Text References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI seasonText;
    public TextMeshProUGUI nutritionText;
    public TextMeshProUGUI recipeText;

    [Header("Position Settings")]
    public Vector2 offset = new Vector2(250f, 0f);

    private RectTransform panelRect;
    private RectTransform parentRect;
    private Canvas rootCanvas;

    void Awake()
    {
        Instance = this;

        rootCanvas = GetComponentInParent<Canvas>();

        if (panel != null)
        {
            panelRect = panel.GetComponent<RectTransform>();
            parentRect = panel.transform.parent.GetComponent<RectTransform>();

            panel.SetActive(false);
        }
    }

    public void Show(SeedData data, RectTransform targetRect)
    {
        if (data == null)
        {
            Debug.LogWarning("KnowledgeTooltipUI.Show failed: data is null");
            return;
        }

        if (panel == null)
        {
            Debug.LogWarning("KnowledgeTooltipUI.Show failed: panel is null");
            return;
        }

        if (panelRect == null)
            panelRect = panel.GetComponent<RectTransform>();

        if (parentRect == null)
            parentRect = panel.transform.parent.GetComponent<RectTransform>();

        panel.SetActive(true);

        if (nameText != null)
            nameText.text = data.seedName;

        if (seasonText != null)
            seasonText.text =data.suitableSeason;

        if (nutritionText != null)
            nutritionText.text = "nutritionValue:" + data.nutritionValue;

        if (recipeText != null)
            recipeText.text = "recommendedRecipe:" + data.recommendedRecipe;

        SetPosition(targetRect);
    }

    public void Hide()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    private void SetPosition(RectTransform targetRect)
    {
        if (targetRect == null || panelRect == null || parentRect == null)
            return;

        Vector3[] corners = new Vector3[4];
        targetRect.GetWorldCorners(corners);

        // 取种子框右侧中点
        Vector3 rightCenterWorld = (corners[2] + corners[3]) / 2f;

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, rightCenterWorld);

        Camera uiCamera = null;

        if (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = rootCanvas.worldCamera;
        }

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPoint,
            uiCamera,
            out localPoint
        );

        panelRect.anchoredPosition = localPoint + offset;
    }
}