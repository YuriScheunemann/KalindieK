using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopup : MonoBehaviour
{
    [Header("Popup")]
    [SerializeField] private GameObject popup;

    [Header("Texto")]
    [SerializeField] private TMP_Text popupText;

    [Header("Configuração")]
    [SerializeField] private float duration = 5f;

    private bool subscribed = false;

    void Start()
    {
        Subscribe();

        // Começa escondido
        if (popup != null)
            popup.SetActive(false);
    }

    void Subscribe()
    {
        if (subscribed)
            return;

        if (VirusEventManager.Instance == null)
        {
            Debug.LogWarning(
                "VIRUS POPUP: VirusEventManager ainda não existe!"
            );

            return;
        }

        VirusEventManager.Instance.OnVirusStart += ShowVirusPopup;

        subscribed = true;

        Debug.Log(
            "VIRUS POPUP: inscrito no evento OnVirusStart!"
        );
    }

    void OnEnable()
    {
        Subscribe();
    }

    void OnDisable()
    {
        Unsubscribe();
    }

    void Unsubscribe()
    {
        if (!subscribed)
            return;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.OnVirusStart -= ShowVirusPopup;
        }

        subscribed = false;
    }

    // =========================================================
    // VÍRUS COMEÇOU
    // =========================================================

    void ShowVirusPopup()
    {
        Debug.Log(
            "VIRUS POPUP: vírus começou, mostrando popup!"
        );

        StopAllCoroutines();

        StartCoroutine(
            PopupRoutine()
        );
    }

    // =========================================================
    // POPUP
    // =========================================================

    IEnumerator PopupRoutine()
    {
        if (popup == null)
        {
            Debug.LogError(
                "VIRUS POPUP: Popup não foi colocado!"
            );

            yield break;
        }

        popup.SetActive(true);

        if (popupText != null)
        {
            popupText.text =
                "⚠ SISTEMA COMPROMETIDO ⚠";
        }

        yield return new WaitForSeconds(
            duration
        );

        popup.SetActive(false);
    }
}