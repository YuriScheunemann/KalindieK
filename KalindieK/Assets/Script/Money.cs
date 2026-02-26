using TMPro;
using UnityEngine;

public class Money : MonoBehaviour, IMoney
{
    public TMP_Text moneyValuetxt;
    public float moneyAtualizated;

    public float moneyWin = 0;
    public float moneyPlayer { get; set; }   
                

    void Start()
    {
        moneyPlayer = 0.0f;
        moneyAtualizated = moneyPlayer;        
    }
   
    public void OnButtonDown()
    {
        moneyWin += 10.0f;
        moneyAtualizated = moneyPlayer = moneyWin;
        moneyValuetxt.text = moneyAtualizated + ".00$".ToString();
    }
}
