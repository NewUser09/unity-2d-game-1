using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    public Transform groundCheck;
    public Vector2 boxSize;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");

        if (move > 0)
        {
            sr.flipX = false;
        }
        else if (move < 0)
        {
            sr.flipX = true;
        }

        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
        anim.SetFloat("Speed", Mathf.Abs(move));

        isGrounded = Physics2D.OverlapBox(groundCheck.position, boxSize, 0, groundLayer);
        
        //cek jump/fall
        if (!isGrounded)
        {
            if (rb.linearVelocity.y > 0)
            {
                anim.SetBool("IsJumping", true);
                anim.SetBool("IsFalling", false);
            }
            else if (rb.linearVelocity.y < 0)
            {
                anim.SetBool("IsJumping", false);
                anim.SetBool("IsFalling", true);
            }
        }
        else
        {
            anim.SetBool("IsJumping", false);
            anim.SetBool("IsFalling", false);
        }
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GameManager.instance.PlayJumpSound();
        }
    }

    void OnDrawGizmosSelected()
    {
    Gizmos.color = Color.red;
    Gizmos.DrawWireCube(groundCheck.position, boxSize);
    }
}