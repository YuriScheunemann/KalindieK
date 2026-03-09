using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Money : MonoBehaviour, IMoney
{
    [Header("HUD")]
    public TMP_Text moneyValuetxt;    
    public float moneyAtualizated;   
    [Header("Money")]
    public float moneyWinPerSecond = 0f;
    public float moneyWin = 10f;
    public float moneyPlayer { get; set; }
    [Header("MaxMoneyWin")]
    public float maxMoneyWin = 100.0f;
    [Header("Button")]
    public GameObject btnPost;
    bool clickTrue = false;

    void Start()
    { 
        moneyAtualizated = moneyPlayer;        
    }
   public void Update()
    {
        if(clickTrue == true)
        {
            if (moneyAtualizated < maxMoneyWin)
            {
                moneyWinPerSecond = Time.deltaTime;
                moneyAtualizated = moneyAtualizated + moneyWinPerSecond;
                moneyValuetxt.text = moneyAtualizated.ToString("F2") + "$";
            }
            else if (moneyAtualizated >= maxMoneyWin)
                btnPost.SetActive(false);

        }        
    }
    public void OnButtonDown()
    {
        clickTrue = true;
        moneyWinPerSecond += moneyWin;
        moneyAtualizated = moneyPlayer = moneyWinPerSecond;
        moneyValuetxt.text = moneyAtualizated + ".00$".ToString();
       
    }
}
