using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Fade : MonoBehaviour
{
    public Image fadeImage;

    public IEnumerator FadeIn()
    {
        Color c = fadeImage.color;

        for (float i = 1; i >= 0; i -= Time.deltaTime)
        {
            c.a = i;
            fadeImage.color = c;
            yield return null;
        }
    }

    public IEnumerator FadeOut()
    {
        Color c = fadeImage.color;

        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            c.a = i;
            fadeImage.color = c;
            yield return null;
        }
    }
}
