using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SaveLoadUIController : MonoBehaviour
{
    [Header("Buttons")]
    public Button saveButton;
    public Button loadButton;

    [Header("References")]
    public SaveManager saveManager;

    [Header("Message UI")]
    public TextMeshProUGUI messageText;
    public float messageShowTime = 2f;

    private Coroutine messageCoroutine;

    void Start()
    {
        if (saveManager == null)
            saveManager = FindObjectOfType<SaveManager>();

        if (saveButton != null)
            saveButton.onClick.AddListener(OnClickSave);

        if (loadButton != null)
            loadButton.onClick.AddListener(OnClickLoad);

        // 开始时隐藏提示文字
        if (messageText != null)
        {
            messageText.text = "";
            messageText.gameObject.SetActive(false);
        }
    }

    void OnClickSave()
    {
        if (saveManager == null)
        {
            ShowMessage("SaveManager is missing.");
            return;
        }

        saveManager.SaveGame();
        ShowMessage("Archive successful");
    }

    void OnClickLoad()
    {
        if (saveManager == null)
        {
            ShowMessage("SaveManager is missing.");
            return;
        }

        saveManager.LoadGame();
        ShowMessage("The rollback was successful.");
    }

    void ShowMessage(string message)
    {
        if (messageText == null)
        {
            Debug.Log(message);
            return;
        }

        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(ShowMessageRoutine(message));
    }

    IEnumerator ShowMessageRoutine(string message)
    {
        // 显示提示文字
        messageText.gameObject.SetActive(true);
        messageText.text = message;

        yield return new WaitForSeconds(messageShowTime);

        // 两秒后清空并隐藏
        messageText.text = "";
        messageText.gameObject.SetActive(false);

        messageCoroutine = null;
    }
}