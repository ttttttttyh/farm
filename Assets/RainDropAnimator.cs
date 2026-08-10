using UnityEngine;

public class RainDropAnimator : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite[] frames;
    public float frameInterval = 0.08f;

    private int currentFrame = 0;
    private float timer = 0f;

    void Start()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null && frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[0];
        }
    }

    void Update()
    {
        if (spriteRenderer == null || frames == null || frames.Length == 0)
            return;

        timer += Time.deltaTime;

        if (timer >= frameInterval)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % frames.Length;
            spriteRenderer.sprite = frames[currentFrame];
        }
    }
}