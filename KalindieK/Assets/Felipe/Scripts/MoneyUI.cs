using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    public PostsMoneyScriptableObjects moneyData;
    public TextMeshProUGUI moneyText;

    void Update()
    {
        moneyText.text = "$ " + moneyData.moneyAtualizated.ToString("N0");
    }
}
