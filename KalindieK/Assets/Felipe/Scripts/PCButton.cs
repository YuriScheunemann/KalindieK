using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;

public class MenuSequence : MonoBehaviour
{
    [Header("Câmera")]
    [SerializeField] private AlternarCamera alternarCamera;
    [SerializeField] private CinemachineBrain cinemachineBrain;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Créditos")]
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private float tempoMostrandoCreditos = 4f;

    [Header("Cena do jogo")]
    [SerializeField] private string gameSceneName;

    private bool jaIniciou;

    private void Start()
    {
        jaIniciou = false;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        if (creditsPanel != null)
            creditsPanel.SetActive(false);
    }

    private void Update()
    {
        if (jaIniciou)
            return;

        if (Input.anyKeyDown)
        {
            jaIniciou = true;
            StartCoroutine(SequenciaDeInicio());
        }
    }

    private IEnumerator SequenciaDeInicio()
    {
        // 1. Troca a câmera pro PC
        if (alternarCamera != null)
            alternarCamera.EntrarNoPC();

        // 2. Espera o blend do Cinemachine terminar de verdade
        yield return EsperarBlendTerminar();

        // 3. Escurece a tela
        yield return Fade(0f, 1f);

        // 4. Mostra os créditos enquanto tá preto
        if (creditsPanel != null)
            creditsPanel.SetActive(true);

        // 5. Clareia mostrando os créditos
        yield return Fade(1f, 0f);

        // 6. Fica um tempo mostrando
        yield return new WaitForSeconds(tempoMostrandoCreditos);

        // 7. Escurece de novo antes de trocar pro jogo
        yield return Fade(0f, 1f);

        // 8. Carrega a cena do jogo
        SceneManager.LoadScene(gameSceneName);
    }

    private IEnumerator EsperarBlendTerminar()
    {
        if (cinemachineBrain == null)
            yield break;

        // espera 1 frame pro blend realmente começar antes de checar
        yield return null;

        while (cinemachineBrain.IsBlending)
            yield return null;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeCanvasGroup == null)
            yield break;

        fadeCanvasGroup.blocksRaycasts = true;

        float tempo = 0f;
        while (tempo < fadeDuration)
        {
            tempo += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(from, to, tempo / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = to;

        if (Mathf.Approximately(to, 0f))
            fadeCanvasGroup.blocksRaycasts = false;
    }
}