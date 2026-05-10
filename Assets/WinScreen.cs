using UnityEngine;
using System.Collections;

public class WinScreen : MonoBehaviour
{
    public GameObject winPanel;
    public float animationSpeed = 2f;

    void Start()
    {
        winPanel.SetActive(false);
    }

    public void ShowWin()
    {
        winPanel.SetActive(true);
        StartCoroutine(AnimateWin());
    }

    IEnumerator AnimateWin()
    {
        Transform panel = winPanel.transform;

        panel.localScale = Vector3.zero;

        float t = 0;

        while (t < 1)
        {
            t += Time.unscaledDeltaTime * animationSpeed;
            panel.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            yield return null;
        }

        panel.localScale = Vector3.one;
    }
}