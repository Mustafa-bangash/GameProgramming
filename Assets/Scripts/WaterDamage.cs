using UnityEngine;

public class WaterDamage : MonoBehaviour
{
    public int damagePerSecond = 10;
    private Health playerHealth;
    private bool isInWater = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("WaterTag"))
        {
            isInWater = true;
            StartCoroutine(TakeDamageOverTime());
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("WaterTag"))
        {
            isInWater = false;
            StopAllCoroutines();
        }
    }

    System.Collections.IEnumerator TakeDamageOverTime()
    {
        playerHealth = GetComponent<Health>();

        while (isInWater && playerHealth.health > 0)
        {
            playerHealth.health -= damagePerSecond;

            if (playerHealth.health < 0)
                playerHealth.health = 0;

            playerHealth.healthBar.value = playerHealth.health;
            playerHealth.UpdateColor();

            if (playerHealth.health == 0)
            {
                playerHealth.gameOverPanel.SetActive(true);
                Time.timeScale = 0;
                yield break;
            }

            yield return new WaitForSeconds(1f);
        }
    }
}