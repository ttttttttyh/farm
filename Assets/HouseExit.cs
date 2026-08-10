using UnityEngine;

public class HouseExit : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;
    public Camera mainCamera;
    public Transform outdoorSpawnPoint;

    [Header("Interaction")]
    public float interactDistance = 3f;

    [Header("Door Toggle")]
    public Collider2D houseDoorCollider;
    public Collider2D houseExitCollider;

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (houseExitCollider == null)
        {
            houseExitCollider = GetComponent<Collider2D>();
        }

        // 游戏开始时，玩家一般在室外，所以室内出口先关闭
        if (houseExitCollider != null)
        {
            houseExitCollider.enabled = false;
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryExitHouse();
        }
    }

    private void TryExitHouse()
    {
        if (playerTransform == null)
        {
            Debug.LogWarning("HouseExit: Player Transform is missing.");
            return;
        }

        if (mainCamera == null)
        {
            Debug.LogWarning("HouseExit: Main Camera is missing.");
            return;
        }

        if (outdoorSpawnPoint == null)
        {
            Debug.LogWarning("HouseExit: Outdoor Spawn Point is missing.");
            return;
        }

        if (houseExitCollider == null)
        {
            Debug.LogWarning("HouseExit: House Exit Collider is missing.");
            return;
        }

        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPos);

        bool clickedExit = false;

        foreach (Collider2D hit in hits)
        {
            if (hit == houseExitCollider || hit.gameObject == gameObject)
            {
                clickedExit = true;
                break;
            }
        }

        if (!clickedExit)
        {
            Debug.Log("Did not click house exit.");
            return;
        }

        float distance = Vector2.Distance(playerTransform.position, transform.position);

        if (distance > interactDistance)
        {
            Debug.Log("Too far from house exit. Distance = " + distance);
            return;
        }

        ExitHouse();
    }

    private void ExitHouse()
    {
        Debug.Log("Exit house.");

        playerTransform.position = outdoorSpawnPoint.position;

        // 出屋后重新开启室外门
        if (houseDoorCollider != null)
        {
            houseDoorCollider.enabled = true;
        }

        // 出屋后关闭室内出口
        if (houseExitCollider != null)
        {
            houseExitCollider.enabled = false;
        }
    }
}