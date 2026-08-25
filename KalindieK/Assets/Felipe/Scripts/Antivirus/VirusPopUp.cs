using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopup : MonoBehaviour
{
    [Header("Popup")]
    public GameObject popup;

    [Header("Texto")]
    public TMP_Text popupText;

    void OnEnable()
    {
        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.OnVirusStart += ShowVirusPopup;
        }
    }

    void OnDisable()
    {
        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.OnVirusStart -= ShowVirusPopup;
        }
    }

    // =========================================================
    // MOSTRAR POPUP
    // =========================================================

    void ShowVirusPopup()
    {
        StopAllCoroutines();

        StartCoroutine(
            PopupRoutine()
        );
    }

    // =========================================================
    // ANIMAÇÃO DO POPUP
    // =========================================================

    IEnumerator PopupRoutine()
    {
        if (popup == null)
            yield break;

        popup.SetActive(true);

        if (popupText != null)
        {
            popupText.text =
                "⚠ SISTEMA COMPROMETIDO ⚠";
        }

        yield return new WaitForSeconds(5f);

        popup.SetActive(false);
    }
}