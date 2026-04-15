using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopup : MonoBehaviour
{
    public GameObject popup;
    public TMP_Text popupText;

    void OnEnable()
{
    if (VirusEventManager.Instance != null)
        VirusEventManager.Instance.OnVirusStart += ShowVirusPopup;
}

void OnDisable()
{
    if (VirusEventManager.Instance != null)
        VirusEventManager.Instance.OnVirusStart -= ShowVirusPopup;
}


    void ShowVirusPopup()
    {
        StopAllCoroutines();
        StartCoroutine(PopupRoutine());
    }

    IEnumerator PopupRoutine()
    {
        popup.SetActive(true);
        popupText.text = "⚠ SISTEMA COMPROMETIDO ⚠";

        yield return new WaitForSeconds(5f);

        popup.SetActive(false);
    }
}
