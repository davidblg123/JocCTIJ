using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float jumpForce = 6;
    [SerializeField] private float doubleJumpForce = 6f;
    private bool canDoubleJump;
    private float playerHalfHeight;
    void Start()
    {
        playerHalfHeight = spriteRenderer.bounds.extents.y;
    }
    void Update()
    {
        Debug.DrawRay(transform.position, Vector2.down * (playerHalfHeight + 0.1f), Color.red);

        if (Input.GetButtonDown("Jump" ) && GetIsGrounded())
        {
            Jump(jumpForce);
        }
        else if (Input.GetButtonDown("Jump" ) && !GetIsGrounded() && canDoubleJump)
        {
            rigidBody.linearVelocity = Vector2.zero;
            rigidBody.angularVelocity = 0;
            Jump(doubleJumpForce);
            animator.SetTrigger("DoubleJump");
            canDoubleJump = false;
        }
        animator.SetBool("Grounded", GetIsGrounded());
        animator.SetFloat("VelocityY", rigidBody.linearVelocity.y);
    }
    private void onCollisionEnter2D(Collision2D other)
    {
        GetIsGrounded();
    }
    private bool GetIsGrounded()
    {
        bool hit = Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground"));
        if (hit)
        {
            canDoubleJump = true;
        }
        return hit;
    }

    private void Jump(float force)
    {
        rigidBody.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        animator.SetTrigger("Jump");
    }
}
