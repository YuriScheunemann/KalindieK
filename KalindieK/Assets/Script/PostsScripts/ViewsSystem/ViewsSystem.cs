using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ViewSave
{
    public List<TextMeshProUGUI> viewsList = new List<TextMeshProUGUI>();   
    public List<float> viewsCapIndex = new List<float>();
   
    public TextMeshProUGUI likesTxt;
    public TextMeshProUGUI dislikesTxt;
    public ViewSave(List<TextMeshProUGUI> viewsList, List<float> viewsCapIndex)
    {
        this.viewsList = viewsList;       
        this.viewsCapIndex = viewsCapIndex;
    }
    public List<TextMeshProUGUI> ViewsList { get => viewsList; }   
    public List<float> ViewsCapIndex { get => viewsCapIndex; }   
}
public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    private TextMeshProUGUI viewsText;

    [Header("Values")]
    public float views;
    public float viewsCap;
    float initialViewsCap = 40f;
    private float viewPertick;

    private bool isCoroutineRunning = false;
    public List<TextMeshProUGUI> viewsList = new List<TextMeshProUGUI>();
    public List<float> viewsCapIndex = new List<float>();

    private void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
        GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
    }
    public void ResetAndStartViews(float novoCap)
    {
        /* GameObject txtObject = GameObject.FindGameObjectWithTag("ViewsTxt");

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
         }*/
        viewsText = viewsList[viewsList.Count-1];
        viewsCap += novoCap + initialViewsCap;
        views = 0;
        UpdateUi();
      
        StartCoroutine(ViewsPerSecondRoutine());
        print("Views resetados e coroutine iniciada!");
        initialViewsCap = 0;
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        isCoroutineRunning = true;
        while (views < viewsCap)
        {             
            viewPertick = viewsCap / 10f;

            views = Mathf.MoveTowards(views, viewsCap, viewPertick * Time.deltaTime);

            if (views > viewsCap) views = viewsCap;

            UpdateUi();
            yield return null;           
        }
       isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
    void SaveGameViews()
    {
        ViewSave viewSave = new ViewSave(viewsList, viewsCapIndex);
        string json = JsonUtility.ToJson(viewSave);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        ViewSave viewSave = JsonUtility.FromJson<ViewSave>(json);
        viewsList = viewSave.ViewsList;
        viewsCapIndex = viewSave.ViewsCapIndex;      
    }
}