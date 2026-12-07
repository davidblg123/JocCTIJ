using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    private Vector2 movement;
    private Vector2 screenBounds;
    private float playerHalfWidth;
    private float xPosLastFrame;

    // Setat pe false de abilitati (ex. Root Slam) ca sa blocheze miscarea
    public bool CanMove { get; set; } = true;

    // 1 = se uita spre dreapta, -1 = spre stanga
    // (sprite-ul original se uita spre stanga, de aceea flipX = true inseamna dreapta)
    public int FacingDirection => spriteRenderer.flipX ? 1 : -1;

    void Start()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        playerHalfWidth = spriteRenderer.bounds.extents.x;
    }
    // Update is called once per frame
    void Update()
    {
        if (!CanMove)
        {
            animator.SetBool("isRunning", false);
            xPosLastFrame = transform.position.x;
            return;
        }

        HandleMovement();
        //ClampMovement();
        FlipCharacter();
    }

    private void FlipCharacter()
    {
        float input = Input.GetAxis("Horizontal");
        if (input > 0 && (transform.position.x > xPosLastFrame))
        {
            spriteRenderer.flipX = true;
        }
        else if (input < 0 && (transform.position.x < xPosLastFrame))
        {
            spriteRenderer.flipX = false;
        }

        xPosLastFrame = transform.position.x;
    }

    private void ClampMovement()
    {
        float clampedX = Mathf.Clamp(transform.position.x, -screenBounds.x + playerHalfWidth, screenBounds.x - playerHalfWidth);
        Vector2 pos = transform.position;
        pos.x = clampedX;
        transform.position = pos;
    }

    private void HandleMovement()
    {
        float input = Input.GetAxisRaw("Horizontal");
        movement.x = input * speed * Time.deltaTime;
        transform.Translate(movement);
        if(input != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }
}
