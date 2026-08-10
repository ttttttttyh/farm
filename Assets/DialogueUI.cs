using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    public GameObject dialoguePanel;

    [Header("Sell Mode")]
    public bool isSellMode = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        isSellMode = false;
    }

    /// <summary>
    /// 点击 Sell 按钮时调用
    /// 只进入卖出模式，不影响原来的 Buy 功能
    /// </summary>
    public void EnterSellMode()
    {
        isSellMode = true;

        // 保持对话框不关闭
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        // 清掉当前手上的种子/作物/工具，避免误触
        if (CursorManager.Instance != null)
            CursorManager.Instance.ClearCursor();

        ToolManager tm = FindObjectOfType<ToolManager>();
        if (tm != null)
            tm.ClearTool();

        Debug.Log("Enter Sell Mode");
    }

    public void ExitSellMode()
    {
        isSellMode = false;
        Debug.Log("Exit Sell Mode");
    }

    public void CloseDialogue()
    {
        isSellMode = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}