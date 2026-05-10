using UnityEngine;

public class WaterSplash : MonoBehaviour
{
    public Transform visualObject;
    private bool isInWater = false;
    private Vector3 originalScale;

    void Start()
    {
        if (visualObject != null)
            originalScale = visualObject.localScale;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("WaterTag") && !isInWater)
        {
            isInWater = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("WaterTag"))
        {
            isInWater = false;
            if (visualObject != null)
                visualObject.localScale = originalScale;
        }
    }

    void Update()
    {
        if (isInWater && visualObject != null)
        {
            // Continuous bobbing effect
            float bob = Mathf.Sin(Time.time * 13f) * 0.08f;
            visualObject.localScale = originalScale + new Vector3(bob, bob, 0f);
        }
    }
}