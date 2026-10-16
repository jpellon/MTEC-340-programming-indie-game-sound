using UnityEngine;

public class Scroll : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed = 2.5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.left * speed;

        
    }

   
    void Update()
    {
        if(GameManager.Instance.isGameOver)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
