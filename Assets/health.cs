using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public int health = 100;
    public Slider healthBar;
    public GameObject gameOverPanel;

    public Image fillImage; // THIS is the color part of slider

    void Start()
    {
        healthBar.maxValue = 100;
        healthBar.value = health;

        gameOverPanel.SetActive(false);

        UpdateColor();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Monster"))
        {
            TakeDamage(10);
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;

        if (health < 0)
            health = 0;

        healthBar.value = health;

        UpdateColor();

        if (health == 0)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    void UpdateColor()
    {
        float percent = (float)health / 100f;

        if (percent > 0.6f)
        {
            fillImage.color = Color.green;
        }
        else if (percent > 0.3f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
            StopAllCoroutines();
            StartCoroutine(Blink());
        }
    }

    System.Collections.IEnumerator Blink()
    {
        while (health > 0 && health <= 30)
        {
            fillImage.enabled = false;
            yield return new WaitForSeconds(0.3f);
            fillImage.enabled = true;
            yield return new WaitForSeconds(0.3f);
        }
    }
    public AudioSource zombieAttack;


}