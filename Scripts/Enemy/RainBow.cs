using UnityEngine;

public class RainbowSprite : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float speed = 1f;

    private float hue;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        hue += speed * Time.deltaTime;
        hue %= 1f;

        spriteRenderer.color = Color.HSVToRGB(
            hue,
            1f,
            1f
        );
    }
}