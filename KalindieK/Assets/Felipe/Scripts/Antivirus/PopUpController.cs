using UnityEngine;
using TMPro;
using System.Collections;

public class PopupController : MonoBehaviour
{
    [Header("Popup")]
    public GameObject popup;

    [Header("Texto")]
    public TMP_Text messageText;

    // =========================================================
    // MOSTRAR POPUP
    // =========================================================

    public void ShowPopup(string message)
    {
        StopAllCoroutines();

        StartCoroutine(
            ShowRoutine(message)
        );
    }

    // =========================================================
    // ROTINA
    // =========================================================

    IEnumerator ShowRoutine(string message)
    {
        if (popup == null)
            yield break;

        popup.SetActive(true);

        if (messageText != null)
        {
            messageText.text = message;
        }

        yield return new WaitForSeconds(5f);

        popup.SetActive(false);
    }
}