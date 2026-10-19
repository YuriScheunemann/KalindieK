using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ViewSave
{
  //  public List<string> viewsListValuestxt = new List<string>();
    public List<float> viewsCapIndex = new List<float>();
    public List<bool> viewsActivedList = new List<bool>();
    public float initialViewsCap;
    public List<bool> isAddedToList = new List<bool>();
    public List<int> viewsCaptureQuantity = new List<int>();
    public ViewSave(/*List<string> viewsListValuestxt,*/ List<float> viewsCapIndex, float initialViewsCap, List<bool> viewsActivedList, List<bool> isAddedToList, List<int> viewsCaptureQuantity)
    {
        //this.viewsListValuestxt = viewsListValuestxt;
        this.viewsCapIndex = viewsCapIndex;
        this.initialViewsCap = initialViewsCap;
        this.viewsActivedList = viewsActivedList;
        this.isAddedToList = isAddedToList;
        this.viewsCaptureQuantity = viewsCaptureQuantity;
    }
    //public List<string> ViewsListValuestxt { get => viewsListValuestxt; }
    public List<float> ViewsCapIndex { get => viewsCapIndex; }
    public float InitialViewsCap { get => initialViewsCap; }
    public List<bool> ViewsActivedList { get => viewsActivedList; }
    public List<bool> ViewsIsAddedToList { get => isAddedToList; }
    public List<int> ViewsCaptureQuantity { get => viewsCaptureQuantity; }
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

    private bool isCoroutineRunning = false;
    public List<TextMeshProUGUI> viewsList = new List<TextMeshProUGUI>();
  //  public List<string> viewsListValuestxt = new List<string>();
    public List<float> viewsCapIndex = new List<float>();
    public List<bool> viewsActivedList = new List<bool>();
    public List<bool> isAddedToList = new List<bool>();
    public List<GameObject> gameObjectToActivate = new List<GameObject>();
    public List<int> viewsCaptureQuantity = new List<int>();
    public List<ViewsIdentificator> viewsIdentificators = new List<ViewsIdentificator>();
    private bool firstAfterLoad = true;
    // fazer lista de int para cada viewidentificator e fazer um for do tamanho da lista para adicionar a lista o viewsidentificator para depois fazer outro for para adicionar os gameobjects a lista de gameobjects e depois fazer outro for para adicionar os gameobjects a lista de gameobjects do viewsystem
    private bool isActived = false;
    /* private void Start()
     {        
         for (int i = 0; i < gameObjectToActivate.Count; i++)
         {
           // adicionar os views identificators à lista
             ViewsIdentificator identificator = gameObjectToActivate[i].GetComponent<ViewsIdentificator>();
             if (identificator != null)
             {
                 viewsIdentificators.Add(identificator);
             }
         }
         GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
         GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
         print(gameObjectToActivate.Count + " game objects to activate");
     }*/
    public IEnumerator activeViews()
    {
        yield return new WaitForSeconds(0.001f);
       /* for (int i = 0; i < gameObjectToActivate.Count; i++)
        {
            // adicionar os views identificators à lista
            ViewsIdentificator identificator = gameObjectToActivate[i].GetComponent<ViewsIdentificator>();
            if (identificator != null)
            {
                viewsIdentificators.Add(identificator);
            }
        }*/
        GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
        GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
        LoadGameViews();
        print(gameObjectToActivate.Count + " game objects to activate");
    }
    public IEnumerator ResetAndStartViews(float novoCap)
    {
        yield return new WaitForSeconds(0.001f);
       /* if(viewsCapIndex.Count == 0)
        {
            viewsCapIndex.Add(0);
        }*/
        viewsText = viewsList[viewsList.Count - 1];
        isActived = true;
        viewsActivedList.Add(isActived);
        if(firstAfterLoad)
        viewsCap += novoCap + initialViewsCap + viewsCapIndex[viewsCapIndex.Count-1];
        else
        {
            firstAfterLoad = false;
            viewsCap += novoCap;
        }          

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
        ViewSave viewSave = new ViewSave(/*viewsListValuestxt,*/ viewsCapIndex, initialViewsCap, viewsActivedList, isAddedToList, viewsCaptureQuantity);
        string json = JsonUtility.ToJson(viewSave);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ViewSave viewSave = JsonUtility.FromJson<ViewSave>(json);
       // viewsListValuestxt = viewSave.ViewsListValuestxt;
        viewsCapIndex = viewSave.ViewsCapIndex;
        isAddedToList = viewSave.isAddedToList;
        viewsActivedList = viewSave.ViewsActivedList;
        initialViewsCap = viewSave.InitialViewsCap;
        firstAfterLoad = true;
        for (int i = 0; i < viewsActivedList.Count; i++) //     GameController.Instance.postCount
        {
            /* if (isAddedToList.Count <= 0)
             {
                 isAddedToList.Add(false);
             }*/
            print(postIndexList.postButtonList.Count + " postbutton List");
            print(i + " i i i");
            gameObjectToActivate[i].SetActive(isAddedToList[i]);
            viewsIdentificators[i].AddTextToValue();
            if (i == viewsActivedList.Count) 
            {
                gameObjectToActivate[i].SetActive(false);
                print("Btn ativado então view desativada");
            }    
           
            print("Ativando views");
        }
       // gameObjectToActivate
        for (int i = 0; i < viewsList.Count; i++)
        {
            if (viewsList[i] != null)
            {
                viewsList[i].text = $"Views: {viewsCapIndex[i].ToString("F0")}";
                print("Atualizando views");
            }

        }
    }
}