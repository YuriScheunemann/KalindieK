using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NumberCells : MonoBehaviour
{
    public TMP_Text txt;
    public Image bg;

    public void SetNumber(string number)
    {
        txt.text = number;
    }

    public void SetSelected(bool selected)
    {
        if (selected)
        {
            bg.color = new Color(0, 1, 0, 0.3f);  
        }
        else
        {
            bg.color = new Color(0, 0, 0, 0.5f);  
        }
    }
}