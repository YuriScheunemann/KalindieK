using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopUp : MonoBehaviour
{
    public GameObject popup;
    public TMP_Text text;

    public void ShowPopup()
    {
        popup.SetActive(true);
        text.text = "⚠ SISTEMA INFECTADO ⚠";

        StartCoroutine(Hide());
    }

    IEnumerator Hide()
    {
        yield return new WaitForSeconds(10f);
        popup.SetActive(false);
    }
}
