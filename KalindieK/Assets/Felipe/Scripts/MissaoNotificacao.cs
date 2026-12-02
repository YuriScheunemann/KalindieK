using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class MissaoNotificacao : MonoBehaviour
{
    [Header("Referências")]
    public Empregado empregado;
    //public MoneyManager moneyManager;
    public ComputerDialogueManager dialogueManager;   // pra saber se o email está aberto
    [SerializeField] private PostsMoneyScriptableObjects _config;
    [Header("UI da Notificação")]
    public GameObject painelNotificacao;
    public Button botaoEntregar;
    public Button botaoFechar;
    public TextMeshProUGUI textoNotificacao;

    [Header("Feedback")]
    public TextMeshProUGUI feedbackText;
    public float feedbackDuration = 2f;

    [Header("Tempos")]
    public float intervaloNotificacao = 150f;   // a cada quantos segundos aparece
    public float tempoMissao = 10f;            // tempo até o empregado voltar e pagar
    public float timeToDo = 25f;
    public float tempoParaAceitar = 10f;        // tempo que a notificação fica na tela (0 = infinito)

    [Header("Recompensa")]
    public float recompensa = 150f;

    private bool notificacaoAtiva = false;
    private Coroutine rotinaExpirar;

    private bool EmailAberto => dialogueManager != null && dialogueManager.PainelAberto;
    [Header("ShopBtns")]
    [SerializeField] private GameObject makeAnAdvertising;
    [SerializeField] private GameObject launchAnAdvertising;
    [SerializeField] private GameObject painelTimeLeft;
    void Start()
    {
        painelNotificacao.SetActive(false);
        botaoEntregar.onClick.AddListener(OnAccept);

        if (botaoFechar != null)
            botaoFechar.onClick.AddListener(FecharNotificacao);

        StartCoroutine(LoopNotificacoes());
    }

    void Update()
    {
        // se o player abrir o email com a notificação na tela, ela some
        if (notificacaoAtiva && EmailAberto)
            FecharNotificacao();
    }

    IEnumerator LoopNotificacoes()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloNotificacao);

            // espera o player sair do email antes de mostrar
            while (EmailAberto)
                yield return null;

            // Não empilha notificações
            if (!notificacaoAtiva)
                MostrarNotificacao();
        }
    }

    void MostrarNotificacao()
    {
        if (EmailAberto) return;

        notificacaoAtiva = true;
        painelNotificacao.SetActive(true);

        if (textoNotificacao != null)
            textoNotificacao.text = $"Nova missão! Faça e envie uma propaganda ({tempoMissao:F0}s) e ganhe ${recompensa:F0}";

        if (tempoParaAceitar > 0)
            rotinaExpirar = StartCoroutine(ExpirarNotificacao());
    }

    IEnumerator ExpirarNotificacao()
    {
        yield return new WaitForSeconds(tempoParaAceitar);
        FecharNotificacao();
    }

    public void FecharNotificacao()
    {
        if (rotinaExpirar != null)
        {
            StopCoroutine(rotinaExpirar);
            rotinaExpirar = null;
        }

        painelNotificacao.SetActive(false);
        notificacaoAtiva = false;
    }

    void OnAccept()
    {
        // Só fecha o painel se conseguiu pegar um empregado livre
        if (empregado.TryUseEmployee())
        {
            makeAnAdvertising.SetActive(true);
            launchAnAdvertising.SetActive(true);
            painelTimeLeft.SetActive(true);
            //painelTimeLeft. (timeToDo)
            FecharNotificacao();
            StartCoroutine(MissaoRoutine());
        }
        // Se não tinha empregado livre, o Empregado já mostra "Sem empregados livres!"
        // e o painel continua aberto até expirar.
    }

    IEnumerator MissaoRoutine()
    {
        yield return new WaitForSeconds(tempoMissao);
        empregado.ReleaseEmployee();
        _config.moneyAtualizated += recompensa;
        GameController.Instance.UpdateUI();
        ShowFeedback($"Missão concluída! +${recompensa:F0}");
    }

    void ShowFeedback(string msg)
    {
        if (feedbackText != null)
            StartCoroutine(FeedbackRoutine(msg));
    }

    IEnumerator FeedbackRoutine(string msg)
    {
        feedbackText.text = msg;
        yield return new WaitForSeconds(feedbackDuration);
        feedbackText.text = "";
    }
}