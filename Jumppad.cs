using UnityEngine;

public class Jumppad : MonoBehaviour
{
    public float bounceForce = 20f;

    public AudioClip jumpSfx;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Bounce(collision.GetComponent<PlayerMovement>());
        }
    }

    void Bounce(PlayerMovement playerMovement)
    {
        if (playerMovement == null)
            return;

        AudioManager.Instance.PlaySound(jumpSfx);
        playerMovement.Jump(bounceForce);

        if (animator != null)
        {
            animator.Play("Jumppad_Bounce", 0, 0f);
            Invoke(nameof(StopAnimation), 1f);
        }
    }

    void StopAnimation()
    {
        animator.Play("Jumppad_Idle");
    }
}
