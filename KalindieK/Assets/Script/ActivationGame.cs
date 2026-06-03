using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ActivationGame : MonoBehaviour
{
    public static ActivationGame Instance;

    [Header("Referências")]
    public Image blackPanel;
    public TextMeshProUGUI texto;

    [Header("Mensagem Atual")]
    public string mensagem = "DIA 1 ";

    private bool mostrarAoCarregar = true;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += CenaCarregada;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= CenaCarregada;
    }

    private void CenaCarregada(Scene scene, LoadSceneMode mode)
    {
        if (mostrarAoCarregar)
        {
            StartCoroutine(Intro(mensagem));
        }
    }

    public void DefinirMensagem(string novaMensagem)
    {
        mensagem = novaMensagem;
    }

    public void MostrarTexto(string novaMensagem)
    {
        mensagem = novaMensagem;
        StartCoroutine(Intro(mensagem));
    }

    IEnumerator Intro(string mensagem)
    {
        texto.text = mensagem;

        Color painelCor = blackPanel.color;
        painelCor.a = 1f;
        blackPanel.color = painelCor;

        Color textoCor = texto.color;
        textoCor.a = 0f;
        texto.color = textoCor;

        yield return FadeText(0f, 1f, 1f);

        yield return new WaitForSeconds(2f);

        yield return FadeText(1f, 0f, 1f);

        yield return FadeBlack(1f, 0f, 2f);
    }

    IEnumerator FadeText(float inicio, float fim, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            Color c = texto.color;
            c.a = Mathf.Lerp(inicio, fim, tempo / duracao);
            texto.color = c;

            yield return null;
        }

        Color final = texto.color;
        final.a = fim;
        texto.color = final;
    }

    IEnumerator FadeBlack(float inicio, float fim, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            Color c = blackPanel.color;
            c.a = Mathf.Lerp(inicio, fim, tempo / duracao);
            blackPanel.color = c;

            yield return null;
        }

        Color final = blackPanel.color;
        final.a = fim;
        blackPanel.color = final;
    }
}