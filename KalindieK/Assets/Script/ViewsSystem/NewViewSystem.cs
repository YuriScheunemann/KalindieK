using UnityEngine;

[System.Serializable]
public class NewViewSystem
{
   
}
[System.Serializable]
public class ViewNumberConfig : NewViewSystem
{
    [SerializeField] private GameObject _viewPrefab;
    private ViewTxt _viewScript;
    [SerializeField] private bool _isCoroutineRunning = false;
    [SerializeField] private int _viewsNumberMax;
    [SerializeField] private int _viewsNumberPerSecond;

    public NewViewSystem(int viewsNumberMax, int viewsNumberPerSecond, GameObject viewPrefab)
    {
        _viewsNumberMax = viewsNumberMax;
        _viewsNumberPerSecond = viewsNumberPerSecond;
        _viewPrefab = viewPrefab;
    }

    private void Start()
    {
        if (_viewPrefab == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O Prefab 'viewPrefab' não foi arrastado para o script em {gameObject.name}!");
            return;
        }
        _viewScript = _viewPrefab.GetComponentInChildren<ViewTxt>();
        if (_viewPrefab == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O componente 'ViewTxt' não foi encontrado no prefab 'viewPrefab' em {gameObject.name}!");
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
}
