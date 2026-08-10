using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class SeedItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;

    [Header("Knowledge Tooltip Settings")]
    public float autoHideTime = 3f;

    private SeedData data;
    private RectTransform rectTransform;
    private Coroutine hideCoroutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Init(SeedData seed)
    {
        Debug.Log($"SeedItemUI.Init called on {gameObject.name}");

        if (seed == null)
        {
            Debug.LogError($"SeedItemUI.Init failed on {gameObject.name}: seed is null");
            return;
        }

        if (icon == null)
        {
            Debug.LogError($"SeedItemUI.Init failed on {gameObject.name}: icon reference is null");
            return;
        }

        if (nameText == null)
        {
            Debug.LogError($"SeedItemUI.Init failed on {gameObject.name}: nameText reference is null");
            return;
        }

        if (priceText == null)
        {
            Debug.LogError($"SeedItemUI.Init failed on {gameObject.name}: priceText reference is null");
            return;
        }

        data = seed;

        Debug.Log($"Init seed -> name: {seed.seedName}, price: {seed.price}, iconNull: {seed.icon == null}");

        icon.sprite = seed.icon;
        nameText.text = seed.seedName;
        priceText.text = seed.price.ToString();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (data == null)
        {
            Debug.LogWarning($"Show knowledge failed on {gameObject.name}: data is null");
            return;
        }

        if (KnowledgeTooltipUI.Instance == null)
        {
            Debug.LogWarning("Show knowledge failed: KnowledgeTooltipUI.Instance is null");
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        KnowledgeTooltipUI.Instance.Show(data, rectTransform);

        hideCoroutine = StartCoroutine(AutoHideKnowledgePanel());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // 这里不立刻隐藏，因为你希望显示 3 秒后自动消失。
        // 如果你想鼠标移开立刻隐藏，可以取消下面这几行注释。

        /*
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (KnowledgeTooltipUI.Instance != null)
        {
            KnowledgeTooltipUI.Instance.Hide();
        }
        */
    }

    private IEnumerator AutoHideKnowledgePanel()
    {
        yield return new WaitForSeconds(autoHideTime);

        if (KnowledgeTooltipUI.Instance != null)
        {
            KnowledgeTooltipUI.Instance.Hide();
        }

        hideCoroutine = null;
    }

    public void OnClick()
    {
        Buy(1);
    }

    public void Buy(int amount)
    {
        if (data == null)
        {
            Debug.LogWarning($"Buy failed on {gameObject.name}: data is null");
            return;
        }

        Debug.Log("CLICK BUY: " + data.seedName);

        int totalCost = data.price * amount;

        if (GoldManager.Instance.HasEnough(totalCost))
        {
            GoldManager.Instance.SpendGold(totalCost);
            InventoryManager.Instance.AddSeed(data);

            Debug.Log("Bought: " + data.seedName);
        }
        else
        {
            Debug.Log("Not enough gold.");
        }
    }
}