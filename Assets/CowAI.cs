using UnityEngine;

public class CowAI : MonoBehaviour
{
    public float runSpeed = 4f;
    public float detectionRange = 3f;
    public Transform enemy;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (enemy == null) return;

        float distance = Vector2.Distance(transform.position, enemy.position);

        if (distance < detectionRange)
        {
            // Run away from enemy
            Vector2 runDirection = (transform.position - enemy.position).normalized;
            rb.velocity = runDirection * runSpeed;
            // Flip sprite based on direction
            if (runDirection.x > 0)
                spriteRenderer.flipX = false;
            else
                spriteRenderer.flipX = true;
        }
        else
        {
            // Stop moving
           rb.velocity = Vector2.zero;
        }
    }
}