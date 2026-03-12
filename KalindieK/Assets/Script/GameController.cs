using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text moneyValuetxt;
    public float moneyAtualizated;
    [Header("Money")]
    public float moneyWinPerSecond = 0f;
    public float moneyWin = 10.0f;
    public float moneyPlayer { get; set; }
    [Header("MaxMoneyWin")]
    public float maxMoneyWin = 100.0f;  
    public bool moneyWinTrue = false;


    public void Update()
    {       
            if (Money.Instance.clickTrue == true)
            {
                if (moneyAtualizated < maxMoneyWin)
                {
                    moneyWinPerSecond = Time.deltaTime * 2;
                    moneyAtualizated = moneyAtualizated + moneyWinPerSecond;
                    moneyValuetxt.text = moneyAtualizated.ToString("F2") + "$";
                }
                else if (moneyAtualizated >= maxMoneyWin)
                {
                    moneyAtualizated = maxMoneyWin;
                    moneyValuetxt.text = moneyAtualizated.ToString("F2") + "$";
                }

        }
       
    }
}
