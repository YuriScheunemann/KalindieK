using UnityEngine;

public class MoneyTest : MonoBehaviour, IMoney
{
    public int moneyWin = 0;
    public string Name => "Value";
    public int Value => moneyWin;

    private void OnMouseDown()
    {
        moneyWin += 10;
    }
}
