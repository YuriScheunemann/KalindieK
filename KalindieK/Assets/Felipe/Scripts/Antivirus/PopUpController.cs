using UnityEngine;
using TMPro;
using System.Collections;

public class PopupController : MonoBehaviour
{
    public GameObject popup;
    public TMP_Text messageText;

    public void ShowPopup(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        popup.SetActive(true);
        messageText.text = message;

        yield return new WaitForSeconds(5f);

        popup.SetActive(false);
    }
}
