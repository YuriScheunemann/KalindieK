using UnityEngine;
using TMPro;
using System.Collections;

public class VirusPopup : MonoBehaviour
{
    [Header("Popup")]
    [SerializeField] private GameObject popup;

    [Header("Texto")]
    [SerializeField] private TMP_Text popupText;

    [Header("Canvas Group")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Fade")]
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float showDuration = 5f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    private bool connected = false;

    // =========================================================
    // AWAKE
    // =========================================================

    void Awake()
    {
        if (popup != null)
            popup.SetActive(false);

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        StartCoroutine(
            ConnectToVirusManager()
        );
    }

    // =========================================================
    // CONECTAR AO VIRUS EVENT MANAGER
    // =========================================================

    IEnumerator ConnectToVirusManager()
    {
        while (!connected)
        {
            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.OnVirusStart += ShowVirusPopup;
                VirusEventManager.Instance.OnVirusEnd += HideVirusPopup;

                connected = true;

               /* Debug.Log(
                    "VIRUS POPUP: conectado ao VirusEventManager!"
                );*/

                // Caso o vírus já tenha começado
                // antes do popup conseguir se conectar
                if (VirusEventManager.Instance.virusActive)
                {
                    ShowVirusPopup();
                }

                break;
            }

            yield return null;
        }
    }

    // =========================================================
    // VÍRUS COMEÇOU
    // =========================================================

    void ShowVirusPopup()
    {
        Debug.Log(
            "VIRUS POPUP: mostrando popup!"
        );

        StopAllCoroutines();

        StartCoroutine(
            PopupRoutine()
        );
    }

    // =========================================================
    // ROTINA DO POPUP
    // =========================================================

    IEnumerator PopupRoutine()
    {
        if (popup == null)
        {
            Debug.LogError(
                "VIRUS POPUP: Popup não foi configurado!"
            );

            yield break;
        }

        if (canvasGroup == null)
        {
            Debug.LogError(
                "VIRUS POPUP: CanvasGroup não foi configurado!"
            );

            yield break;
        }

        // Ativa o popup
        popup.SetActive(true);

        // Texto
        if (popupText != null)
        {
            popupText.text =
                "⚠ SISTEMA COMPROMETIDO ⚠";
        }

        // Começa invisível
        canvasGroup.alpha = 0f;

        // =====================================================
        // FADE IN
        // =====================================================

        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;

            float progress =
                timer / fadeInDuration;

            canvasGroup.alpha =
                Mathf.Lerp(
                    0f,
                    1f,
                    progress
                );

            yield return null;
        }

        // Garante 100%
        canvasGroup.alpha = 1f;

        // =====================================================
        // FICA VISÍVEL
        // =====================================================

        yield return new WaitForSeconds(
            showDuration
        );

        // =====================================================
        // FADE OUT
        // =====================================================

        timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;

            float progress =
                timer / fadeOutDuration;

            canvasGroup.alpha =
                Mathf.Lerp(
                    1f,
                    0f,
                    progress
                );

            yield return null;
        }

        // Garante invisível
        canvasGroup.alpha = 0f;

        // Desativa
        popup.SetActive(false);
    }

    // =========================================================
    // VÍRUS TERMINOU
    // =========================================================

    void HideVirusPopup()
    {
        StopAllCoroutines();

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (popup != null)
            popup.SetActive(false);
    }

    // =========================================================
    // DESTROY
    // =========================================================

    void OnDestroy()
    {
        if (
            connected &&
            VirusEventManager.Instance != null
        )
        {
            VirusEventManager.Instance.OnVirusStart -= ShowVirusPopup;
            VirusEventManager.Instance.OnVirusEnd -= HideVirusPopup;
        }
    }
}