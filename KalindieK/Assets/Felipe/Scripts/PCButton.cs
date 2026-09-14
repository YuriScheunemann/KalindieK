using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;

public class PCButton : MonoBehaviour
{
    [Header("Câmera")]
    [SerializeField] private CinemachineBrain cinemachineBrain;

    [Header("Câmera dos Créditos")]
    [SerializeField] private Camera cameraCredits;
    [SerializeField] private RenderTexture creditsRenderTexture;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("UI do Menu")]
    [SerializeField] private GameObject menuUIGroup;

    [Header("Créditos")]
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private float tempoMostrandoCreditos = 4f;

    [Header("Cena")]
    [SerializeField] private string gameSceneName;

    private bool podeApertarTecla;
    private bool jaIniciou;

    private void Start()
    {
        podeApertarTecla = false;
        jaIniciou = false;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        if (creditsPanel != null)
            creditsPanel.SetActive(false);

        if (cameraCredits != null)
            cameraCredits.enabled = false;
    }

    private void Update()
    {
        if (!podeApertarTecla || jaIniciou)
            return;

        if (Input.anyKeyDown)
        {
            jaIniciou = true;
            podeApertarTecla = false;

            StartCoroutine(SequenciaDeInicio());
        }
    }

    public void AtivarCanvas()
    {
        if (jaIniciou)
            return;

        podeApertarTecla = false;

        StartCoroutine(EsperarSoltarInput());
    }

    public void DesativarCanvas()
    {
        podeApertarTecla = false;
    }

    private IEnumerator EsperarSoltarInput()
    {
        yield return null;

        while (Input.anyKey)
            yield return null;

        podeApertarTecla = true;
    }

    private IEnumerator SequenciaDeInicio()
    {
        yield return EsperarBlendTerminar();

        if (menuUIGroup != null)
            menuUIGroup.SetActive(false);

        if (cameraCredits != null)
        {
            if (creditsRenderTexture != null)
                cameraCredits.targetTexture = creditsRenderTexture;

            cameraCredits.enabled = true;
        }

        if (creditsPanel != null)
            creditsPanel.SetActive(true);

        yield return Fade(0f, 1f);

        yield return new WaitForSeconds(tempoMostrandoCreditos);

        yield return Fade(1f, 0f);

        SceneManager.LoadScene(gameSceneName);
    }

    private IEnumerator EsperarBlendTerminar()
    {
        if (cinemachineBrain == null)
            yield break;

        yield return null;

        while (cinemachineBrain.IsBlending)
            yield return null;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeCanvasGroup == null)
            yield break;

        float tempo = 0f;

        while (tempo < fadeDuration)
        {
            tempo += Time.deltaTime;

            fadeCanvasGroup.alpha =
                Mathf.Lerp(from, to, tempo / fadeDuration);

            yield return null;
        }

        fadeCanvasGroup.alpha = to;
    }
}