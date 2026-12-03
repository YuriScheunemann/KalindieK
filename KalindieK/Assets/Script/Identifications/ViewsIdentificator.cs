using TMPro;
using Unity.VisualScripting;
using UnityEngine;
public class ViewsIdentificator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _viewsText;
    [SerializeField] private GameObject _gameObjectToActivate;
    [SerializeField] private GameObject _moneyBtn;
    private bool _isAddedToList = false;
    private ViewsSystem _system;
    void Start()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        _system = viewsSystem;
        PostIndexList.Instance.viewObject.Add(_gameObjectToActivate);
        _system.viewsIdentificators.Add(this);        
        gameObject.SetActive(_isAddedToList);
        _system.viewsList.Add(_viewsText);
        _system.AtualizateViewString();
       if ( _moneyBtn.activeSelf)
            gameObject.SetActive(false);
        else 
            gameObject.SetActive(true);
    }
    public void Posted()
    {       
        if (_system.isAddedToList.Count >= 0)
        {
            _system.viewsList.Add(_viewsText);
            _isAddedToList = true;
            _system.isAddedToList.Add(_isAddedToList);
        }
    }  
}