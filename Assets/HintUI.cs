using System.Collections;
using TMPro;
using UnityEngine;

public class HintUI : MonoBehaviour
{
    public static HintUI Instance;

    public GameObject panel;
    public TextMeshProUGUI hintText;

    private Coroutine hideCoroutine;

    void Awake()
    {
        Instance = this;

        if (panel != null)
            panel.SetActive(false);
    }

    public void ShowHint(string message, float duration = 2f)
    {
        if (panel == null || hintText == null)
        {
            Debug.LogWarning("HintUI references not assigned!");
            return;
        }

        hintText.text = message;
        panel.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideAfterDelay(duration));
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (panel != null)
            panel.SetActive(false);

        hideCoroutine = null;
    }
}