using UnityEngine;

public class Money : MonoBehaviour, IMoney
{
    public string moneyValuetxt;
    public int Value => 0;
   
    void Update()
    {
        moneyValuetxt = "dinheiro" + Value;
    }
}
