using UnityEngine;

public class SpendMoneyButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public float moneySpendPerButton;
    public bool isNoMoreMoneySpend = false;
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
