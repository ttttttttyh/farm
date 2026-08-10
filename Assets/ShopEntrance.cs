using UnityEngine;

public class ShopEntrance : MonoBehaviour
{
    public Transform playerTransform;
    public Camera mainCamera;

    public Transform interiorSpawnPoint;

    public float interactDistance = 2f;

    [Header("UI Controller")]
    public ShopDialogueUIController shopUIController;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryEnterShop();
        }
    }

    void TryEnterShop()
    {
        float distance = Vector2.Distance(
            playerTransform.position,
            transform.position
        );

        if (distance > interactDistance)
            return;

        Debug.Log("Enter Shop");

        // 进入室内前，先把所有商店/对话框 UI 关闭
        if (shopUIController != null)
            shopUIController.CloseAll();

        // 只传送，不自动开商店
        if (playerTransform != null && interiorSpawnPoint != null)
            playerTransform.position = interiorSpawnPoint.position;
    }
}