using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;
using System.IO;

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

    [Header("Painel de Botões")]
    [SerializeField] private GameObject painelBotoes; // painel com Play + Sair

    [Header("Créditos")]
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private float tempoMostrandoCreditos = 4f;

    [Header("Cena")]
    [SerializeField] private string gameSceneName;

    private bool podeApertarTecla;
    private bool jaIniciou;

    [SerializeField] private PostsMoneyScriptableObjects _config;
    private void Start()
    {
        podeApertarTecla = false;
        jaIniciou = false;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        if (painelBotoes != null)
            painelBotoes.SetActive(false);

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
            podeApertarTecla = false;

            // Em vez de iniciar direto, só mostra o painel
            if (painelBotoes != null)
                painelBotoes.SetActive(true);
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

        if (painelBotoes != null)
            painelBotoes.SetActive(false);
    }


    public void BtnContinue()
    {
        if (File.Exists(Application.persistentDataPath + "/cutscene.json"))
        {
            if (jaIniciou)
                return;

            jaIniciou = true;

            if (painelBotoes != null)
                painelBotoes.SetActive(false);

            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void BtnNewGame()
    {
        _config.NewGameBtn();
        File.Delete(Application.persistentDataPath + "/cutscene.json");
        SceneManager.LoadScene(gameSceneName);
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