using UnityEngine;

[CreateAssetMenu(fileName = "CropData", menuName = "Crop/CropData")]
public class CropData : ScriptableObject
{
    [Header("Basic")]
    public string cropName;
    public Sprite icon;

    [Header("Economy")]
    public int sellPrice;

    [Header("Food")]
    public int energyRestore;

    [Header("Cursor")]
    public Texture2D cursorTexture;
    public Vector2 cursorHotspot = Vector2.zero;
}