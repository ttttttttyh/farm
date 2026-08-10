using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BedInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public float interactDistance = 2f;

    [Header("UI - Sleep Choice Panel")]
    public GameObject sleepChoicePanel;
    public Button sleepButton;
    public Button restButton;

    [Header("UI - Next Day Panel")]
    public GameObject nextDayPanel;
    public TextMeshProUGUI nextDayText;
    public float nextDayPanelShowTime = 1.5f;

    [Header("UI - Rest Panel")]
    public GameObject restPanel;
    public Button getUpButton;

    // 保留这个引用，但不在代码里修改文字
    // 文字内容直接在 Unity 的 TextMeshPro 组件里设置
    public TextMeshProUGUI restTipText;

    [Header("Rest Settings")]
    [Tooltip("游戏内多少分钟恢复1点体力")]
    public int recoverIntervalGameMinutes = 10;

    [Header("Optional Player Control")]
    public MonoBehaviour playerMovementScript;
    public MonoBehaviour playerTileInteractorScript;

    private bool isNearBed = false;
    private bool isResting = false;
    private bool isSleeping = false;

    private int lastRecoverTotalMinutes = 0;

    void Start()
    {
        if (sleepChoicePanel != null)
            sleepChoicePanel.SetActive(false);

        if (nextDayPanel != null)
            nextDayPanel.SetActive(false);

        if (restPanel != null)
            restPanel.SetActive(false);

        if (sleepButton != null)
            sleepButton.onClick.AddListener(OnSleepButtonClicked);

        if (restButton != null)
            restButton.onClick.AddListener(OnRestButtonClicked);

        if (getUpButton != null)
            getUpButton.onClick.AddListener(GetUpFromBed);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTimeChanged += HandleGameTimeChanged;
        }
        else
        {
            Debug.LogWarning("GameManager.Instance is missing. BedInteraction cannot listen to game time.");
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTimeChanged -= HandleGameTimeChanged;
        }
    }

    void Update()
    {
        CheckPlayerDistance();

        if (isSleeping)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            TryInteractWithBed();
        }

        if (isResting)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GetUpFromBed();
            }
        }
    }

    void CheckPlayerDistance()
    {
        if (player == null)
        {
            isNearBed = false;
            return;
        }

        float distance = Vector2.Distance(player.position, transform.position);
        isNearBed = distance <= interactDistance;
    }

    void TryInteractWithBed()
    {
        if (!isNearBed)
            return;

        if (isResting || isSleeping)
            return;

        if (sleepChoicePanel != null)
            sleepChoicePanel.SetActive(true);

        Debug.Log("Bed sleep choice panel opened.");
    }

    void OnSleepButtonClicked()
    {
        if (isSleeping)
            return;

        HideSleepChoicePanel();
        StartCoroutine(SleepRoutine());
    }

    IEnumerator SleepRoutine()
    {
        isSleeping = true;
        isResting = false;

        DisablePlayerControl();

        if (nextDayPanel != null)
            nextDayPanel.SetActive(true);

        if (nextDayText != null)
            nextDayText.text = "You've slept all night and your strength has fully recovered.";

        yield return new WaitForSeconds(nextDayPanelShowTime);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SleepToNextMorning();
        }
        else
        {
            Debug.LogWarning("GameManager.Instance is missing. Cannot sleep to next morning.");
        }

        if (nextDayPanel != null)
            nextDayPanel.SetActive(false);

        isSleeping = false;
        isResting = true;

        if (restPanel != null)
            restPanel.SetActive(true);

        if (GameManager.Instance != null)
            lastRecoverTotalMinutes = GameManager.Instance.GetCurrentTotalMinutesInDay();

        Debug.Log("Sleep finished. Player is resting on bed.");
    }

    void OnRestButtonClicked()
    {
        HideSleepChoicePanel();
        StartResting();
    }

    void StartResting()
    {
        if (isResting)
            return;

        isResting = true;
        isSleeping = false;

        DisablePlayerControl();

        if (restPanel != null)
            restPanel.SetActive(true);

        if (GameManager.Instance != null)
        {
            lastRecoverTotalMinutes = GameManager.Instance.GetCurrentTotalMinutesInDay();
        }

        Debug.Log("Player started resting on bed.");
    }

    void HandleGameTimeChanged(int hour, int minute)
    {
        if (!isResting)
            return;

        if (EnergyManager.Instance == null)
            return;

        if (EnergyManager.Instance.IsEnergyFull())
            return;

        if (GameManager.Instance == null)
            return;

        int currentTotalMinutes = GameManager.Instance.GetCurrentTotalMinutesInDay();
        int passedMinutes = currentTotalMinutes - lastRecoverTotalMinutes;

        if (passedMinutes < 0)
        {
            passedMinutes += 24 * 60;
        }

        if (passedMinutes >= recoverIntervalGameMinutes)
        {
            EnergyManager.Instance.RestoreOneEnergy();
            lastRecoverTotalMinutes = currentTotalMinutes;

            Debug.Log("Bed rest recovered 1 energy.");
        }
    }

    public void GetUpFromBed()
    {
        if (!isResting)
            return;

        isResting = false;
        isSleeping = false;

        if (restPanel != null)
            restPanel.SetActive(false);

        EnablePlayerControl();

        Debug.Log("Player got up from bed.");
    }

    void HideSleepChoicePanel()
    {
        if (sleepChoicePanel != null)
            sleepChoicePanel.SetActive(false);
    }

    void DisablePlayerControl()
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        if (playerTileInteractorScript != null)
            playerTileInteractorScript.enabled = false;
    }

    void EnablePlayerControl()
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        if (playerTileInteractorScript != null)
            playerTileInteractorScript.enabled = true;
    }

    public bool IsResting()
    {
        return isResting;
    }

    public bool IsSleeping()
    {
        return isSleeping;
    }
}