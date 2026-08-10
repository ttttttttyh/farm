using UnityEngine;
using UnityEngine.UI;

public class ToolManager : MonoBehaviour
{
    public enum ToolType
    {
        None = 0,
        Hoe = 1,
        Pickaxe = 2,
        Axe = 3,
        WateringCan = 4,
        Sickle = 5
    }

    public GameObject[] slotButtons;

    public int currentToolIndex = 0;

    public Texture2D[] cursorTextures;
    public Vector2[] cursorHotspots;

    public ToolType CurrentTool => (ToolType)currentToolIndex;

    void Start()
    {
        currentToolIndex = 0;
        UpdateUIHighlights();
        SetCursor(0);
    }

    public void SelectTool(int toolIndex)
    {
        if (currentToolIndex == toolIndex)
        {
            ClearTool();
            return;
        }

        if (CursorManager.Instance != null)
            CursorManager.Instance.ClearCursor();

        currentToolIndex = toolIndex;

        SetCursor(toolIndex);
        UpdateUIHighlights();

        Debug.Log("Using tool: " + CurrentTool);
    }

    public void ClearTool()
    {
        currentToolIndex = 0;

        SetCursor(0);
        UpdateUIHighlights();

        Debug.Log("Tool cleared");
    }

    private void UpdateUIHighlights()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            Image img = slotButtons[i].GetComponent<Image>();

            if (i + 1 == currentToolIndex)
                img.color = Color.white;
            else
                img.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        }
    }

    private void SetCursor(int toolIndex)
    {
        if (toolIndex == 0)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            return;
        }

        int idx = toolIndex - 1;

        if (idx >= 0 && idx < cursorTextures.Length && cursorTextures[idx] != null)
        {
            Vector2 hotspot = new Vector2(cursorTextures[idx].width / 2f, cursorTextures[idx].height / 2f);

            if (idx < cursorHotspots.Length)
                hotspot = cursorHotspots[idx];

            Cursor.SetCursor(cursorTextures[idx], hotspot, CursorMode.Auto);
        }
    }
}