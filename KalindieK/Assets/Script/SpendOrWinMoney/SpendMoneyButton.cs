using UnityEngine;
using UnityEngine.Events;
public class SpendMoneyButton : MonoBehaviour
{
    public UnityEvent onButtonDown;
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public float moneySpendPerButton;
    public bool isNoMoreMoneySpend = false;
    public static SpendMoneyButton Instance;
    public void OnButtonDown()
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.moneySpendPerButton = moneySpendPerButton; 
           
            GameController.Instance.SpendMoney();            
        }
        if(isNoMoreMoneySpend == true) 
            gameObject.SetActive(false);
    }
}
