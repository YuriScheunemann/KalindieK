using TMPro;
using UnityEngine;

public class Money : MonoBehaviour, IMoney
{
    public TMP_Text moneyValuetxt;
    public int moneyAtualizated;
    public int moneyPlayer { get; set; }

    void Start()
    {
        moneyPlayer = 0;
    }
   

    void Update()
    {
        moneyAtualizated = moneyPlayer;
        moneyValuetxt.text = moneyAtualizated.ToString();
    }
}
