using UnityEngine;
using UnityEngine.UI;

public class MonsterHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public GameObject fruitPrefab;
    public Slider healthSlider;

    Image sliderFillImage;

    MonsterRespawn respawner;

    void Start()
    {
        currentHealth = maxHealth;

        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        sliderFillImage = healthSlider.fillRect.GetComponent<Image>();

        respawner = FindObjectOfType<MonsterRespawn>();

        UpdateColor();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        healthSlider.value = currentHealth;

        UpdateColor();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateColor()
    {
        float hpPercent = (float)currentHealth / maxHealth;

        if (hpPercent <= 0.3f)
        {
            sliderFillImage.color = Color.red;
        }
        else if (hpPercent <= 0.5f)
        {
            sliderFillImage.color = Color.yellow;
        }
        else
        {
            sliderFillImage.color = Color.green;
        }
    }

    void Die()
    {
        Instantiate(fruitPrefab, transform.position, Quaternion.identity);

        if (respawner != null)
        {
            respawner.RespawnMonster();
        }

        Destroy(gameObject);
    }
}