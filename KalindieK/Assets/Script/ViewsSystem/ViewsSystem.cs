using TMPro;
using UnityEngine;

public class ViewsSystem : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public PostButton postButton;
    public TextMeshProUGUI viewsText;
    public float Views;  
    public float viewPerMoney = 2;
    void Start()
    {
        viewsText.text = $"Views: {Views.ToString("F0")}";
    }
    
    void Update()
    {
        if(GameController.Instance.isButtonPressed)
        {
            Views += Time.deltaTime * viewPerMoney;
            Views += Mathf.Min(Views, viewPerMoney);
            viewsText.text = $"Views: {Views.ToString("F0")}";            
        }    
        else if (GameController.Instance.viewsStopUpdated)
        {
            viewsText.text = $"Views: {Views.ToString("F0")}";
            Destroy(this);
        }
    }
}
