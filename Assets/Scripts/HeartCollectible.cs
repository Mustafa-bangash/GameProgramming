using UnityEngine;

public class HeartCollectible : MonoBehaviour
{
    public int healAmount = 20;
    public float respawnTime = 5f;

    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Get health script
            Health playerHealth = other.GetComponent<Health>();

            if (playerHealth != null)
            {
                // Increase health
                playerHealth.health += healAmount;

                if (playerHealth.health > 100)
                    playerHealth.health = 100;

                playerHealth.healthBar.value = playerHealth.health;
                playerHealth.UpdateColor();

                // Increase heart count
                HeartCounter.instance.AddHeart();

                // Hide heart
                spriteRenderer.enabled = false;
                circleCollider.enabled = false;

                // Respawn after time
                StartCoroutine(Respawn());
            }
        }
    }

    System.Collections.IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        spriteRenderer.enabled = true;
        circleCollider.enabled = true;
    }
}