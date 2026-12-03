using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayIntroController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image blackImage;

    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text locationText;

    [Header("Tempo")]
    [SerializeField] private float fadeSpeed = 2f;
    [SerializeField] private float showTime = 2f;

    void Start()
    {
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        canvasGroup.alpha = 1f;

        /*dayText.text = GameController.Instance.GetDay();
        timeText.text = GameController.Instance.GetTime();*/
        locationText.text = GameController.Instance.GetLocation();

        yield return new WaitForSeconds(showTime);

        yield return FadeCanvas(1f, 0f);

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        gameObject.SetActive(false);
    }

    IEnumerator FadeCanvas(float start, float end)
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * fadeSpeed;
            canvasGroup.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }

        canvasGroup.alpha = end;
    }
}