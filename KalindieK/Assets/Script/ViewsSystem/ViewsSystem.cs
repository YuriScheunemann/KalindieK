using TMPro;
using UnityEngine;
using System.Collections;

public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    public PostButton postButton;
    public TextMeshProUGUI viewsText;
    public float Views;  
    public float ViewsCap;
    public float viewPerMoney = 1; 
    public float viewReductionPerSecond = 1f;
    private CompanyBuilder CompanyBuilder;
    void Start()
    {
        Views = 0;
        viewsText.text = $"Views: {Views.ToString("F0")}";
    }
    
    void Update()
    {
        if(postButton.viewsPerButton)
        {           
            StartCoroutine(ViewsPerSecond());
            //CompanyBuilder.LiberarParte(0);
        }           
    }

    IEnumerator ViewsPerSecond()
    {
        if(GameController.Instance.moneyWinPerButtonCap >= GameController.Instance.moneyWinPerButtonMax)
            Destroy(this);        
        if (Configuration.moneyAtualizated >= GameController.Instance.moneyWinPerButtonMax)
            Destroy(this);
        Views += Time.deltaTime * viewPerMoney;
        Views += Mathf.Min(viewPerMoney);
        viewsText.text = $"Views: {Views.ToString("F0")}";       
        yield return new WaitForSeconds(viewReductionPerSecond);
    }
}
