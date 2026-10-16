
using UnityEngine;

public class Player : MonoBehaviour
{
    public float JumpForce = 350f;
    private Rigidbody2D playerRB;
    private bool IsDead;
    private Animator PlayerAnimator;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        PlayerAnimator = GetComponent<Animator>();
    }

   

void Update()
{
    if (Input.GetKeyDown(KeyCode.Space) && !GameManager.Instance.isGameOver)
    {
        playerRB.linearVelocity = Vector2.zero;
        playerRB.AddForce(Vector2.up * JumpForce);

        PlayerAnimator.SetTrigger("Alateo");
    }

}



    private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Ground"))
    {
        PlayerAnimator.SetTrigger("Muerte");
        GameManager.Instance.GameOver();
    
    }
}
}
