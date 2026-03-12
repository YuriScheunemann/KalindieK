using UnityEngine;

public class Money : MonoBehaviour
{
    public bool clickTrue = false;
    public bool _once;
    public static Money Instance;
    void Start()
    { 
                
    }
   
    public void OnButtonDown()
    {
        clickTrue = true;
        /*moneyWinPerSecond += moneyWin;
        moneyPlayer = moneyAtualizated = moneyWinPerSecond;
        moneyValuetxt.text = moneyPlayer + ".00$".ToString();
        */
        
       if(_once == true)
            Destroy(gameObject, 0.1f);
    }
}
