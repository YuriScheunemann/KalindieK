using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ViewTxt : MonoBehaviour
{
    [SerializeField] private List<NewViewSystem> _viewSystem;
    public List<NewViewSystem> ViewSystem { get => _viewSystem; set => _viewSystem = value; }

    [SerializeField] private ViewNumberConfig _viewNumberConfig;
    public int ViewsMax;
    public int ViewsPerSecond; 
    public int ViewsActually; 
    public bool IsCoroutineRunning;
    public TextMeshProUGUI viewsText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ViewsMax = _viewNumberConfig.ViewsMax;
        ViewsPerSecond = _viewNumberConfig.ViewsPerSecond;
        ViewsActually = _viewNumberConfig.ViewsActually;
        StartCoroutine(ViewsPerSecondRoutine());
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        IsCoroutineRunning = true;

        while (ViewsActually < ViewsMax)
        {
            ViewsActually += ViewsPerSecond;

            if (ViewsActually > ViewsMax)
                ViewsActually = ViewsMax;

            UpdateUi();

            yield return new WaitForSeconds(ViewsPerSecond);
        }

        IsCoroutineRunning = false;
    }
    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {ViewsActually.ToString("F0")}";
    }
}
