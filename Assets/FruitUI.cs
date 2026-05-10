using UnityEngine;
using TMPro;

public class FruitUI : MonoBehaviour
{
    TextMeshProUGUI fruitText;

    void Start()
    {
        fruitText = GetComponent<TextMeshProUGUI>();

        // safety check
        if (fruitText == null)
        {
            Debug.LogError("No TextMeshProUGUI found on this object!");
        }
    }

    void Update()
    {
        if (fruitText != null)
        {
            fruitText.text = "Fruits: " + FruitCollect.fruitCount;
        }
    }
}