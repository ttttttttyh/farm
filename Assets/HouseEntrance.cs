using UnityEngine;

public class HouseEntrance : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;
    public Camera mainCamera;
    public Transform indoorSpawnPoint;

    [Header("Interaction")]
    public float interactDistance = 3f;

    [Header("Door Toggle")]
    public Collider2D houseDoorCollider;
    public Collider2D houseExitCollider;

    private void Start()
    {
        // 如果没有手动绑定主摄像机，就自动获取
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // 如果没有手动绑定门碰撞体，就自动获取当前物体上的 Collider2D
        if (houseDoorCollider == null)
        {
            houseDoorCollider = GetComponent<Collider2D>();
        }

        // 游戏开始时，外部门应该可以点击
        if (houseDoorCollider != null)
        {
            houseDoorCollider.enabled = true;
        }

        // 游戏开始时，室内出口可以先关闭，进屋后再开启
        if (houseExitCollider != null)
        {
            houseExitCollider.enabled = false;
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryEnterHouse();
        }
    }

    private void TryEnterHouse()
    {
        if (playerTransform == null)
        {
            Debug.LogWarning("HouseEntrance: Player Transform is missing.");
            return;
        }

        if (mainCamera == null)
        {
            Debug.LogWarning("HouseEntrance: Main Camera is missing.");
            return;
        }

        if (indoorSpawnPoint == null)
        {
            Debug.LogWarning("HouseEntrance: Indoor Spawn Point is missing.");
            return;
        }

        if (houseDoorCollider == null)
        {
            Debug.LogWarning("HouseEntrance: House Door Collider is missing.");
            return;
        }

        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPos);

        bool clickedDoor = false;

        foreach (Collider2D hit in hits)
        {
            if (hit == houseDoorCollider || hit.gameObject == gameObject)
            {
                clickedDoor = true;
                break;
            }
        }

        if (!clickedDoor)
        {
            Debug.Log("Did not click house door.");
            return;
        }

        float distance = Vector2.Distance(playerTransform.position, transform.position);

        if (distance > interactDistance)
        {
            Debug.Log("Too far from house door. Distance = " + distance);
            return;
        }

        EnterHouse();
    }

    private void EnterHouse()
    {
        Debug.Log("Enter house.");

        playerTransform.position = indoorSpawnPoint.position;

        // 进屋后关闭外部门，避免人在室内时误触外部门
        if (houseDoorCollider != null)
        {
            houseDoorCollider.enabled = false;
        }

        // 进屋后开启室内出口
        if (houseExitCollider != null)
        {
            houseExitCollider.enabled = true;
        }
    }
}