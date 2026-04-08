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
        }           
    }

    IEnumerator ViewsPerSecond()
    {
        Views += Time.deltaTime * viewPerMoney;
        Views += Mathf.Min(Views, viewPerMoney);
        viewsText.text = $"Views: {Views.ToString("F0")}";
        if(Configuration.moneyAtualizated >= GameController.Instance.moneyWinPerButtonMax)
            Destroy(this);
        
        yield return new WaitForSeconds(0.05f);
    }
}
