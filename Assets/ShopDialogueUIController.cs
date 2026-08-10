using UnityEngine;
using TMPro;

public class ShopDialogueUIController : MonoBehaviour
{
    public static ShopDialogueUIController Instance;

    public GameObject dialoguePanel;
    public GameObject seedShopPanel;

    [Header("Optional Shop Logic")]
    public SeedShopUI seedShopUI;

    [Header("Sell Mode")]
    public bool isSellMode = false;

    [Header("Sell Button UI")]
    public TextMeshProUGUI sellButtonText;
    public string sellTextNormal = "Sell";
    public string sellTextSelling = "Stop Selling";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CloseAll();
        RefreshSellButtonText();
    }

    public void OpenDialogue()
    {
        // 打开对话框时不强制退出售卖模式
        // 这样如果你想保留状态也可以；若不想保留，可改成 isSellMode = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (seedShopPanel != null)
            seedShopPanel.SetActive(false);

        RefreshSellButtonText();
        Debug.Log("Dialogue opened");
    }

    public void CloseDialogue()
    {
        ExitSellMode();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        Debug.Log("Dialogue closed");
    }

    // Buy按钮只调用这个
    public void OpenShopFromDialogue()
    {
        Debug.Log("OpenShopFromDialogue called");

        // 进入购买时退出售卖模式
        ExitSellMode();

        // 如果挂了 SeedShopUI，就让它负责“显示 + 初始化商品列表”
        if (seedShopUI != null)
        {
            seedShopUI.OpenShop();
            return;
        }

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (seedShopPanel != null)
            seedShopPanel.SetActive(true);

        Debug.Log("Shop opened from dialogue");
    }

    public void CloseShopBackToDialogue()
    {
        // 关闭商店回到对话框时，不进入售卖模式
        ExitSellMode();

        if (seedShopUI != null)
        {
            seedShopUI.CloseShop();
            RefreshSellButtonText();
            return;
        }

        if (seedShopPanel != null)
            seedShopPanel.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        RefreshSellButtonText();
        Debug.Log("Shop closed -> dialogue reopened");
    }

    // Sell按钮调用这个：切换状态
    public void ToggleSellMode()
    {
        if (isSellMode)
            ExitSellMode();
        else
            EnterSellMode();
    }

    public void EnterSellMode()
    {
        isSellMode = true;

        // 保持对话框显示
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        // 清掉当前手上的工具/种子/作物，避免误操作
        if (CursorManager.Instance != null)
            CursorManager.Instance.ClearCursor();

        ToolManager tm = FindObjectOfType<ToolManager>();
        if (tm != null)
            tm.ClearTool();

        RefreshSellButtonText();
        Debug.Log("Enter Sell Mode");
    }

    public void ExitSellMode()
    {
        isSellMode = false;

        RefreshSellButtonText();
        Debug.Log("Exit Sell Mode");
    }

    public void CloseAll()
    {
        ExitSellMode();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (seedShopPanel != null)
            seedShopPanel.SetActive(false);

        Debug.Log("All shop UI closed");
    }

    public void RefreshSellButtonText()
    {
        if (sellButtonText == null)
            return;

        sellButtonText.text = isSellMode ? sellTextSelling : sellTextNormal;
    }
}