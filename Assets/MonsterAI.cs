using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseRange = 8f;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private Vector2 movement;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
        SetRandomDirection();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SetRandomDirection();
            timer = Random.Range(1f, 3f);
        }

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist < chaseRange)
        {
            movement = ((Vector2)player.position - rb.position).normalized;
        }

        animator.SetFloat("speed", movement.magnitude);
        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void SetRandomDirection()
    {
        movement = new Vector2(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        ).normalized;
    }
    public AudioSource zombieAttack;

    void Attack()
    {
        zombieAttack.Play();
    }
}