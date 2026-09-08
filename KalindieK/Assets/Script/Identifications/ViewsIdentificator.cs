using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ViewInList
{
    public List<bool> isAddedToList = new List<bool>();
   

    public ViewInList(List<bool> isAddedToList)
    {
        this.isAddedToList = isAddedToList;       
    }
    public List<bool> ViewsIsAddedToList { get => isAddedToList; } 
}

public class ViewsIdentificator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _likeText;
    public List<bool> isAddedToList = new List<bool>();
    private bool _isAddedToList = false;   
    public List<GameObject> gameObjectToActivate = new List<GameObject>();
    void Start()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        gameObjectToActivate.Add(this.gameObject);       
        GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
        GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
      //  yield return new WaitForSeconds(0.1f);
      
         if (isAddedToList.Count >= 0)
         {            
             viewsSystem.viewsList.Add(_likeText);            
             _isAddedToList = true;
             isAddedToList.Add(_isAddedToList);
         }
    }

    private void SaveGameViews()
    {
        ViewInList viewInList = new ViewInList(isAddedToList);
        string json = JsonUtility.ToJson(viewInList);
        string path = Application.persistentDataPath + "/identificators.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/identificators.json");
        ViewInList viewInList = JsonUtility.FromJson<ViewInList>(json);
       // isAddedToList = viewInList.ViewsActivedList;
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        for (int i = 0; i < viewsSystem.viewsList.Count; i++)
        {
            isAddedToList = viewInList.ViewsIsAddedToList;
            if (isAddedToList.Count <= 0)
            {
                isAddedToList.Add(false);
            }
            //viewsSystem.viewsList[i].gameObject.SetActive(viewInList.ViewsActivedList[i]);
           // gameObjectToActivate[i].gameObject.SetActive(viewInList.ViewsActivedList[i]);
        }
    }
}