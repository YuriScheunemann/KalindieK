using UnityEngine;
using UnityEngine.UI;

public class MoneyTest : MonoBehaviour, IMoney
{
    public int moneyPlayer { get; set; }
    public int moneyWin = 0;
    public Text Views;   
    

    private void OnMouseDown()
    {
        moneyWin += 10;
    }
}
