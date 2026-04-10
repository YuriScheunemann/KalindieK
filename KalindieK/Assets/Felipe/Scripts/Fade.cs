using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Fade : MonoBehaviour
{
   public Image fadeImage; // imagem preta na tela
    public float tempo = 1f;

    public IEnumerator FadeOut()
    {
        float t = 0;
        while (t < tempo)
        {
            t += Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, t / tempo);
            yield return null;
        }
    }

    public IEnumerator FadeIn()
    {
        float t = tempo;
        while (t > 0)
        {
            t -= Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, t / tempo);
            yield return null;
        }
    }
}