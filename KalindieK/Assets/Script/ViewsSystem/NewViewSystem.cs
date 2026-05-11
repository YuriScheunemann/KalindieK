using UnityEngine;

[System.Serializable]
public class NewViewSystem
{
    /*public int ViewsPerSecond { get; internal set; }
    public int ViewsMax { get; internal set; }
    public int ViewsActually { get; internal set; }*/
}
[System.Serializable]
public class ViewNumberConfig : NewViewSystem
{
    [SerializeField] private GameObject _viewPrefab;
    private ViewTxt _viewScript;    
    [SerializeField] private int _viewsNumberMax;
    [SerializeField] private int _viewsNumberPerSecond;
    [SerializeField] private int _viewsNumberActually;

    public ViewNumberConfig(int viewsNumberMax, int viewsNumberPerSecond, int  viewsNumberActually,GameObject viewPrefab)
    {
        _viewsNumberMax = viewsNumberMax;
        _viewsNumberPerSecond = viewsNumberPerSecond;
        _viewPrefab = viewPrefab;
        _viewsNumberActually = viewsNumberActually;
    }

    public void Initialize()
    {
        if (_viewPrefab == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O Prefab 'viewPrefab' não foi arrastado para o script em {ViewPrefab.name}!");
            return;
        }
        _viewScript = _viewPrefab.GetComponentInChildren<ViewTxt>();
        if (_viewScript == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O componente 'ViewTxt' não foi encontrado no prefab 'viewPrefab' em {ViewPrefab.name}!");
        }

    }
    /* public NewViewSystem (GameObject viewPrefab)
     {
         viewScript = viewPrefab.GetComponentInChildren<ViewTxt>();
         Debug.Log("ViewTxt component found: " + (viewScript != null));
         //* this.viewPrefab = viewPrefab;
          viewScript = viewPrefab.GetComponent<ViewTxt>();
     }*/
    public int ViewsMax { get => _viewsNumberMax; }
    public int ViewsPerSecond { get => _viewsNumberPerSecond; }
    public int ViewsActually { get => _viewsNumberActually; set => _viewsNumberActually = value; }
    public GameObject ViewPrefab { get => _viewPrefab; }
     public ViewTxt ViewScript { get => _viewScript; }    
}
