using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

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
        float viewMax = ViewsCap;
        if (Views < viewMax && postButton.viewsPerButton)
        {
            Views += Time.deltaTime * viewPerMoney;
            Views += Mathf.Min(viewPerMoney);
            viewsText.text = $"Views: {Views.ToString("F0")}";
            yield return new WaitForSeconds(viewReductionPerSecond);
        }
    }
}
