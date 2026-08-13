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

    [Header("Botão 1")]
    [SerializeField] private Button botaoOpcao1;
    [SerializeField] private TextMeshProUGUI textoBotao1;

    [Header("Botão 2")]
    [SerializeField] private Button botaoOpcao2;
    [SerializeField] private TextMeshProUGUI textoBotao2;

    [Header("Typewriter")]
    [SerializeField] private float velocidadeTexto = 0.03f;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somLetra;

    private ComputerDialogueSO dialogoAtual;

    private void Start()
    {
        painelDialogo.SetActive(false);

        botaoOpcao1.onClick.AddListener(ClicouOpcao1);
        botaoOpcao2.onClick.AddListener(ClicouOpcao2);
    }

    public void AbrirDialogo(ComputerDialogueSO dialogo)
    {
        if (dialogo == null)
        {
            Debug.LogError("ComputerDialogueSO não foi definido!");
            return;
        }

        dialogoAtual = dialogo;

        painelDialogo.SetActive(true);

        // Limpa as falas anteriores
        textoPessoa.text = "";
        textoJogador.text = "";

        textoBotao1.text = dialogoAtual.opcao1.textoBotao;
        textoBotao2.text = dialogoAtual.opcao2.textoBotao;

        // Mostra os dois botões
        botaoOpcao1.gameObject.SetActive(true);
        botaoOpcao2.gameObject.SetActive(true);

        botaoOpcao1.interactable = true;
        botaoOpcao2.interactable = true;
    }

    private void ClicouOpcao1()
    {
        EscolherOpcao(dialogoAtual.opcao1);
    }

    private void ClicouOpcao2()
    {
        EscolherOpcao(dialogoAtual.opcao2);
    }

    private void EscolherOpcao(ComputerDialogueSO.Opcao opcao)
    {
        if (dialogoAtual == null)
            return;

        // Mostra o que o jogador escolheu
        textoJogador.text = opcao.textoBotao;

        // Faz os dois botões desaparecerem
        botaoOpcao1.gameObject.SetActive(false);
        botaoOpcao2.gameObject.SetActive(false);

        // Mostra a resposta
        StartCoroutine(MostrarResposta(opcao));
    }

    private IEnumerator MostrarResposta(ComputerDialogueSO.Opcao opcao)
    {
        textoPessoa.text = "";

        if (opcao.audioResposta != null && audioSource != null)
        {
            audioSource.PlayOneShot(opcao.audioResposta);
        }

        int contador = 0;

        foreach (char letra in opcao.resposta)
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
    }

   
    public void ProximoDialogo(ComputerDialogueSO proximo)
    {
        if (proximo == null)
            return;

        AbrirDialogo(proximo);
    }
}