using UnityEngine;
using System.Collections.Generic;

public class SeedShopUI : MonoBehaviour
{
    public GameObject shopPanel;
    public GameObject dialoguePanel;

    public Transform content;
    public GameObject seedItemPrefab;

    public List<SeedData> seedList;

    // 不要在 Start 里再去关闭 shopPanel
    // 初始关闭应该由 ShopDialogueUIController.CloseAll() 统一负责

    public void OpenShop()
    {
        Debug.Log("OpenShop CALLED");

        if (shopPanel != null)
            shopPanel.SetActive(true);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        InitShop();
    }

    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);
    }

    void InitShop()
    {
        if (content == null || seedItemPrefab == null)
        {
            Debug.LogWarning("SeedShopUI: content or seedItemPrefab missing");
            return;
        }

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (var seed in seedList)
        {
            GameObject item = Instantiate(seedItemPrefab, content);
            item.GetComponent<SeedItemUI>().Init(seed);
        }

        Debug.Log("Shop items initialized: " + seedList.Count);
    }
}