using UnityEngine;

public class FruitCollect : MonoBehaviour
{
    public static int fruitCount = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            fruitCount++;
            Destroy(gameObject);
        }
    }
}