using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopUp : MonoBehaviour
{
    public GameObject popup;
    public TMP_Text popupText;

    public void ShowPopup()
    {
        if (popup == null || popupText == null)
        {
            Debug.LogError("Popup NÃO configurado!");
            return;
        }

        popup.SetActive(true);
        popupText.text = "⚠ SISTEMA INFECTADO ⚠";

        StartCoroutine(HidePopup());
    }

    IEnumerator HidePopup()
    {
        yield return new WaitForSeconds(10f);
        popup.SetActive(false);
    }
}
