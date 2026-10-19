using TMPro;
using UnityEngine;
public class ViewsIdentificator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _likeText;
    [SerializeField] private GameObject _gameObjectToActivate;
    private bool _isAddedToList = false;
    private ViewsSystem _system;
    void Start()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        _system = viewsSystem;
        // print(viewsSystem.gameObjectToActivate.Count + " não colocou");
        _system.gameObjectToActivate.Add(_gameObjectToActivate);
        _system.viewsIdentificators.Add(this);
        // print(viewsSystem.gameObjectToActivate.Count + " colocou");      
    }
    public void Posted()
    {
       
        if (_system.isAddedToList.Count >= 0)
        {
            _system.viewsList.Add(_likeText);
            _isAddedToList = true;
            _system.isAddedToList.Add(_isAddedToList);
        }
    }
    public void AddTextToValue()
    {
        _system.viewsList.Add(_likeText);
    }
}