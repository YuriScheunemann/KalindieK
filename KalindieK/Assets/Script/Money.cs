using UnityEngine;
using UnityEngine.UI;

public class Money : MonoBehaviour, IMoney
{
    public Text moneyValuetxt;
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
