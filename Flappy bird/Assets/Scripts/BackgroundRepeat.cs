
using UnityEngine;

public class Backgroundmove : MonoBehaviour
{
    private float spriteWidth;

    void Start()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        spriteWidth = sprite.bounds.size.x;
    }

    void Update()
    {
        if (transform.position.x < -spriteWidth)
        {
            ResetPosition();
        }
    }

    void ResetPosition()
    {
        transform.Translate(new Vector2(2 * spriteWidth, 0f));
    }
}
