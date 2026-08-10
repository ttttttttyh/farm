using UnityEngine;

public class PlayerPlant : MonoBehaviour
{
    public static PlayerPlant Instance;

    public SeedData selectedSeed;

    void Awake()
    {
        Instance = this;
    }

    public SeedData GetSelectedSeed()
    {
        return selectedSeed;
    }

    public void SetSeed(SeedData seed)
    {
        selectedSeed = seed;
    }
}