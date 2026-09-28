using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
public class ViewsIdentificator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _likeText;
    [SerializeField] private GameObject _gameObjectToActivate;
    private bool _isAddedToList = false;
    
    void Start()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();       
       // print(viewsSystem.gameObjectToActivate.Count + " não colocou");
        viewsSystem.gameObjectToActivate.Add(_gameObjectToActivate);
        // print(viewsSystem.gameObjectToActivate.Count + " colocou");      
    }
    public void Posted()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        if (viewsSystem.isAddedToList.Count >= 0)
        {
            viewsSystem.viewsList.Add(_likeText);
            _isAddedToList = true;
            viewsSystem.isAddedToList.Add(_isAddedToList);
        }
    }

}