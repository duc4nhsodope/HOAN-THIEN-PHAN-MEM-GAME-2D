using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private Animator animator;
    private float moveInput;
    private bool isGrounded;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        CheckGround();
        GetInput();
        HandleJump();
        FlipSprite();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        Move();
    }

    void GetInput()
    {
        moveInput = 0f;

        if(Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        moveInput = -1f;

        if(Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        moveInput = 1f;
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocityY);

    }

    void FlipSprite()
    {
        if (moveInput > 0)
            transform.localScale = new Vector3(-7, 7, 1);
        else if(moveInput < 0)
            transform.localScale = new Vector3(7, 7, 1);
    }

    void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump(jumpForce);
        }
    }

    public void Jump(float force)
    {
        if (rb == null)
            return;

        rb.linearVelocityY = force;
        AudioManager.Instance.PlaySound(jumpSound);
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void UpdateAnimation()
    {
        if (!isGrounded)
        {
            if(rb.linearVelocityY > 0)
                animator.Play("Player_Jump");
            else
                animator.Play("Player_Fall");
        }
        else if(moveInput != 0)
        {
            animator.Play("Player_Run");
        }
        else
        {
            animator.Play("Player_Idle");
        }
    }
}
