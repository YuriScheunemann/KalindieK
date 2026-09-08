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
    public List<bool> viewsActivedList = new List<bool>();
    public float initialViewsCap;
    public ViewSave(List<TextMeshProUGUI> viewsList, List<float> viewsCapIndex, float initialViewsCap, List<bool> viewsActivedList)
    {
        this.viewsList = viewsList;       
        this.viewsCapIndex = viewsCapIndex;        
        this.initialViewsCap = initialViewsCap;
        this.viewsActivedList = viewsActivedList;
    }
    public List<TextMeshProUGUI> ViewsList { get => viewsList; }   
    public List<float> ViewsCapIndex { get => viewsCapIndex; }  
    public float InitialViewsCap { get => initialViewsCap; }
    public List<bool> ViewsActivedList { get => viewsActivedList; }
   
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
    public List<bool> viewsActivedList = new List<bool>();
    private bool isActived = false;
    private void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
        GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
    }
    public IEnumerator ResetAndStartViews(float novoCap)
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
        yield return new WaitForSeconds(0.001f);      
        viewsText = viewsList[viewsList.Count-1];
        isActived = true;
        viewsActivedList.Add(isActived);
        viewsCap += novoCap + initialViewsCap;
        viewsCapIndex.Add(viewsCap);
        views = 0;
        UpdateUi();
      
        StartCoroutine(ViewsPerSecondRoutine());
        print("Views resetados e coroutine iniciada!");
        initialViewsCap = 0;
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        //isCoroutineRunning = true;
        while (views < viewsCap)
        {             
            viewPertick = viewsCap / 10f;

            views = Mathf.MoveTowards(views, viewsCap, viewPertick * Time.deltaTime);

            if (views > viewsCap) views = viewsCap;

            UpdateUi();
            yield return null;           
        }
       //isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
    void SaveGameViews()
    {
        ViewSave viewSave = new ViewSave(viewsList, viewsCapIndex, initialViewsCap, viewsActivedList);
        string json = JsonUtility.ToJson(viewSave);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ViewSave viewSave = JsonUtility.FromJson<ViewSave>(json);
        viewsList = viewSave.ViewsList;
        viewsCapIndex = viewSave.ViewsCapIndex;  
        for (int i = 0; i < viewsList.Count; i++)
        {
            if (viewsList[i] != null)
            {
                viewsList[i].text = $"Views: {viewsCapIndex[i].ToString("F0")}";
            }
               
        }       
    }
}