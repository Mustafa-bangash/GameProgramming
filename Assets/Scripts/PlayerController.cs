using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float jumpHeight = 0.4f;
    public float jumpDuration = 0.5f;

    public Transform visualObject;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private bool isJumping = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Get animator directly from visualObject child
        if (visualObject != null)
            animator = visualObject.GetComponent<Animator>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.magnitude > 1)
            movement = movement.normalized;

        if (animator != null)
        {
            animator.SetFloat("speed", movement.magnitude);

            if (movement != Vector2.zero)
            {
                animator.SetFloat("MoveX", movement.x);
                animator.SetFloat("MoveY", movement.y);
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            StartCoroutine(JumpCoroutine());
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    IEnumerator JumpCoroutine()
    {
        isJumping = true;

        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("Player"),
            LayerMask.NameToLayer("Enemy"),
            true
        );

        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;

            float heightOffset = Mathf.Sin(
                (elapsed / jumpDuration) * Mathf.PI
            ) * jumpHeight;

            if (visualObject != null)
                visualObject.localPosition = new Vector3(0f, heightOffset, 0f);

            yield return null;
        }

        if (visualObject != null)
            visualObject.localPosition = Vector3.zero;

        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("Player"),
            LayerMask.NameToLayer("Enemy"),
            false
        );

        isJumping = false;
    }
}