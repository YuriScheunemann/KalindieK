using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoneyTest : MonoBehaviour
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

    public IEnumerator MoneyUpdate()
    {
        while (true)
        {
            moneyValuetxt.text = moneyAtualizated + ".00$".ToString();
            yield return new WaitForSeconds(0.1f);
        }
    }
}

