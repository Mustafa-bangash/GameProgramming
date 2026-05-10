using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeartCounter : MonoBehaviour
{
    public static HeartCounter instance;
    public TextMeshProUGUI heartCountText;
    private int heartCount = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddHeart()
    {
        heartCount++;
        heartCountText.text = "Hearts: " + heartCount;
    }
}