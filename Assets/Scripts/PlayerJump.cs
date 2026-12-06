using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float jumpForce = 6;
    [SerializeField] private float doubleJumpForce = 6f;
    // Cat timp dupa un salt ignoram ground check-ul (ca raycast-ul sa nu mai atinga solul imediat dupa jump)
    [SerializeField] private float groundCheckDelayAfterJump = 0.15f;

    private bool canDoubleJump;
    private bool isGrounded;
    private bool wasGrounded = true;
    private float groundCheckTimer;
    private float playerHalfHeight;

    public bool IsGrounded => isGrounded;
    // Setat pe false de abilitati (ex. Root Slam) ca sa blocheze saritura
    public bool CanJump { get; set; } = true;

    void Start()
    {
        playerHalfHeight = spriteRenderer.bounds.extents.y;
    }

    void Update()
    {
        Debug.DrawRay(transform.position, Vector2.down * (playerHalfHeight + 0.1f), Color.red);

        // Ground check o singura data pe frame
        if (groundCheckTimer > 0f)
        {
            groundCheckTimer -= Time.deltaTime;
            isGrounded = false;
        }
        else
        {
            isGrounded = CheckGrounded();
        }

        if (isGrounded)
        {
            canDoubleJump = true;
        }

        // Aterizare: frame-ul trecut eram in aer, acum suntem pe sol.
        // Animatia Land porneste din Animator prin Grounded = true;
        // aici doar curatam trigger-ele ramase neconsumate.
        if (isGrounded && !wasGrounded)
        {
            animator.ResetTrigger("Jump");
            animator.ResetTrigger("DoubleJump");
        }

        if (CanJump && Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                ApplyJumpForce(jumpForce);
                animator.ResetTrigger("DoubleJump");
                animator.SetTrigger("Jump");
            }
            else if (canDoubleJump)
            {
                canDoubleJump = false;
                ApplyJumpForce(doubleJumpForce);
                animator.ResetTrigger("Jump");
                animator.SetTrigger("DoubleJump");
            }
        }

        animator.SetBool("Grounded", isGrounded);
        // Pe sol trimitem 0, ca micile oscilatii de viteza sa nu declanseze Fall
        animator.SetFloat("VelocityY", isGrounded ? 0f : rigidBody.linearVelocity.y);

        wasGrounded = isGrounded;
    }

    private bool CheckGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground"));
    }

    private void ApplyJumpForce(float force)
    {
        // Resetam viteza verticala ca fiecare salt sa aiba aceeasi inaltime
        rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 0f);
        rigidBody.angularVelocity = 0f;
        rigidBody.AddForce(Vector2.up * force, ForceMode2D.Impulse);

        isGrounded = false;
        groundCheckTimer = groundCheckDelayAfterJump;
    }
}
