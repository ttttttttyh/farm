using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("References")]
    public GameObject dialoguePanel;
    public Transform player;

    [Header("Settings")]
    public float interactRange = 2f;

    private void OnMouseDown()
    {
        if (player == null)
        {
            Debug.LogWarning("NPCInteraction: player not assigned!");
            return;
        }

        if (dialoguePanel == null)
        {
            Debug.LogWarning("NPCInteraction: dialoguePanel not assigned!");
            return;
        }

        float dist = Vector2.Distance(player.position, transform.position);
        Debug.Log("Click NPC, distance = " + dist);

        if (dist <= interactRange)
        {
            Debug.Log("Open Dialogue");
            dialoguePanel.SetActive(true);
        }
        else
        {
            Debug.Log("Too far from NPC");
        }
    }
}