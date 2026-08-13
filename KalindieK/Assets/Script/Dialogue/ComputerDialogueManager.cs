using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComputerDialogueManager : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject painelDialogo;

    [Header("Textos")]
    [SerializeField] private TextMeshProUGUI textoPessoa;
    [SerializeField] private TextMeshProUGUI textoJogador;

    [Header("Botões")]
    [SerializeField] private Button botaoOpcao1;
    [SerializeField] private Button botaoOpcao2;

    [SerializeField] private TextMeshProUGUI textoOpcao1;
    [SerializeField] private TextMeshProUGUI textoOpcao2;

    [Header("Typewriter")]
    [SerializeField] private float velocidadeTexto = 0.03f;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somLetra;

    private ComputerDialogueSO dialogoAtual;

    private bool escrevendo;
    private Coroutine coroutineTexto;

    private void Start()
    {
        painelDialogo.SetActive(false);

        botaoOpcao1.onClick.AddListener(() => EscolherOpcao(1));
        botaoOpcao2.onClick.AddListener(() => EscolherOpcao(2));
    }

    public void AbrirDialogo(ComputerDialogueSO dialogo)
    {
        if (dialogo == null)
        {
            Debug.LogWarning("Nenhum diálogo foi enviado para o computador.");
            return;
        }

        dialogoAtual = dialogo;

        painelDialogo.SetActive(true);

        textoPessoa.text = dialogo.nomePessoa;

        textoJogador.text = "";

        textoOpcao1.text = dialogo.opcao1.falaJogador;
        textoOpcao2.text = dialogo.opcao2.falaJogador;

        botaoOpcao1.gameObject.SetActive(true);
        botaoOpcao2.gameObject.SetActive(true);

        botaoOpcao1.interactable = true;
        botaoOpcao2.interactable = true;
    }

    private void EscolherOpcao(int opcao)
    {
        if (dialogoAtual == null)
            return;

        if (escrevendo)
            return;

        botaoOpcao1.interactable = false;
        botaoOpcao2.interactable = false;

        ComputerDialogueSO.Opcao escolha;

        if (opcao == 1)
            escolha = dialogoAtual.opcao1;
        else
            escolha = dialogoAtual.opcao2;

        textoJogador.text = escolha.falaJogador;

        if (coroutineTexto != null)
            StopCoroutine(coroutineTexto);

        coroutineTexto = StartCoroutine(MostrarResposta(escolha));
    }

    private IEnumerator MostrarResposta(ComputerDialogueSO.Opcao escolha)
    {
        escrevendo = true;

        textoPessoa.text = "";

        if (escolha.audioResposta != null && audioSource != null)
        {
            audioSource.PlayOneShot(escolha.audioResposta);
        }

        int contador = 0;

        foreach (char letra in escolha.resposta)
        {
            textoPessoa.text += letra;

            if (char.IsLetterOrDigit(letra))
            {
                contador++;

                if (contador == 1 || contador % 3 == 0)
                {
                    if (somLetra != null && audioSource != null)
                    {
                        audioSource.PlayOneShot(somLetra);
                    }
                }
            }

            yield return new WaitForSeconds(velocidadeTexto);
        }

        escrevendo = false;

        yield return new WaitForSeconds(2f);

        FecharDialogo();
    }

    public void FecharDialogo()
    {
        if (coroutineTexto != null)
            StopCoroutine(coroutineTexto);

        escrevendo = false;

        if (audioSource != null)
            audioSource.Stop();

        painelDialogo.SetActive(false);

        dialogoAtual = null;
    }
}