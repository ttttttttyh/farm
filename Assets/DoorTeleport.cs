using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    public Transform targetPosition;

    private void OnMouseDown()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null && targetPosition != null)
        {
            player.transform.position = targetPosition.position;
            Debug.Log("Exit shop");
        }
    }
}