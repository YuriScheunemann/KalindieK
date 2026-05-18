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
    public float viewPerSecond = 0.02f;
    private bool isCoroutineRunning = false;
   //   public GameObject player { get; private set; }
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
        //isCoroutineRunning = true;
        while (views < viewsCap)
        {
            views += viewPertick;

            if (views > viewsCap) views = viewsCap;

            UpdateUi();
            
            yield return new WaitForSeconds(viewPerSecond);
        }
       //isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
}