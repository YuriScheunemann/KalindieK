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
        if(Views >= ViewsCap)
        {
            Views = ViewsCap;
            yield break;
        }
        Views += Time.deltaTime * viewPerMoney;
        Views += Mathf.Min(Views, viewPerMoney);
        viewsText.text = $"Views: {Views.ToString("F0")}";
        if(Configuration.moneyAtualizated >= GameController.Instance.moneyWinPerButtonMax)
            Destroy(this);
        
        yield return new WaitForSeconds(viewReductionPerSecond);
    }
}
