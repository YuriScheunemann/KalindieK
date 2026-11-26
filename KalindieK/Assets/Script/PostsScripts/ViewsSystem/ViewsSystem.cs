using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ViewSave
{
    //  public List<string> viewsListValuestxt = new List<string>();
    public float viewsCapIndex;
    public List<bool> viewsActivedList = new List<bool>();
    public float initialViewsCap;
    public List<bool> isAddedToList = new List<bool>();
    public List<int> viewsCaptureQuantity = new List<int>();
    public bool newGameViews = true;
    public ViewSave(/*List<string> viewsListValuestxt,*/float viewsCapIndex, float initialViewsCap, List<bool> viewsActivedList, List<bool> isAddedToList, List<int> viewsCaptureQuantity, bool newGameViews)
    {
        //this.viewsListValuestxt = viewsListValuestxt;
        this.viewsCapIndex = viewsCapIndex;
        this.initialViewsCap = initialViewsCap;
        this.viewsActivedList = viewsActivedList;
        this.isAddedToList = isAddedToList;
        this.viewsCaptureQuantity = viewsCaptureQuantity;
        this.newGameViews = newGameViews;
    }
    //public List<string> ViewsListValuestxt { get => viewsListValuestxt; }
    public float ViewsCapIndex { get => viewsCapIndex; }
    public float InitialViewsCap { get => initialViewsCap; }
    public List<bool> ViewsActivedList { get => viewsActivedList; }
    public List<bool> ViewsIsAddedToList { get => isAddedToList; }
    public List<int> ViewsCaptureQuantity { get => viewsCaptureQuantity; }
    public bool NewGameViews { get => newGameViews; }
}
public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    private TextMeshProUGUI viewsText;
    [SerializeField] private PostIndexList postIndexList;
    [Header("Values")]
    public float views;
    public float viewsCap;
    float initialViewsCap = 40f;
    private float viewPertick;
    // private bool isCoroutineRunning = false;
    public List<TextMeshProUGUI> viewsList = new List<TextMeshProUGUI>();
    //  public List<string> viewsListValuestxt = new List<string>();
    private float viewsCapIndex;
    public List<bool> viewsActivedList = new List<bool>();
    public List<bool> isAddedToList = new List<bool>();
    public List<GameObject> gameObjectToActivate = new List<GameObject>();
    public List<int> viewsCaptureQuantity = new List<int>();
    public List<ViewsIdentificator> viewsIdentificators = new List<ViewsIdentificator>();
    private bool firstAfterLoad = true;
    // fazer lista de int para cada viewidentificator e fazer um for do tamanho da lista para adicionar a lista o viewsidentificator para depois fazer outro for para adicionar os gameobjects a lista de gameobjects e depois fazer outro for para adicionar os gameobjects a lista de gameobjects do viewsystem
    private bool isActived = false;
    [SerializeField] bool newGame = true;
    [SerializeField] private PostsMoneyScriptableObjects activeConfig;
    void Start()
    {
        if (activeConfig.newGameViews)
        {
            File.Delete(Application.persistentDataPath + "/post.json");
        }
    }
    public void activeViews()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
        LoadGameViews();
        print(gameObjectToActivate.Count + " game objects to activate");
    }
    public void ResetAndStartViews()
    {
        /* yield return new WaitForSeconds(0.001f);
         bool newGameViews = activeConfig.newGameViews;
         bool firstAfterLoadIE = firstAfterLoad;*/

        viewsText = viewsList[viewsList.Count - 1];
        isActived = true;
        viewsActivedList.Add(isActived);
        if (Configuration.newGameViews)
        {
            viewsCap = 0;
            firstAfterLoad = false;
            //  firstAfterLoad = firstAfterLoadIE;
            Configuration.newGameViews = false;
            //activeConfig.newGameViews = newGameViews;
        }
       if (firstAfterLoad && !Configuration.newGameViews)
        {
            viewsCap = 90 + 50 * GameController.Instance.postCount;
            firstAfterLoad = false;
            //  firstAfterLoad = firstAfterLoadIE;
        }
        else if (!firstAfterLoad)
        {
            viewsCap = 90 + 50 * GameController.Instance.postCount;
        }
        activeConfig.newGameViews = false;
        viewsCapIndex = viewsCap;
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
        SaveGameViews();
        //isCoroutineRunning = false;
    }

    void UpdateUi()
    {
        if (viewsText != null)
            viewsText.text = $"Views: {views.ToString("F0")}";
    }
    void SaveGameViews()
    {
        ViewSave viewSave = new ViewSave(viewsCapIndex, initialViewsCap, viewsActivedList, isAddedToList, viewsCaptureQuantity, activeConfig.newGameViews);
        string json = JsonUtility.ToJson(viewSave);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ViewSave viewSave = JsonUtility.FromJson<ViewSave>(json);
        viewsCapIndex = viewSave.ViewsCapIndex;
        isAddedToList = viewSave.isAddedToList;
        viewsActivedList = viewSave.ViewsActivedList;
        initialViewsCap = viewSave.InitialViewsCap;
        firstAfterLoad = true;
        activeConfig.newGameViews = viewSave.NewGameViews;

        /* for (int i = 0; i < viewsActivedList.Count; i++) //     GameController.Instance.postCount
         {
             gameObjectToActivate[i].SetActive(isAddedToList[i]);
             viewsIdentificators[i].AddTextToValue();
             if (i == viewsActivedList.Count)
             {
                 gameObjectToActivate[i].SetActive(false);               
             }
         }     */
        /*  for (int i = 0; i < viewsList.Count; i++)
          {
              if (viewsList[i] != null)
              {
                  viewsList[i].text = $"Views: {viewsCapIndex.ToString("F0")}";               
              }

          }*/

    }
    public void AtualizateViewString()
    {
        for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            if (GameController.Instance.postCount <= viewsList.Count) 
            { 
            int viewCap = 90 + 50 * i;
            if (viewsList != null)
            {
                viewsList[i].text = $"Views: {viewCap.ToString("F0")}";
            }
        }
        }
    }
}