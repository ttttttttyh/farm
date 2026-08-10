using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class SeasonManager : MonoBehaviour
{
    [Header("References")]
    public Tilemap seasonalGroundTilemap;

    [Header("Season Tile Lists")]
    public List<TileBase> springTiles;
    public List<TileBase> summerTiles;
    public List<TileBase> autumnTiles;
    public List<TileBase> winterTiles;

    private int currentSeasonIndex = 0; // Track current season internally

    // Called by GameManager to switch seasons
    public void ChangeSeason(int seasonIndex)
    {
        if (seasonIndex < 0 || seasonIndex > 3) return;

        currentSeasonIndex = seasonIndex;
        List<TileBase> tiles = GetSeasonList(seasonIndex);
        SwitchSeason(tiles, GetSeasonName(seasonIndex));
    }

    // NEW: Public method for FarmManager to get a random tile for the CURRENT season
    public TileBase GetRandomTileForCurrentSeason()
    {
        List<TileBase> tiles = GetSeasonList(currentSeasonIndex);
        if (tiles == null || tiles.Count == 0) return null;
        return tiles[Random.Range(0, tiles.Count)];
    }

    // NEW: Public method to get current season index (optional but useful)
    public int GetCurrentSeasonIndex()
    {
        return currentSeasonIndex;
    }

    void SwitchSeason(List<TileBase> tiles, string seasonName)
    {
        if (seasonalGroundTilemap == null) return;
        if (tiles == null || tiles.Count == 0) return;

        BoundsInt bounds = seasonalGroundTilemap.cellBounds;

        foreach (var pos in bounds.allPositionsWithin)
        {
            // Only replace if a tile exists (don't overwrite empty space or crops on other layers)
            if (seasonalGroundTilemap.HasTile(pos))
            {
                TileBase newTile = tiles[Random.Range(0, tiles.Count)];
                seasonalGroundTilemap.SetTile(pos, newTile);
            }
        }
        Debug.Log("Switched to " + seasonName);
    }

    List<TileBase> GetSeasonList(int index)
    {
        switch (index)
        {
            case 0: return springTiles;
            case 1: return summerTiles;
            case 2: return autumnTiles;
            case 3: return winterTiles;
            default: return null;
        }
    }

    string GetSeasonName(int index)
    {
        string[] names = { "Spring", "Summer", "Autumn", "Winter" };
        return names[index];
    }
}
