using System.Collections;
using TMPro;
using UnityEngine;

public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    private TextMeshProUGUI viewsText;

    [Header("Values")]
    public float views;
    public float viewsCap;
    float initialViewsCap = 237f;
    public float viewPertick = 1;
    private bool isCoroutineRunning = false;
    public void ResetAndStartViews(float novoCap)
    {
        GameObject txtObject = GameObject.FindGameObjectWithTag("ViewsTxt");        
        if (txtObject != null)
        {
            viewsText = txtObject.GetComponent<TextMeshProUGUI>();
            txtObject.tag = "Untagged";
        }
        else
        {
            viewsText = GetComponentInChildren<TextMeshProUGUI>();
        }

        if (viewsText == null)
        {
            Debug.LogError("TextMeshProUGUI não encontrado!");
        }
        viewsCap += novoCap + initialViewsCap;
        views = 0;
        UpdateUi();

        /*if (isCoroutineRunning)
        {
            StopAllCoroutines();
        }*/

        StartCoroutine(ViewsPerSecondRoutine());
        print("Views resetados e coroutine iniciada!");
        initialViewsCap = 0;
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        isCoroutineRunning = true;
        while (views < viewsCap)
        {
            //views += viewPertick;
            viewPertick = viewsCap / 10f;

            views = Mathf.MoveTowards(views, viewsCap, viewPertick * Time.deltaTime);

            if (views > viewsCap) views = viewsCap;

            UpdateUi();
            yield return null;
            // yield return new WaitForSeconds(viewPerSecond);
        }
       isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
}