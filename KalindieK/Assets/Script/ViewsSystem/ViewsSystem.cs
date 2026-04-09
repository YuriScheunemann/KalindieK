using TMPro;
using UnityEngine;
using System.Collections;

public class ViewsSystem : MonoBehaviour
{
    public PostsMoneyScriptableObjects Configuration;
    public PostButton postButton;
    public TextMeshProUGUI viewsText;
    public float Views;  
    public float viewPerMoney = 2; 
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
            CompanyBuilder.LiberarParte(0);
        }           
    }

    IEnumerator ViewsPerSecond()
    {
        // Cada vez que o viewPerMoney e o viewReductionPerSecond tiverem os mesmos valores no inspector ,sendo 1 ou superior a 1 sem ser n�mero quebrado, o valor das views ir� ter seu valor aumentado de 300 em 300 para cada + 1 adicionado nos respectivos floats (o valor 300 sendo um valor arrdondado do que acontece no jogo).
        Views += Time.deltaTime * viewPerMoney;
        Views += Mathf.Min(Views, viewPerMoney);
        viewsText.text = $"Views: {Views.ToString("F0")}";
        if(Configuration.moneyAtualizated >= GameController.Instance.moneyWinPerButtonMax)
            Destroy(this);
        
        yield return new WaitForSeconds(viewReductionPerSecond);
    }
}
