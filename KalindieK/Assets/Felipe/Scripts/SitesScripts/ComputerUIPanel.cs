using UnityEngine;
using System.Collections;

public class ComputerPanelUI : MonoBehaviour
{
    public ComputerPanel panelType;

    [Header("Tutorial")]
    public CanvasGroup tutorialGroup;
    public float duration = 10f;
    public float fadeTime = 0.5f;

    private bool alreadyShown = false;

    public void Show()
    {
        gameObject.SetActive(true);

        if (!alreadyShown)
        {
            StartCoroutine(ShowTutorial());
            alreadyShown = true;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    IEnumerator ShowTutorial()
    {
        // 🔥 Fade IN
        yield return StartCoroutine(Fade(0, 1, fadeTime));

        // ⏱️ espera
        yield return new WaitForSeconds(duration);

        // 🔥 Fade OUT
        yield return StartCoroutine(Fade(1, 0, fadeTime));
    }

    IEnumerator Fade(float start, float end, float time)
    {
        float t = 0;

        tutorialGroup.blocksRaycasts = true;

        while (t < time)
        {
            t += Time.deltaTime;
            tutorialGroup.alpha = Mathf.Lerp(start, end, t / time);
            yield return null;
        }

        tutorialGroup.alpha = end;

        // desativa clique quando invisível
        if (end == 0)
            tutorialGroup.blocksRaycasts = false;
    }
}
