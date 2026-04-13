using System.Collections;
using TMPro;
using UnityEngine;

public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    public TextMeshProUGUI viewsText;

    [Header("Values")]
    public float views;
    public float viewsCap;
    public float viewPertick = 1;
    public float viewPerSecond = 0.02f; 

    private bool isCoroutineRunning = false;

    public void ResetAndStartViews(float novoCap)
    {
        viewsCap = novoCap;
        views = 0;
        UpdateUi();

        if (isCoroutineRunning)
        {
            StopAllCoroutines();
        }

        StartCoroutine(ViewsPerSecondRoutine());
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        isCoroutineRunning = true;

        while (views < viewsCap)
        {
            views += viewPertick;

            if (views > viewsCap) views = viewsCap;

            UpdateUi();

            yield return new WaitForSeconds(viewPerSecond);
        }

        isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
}