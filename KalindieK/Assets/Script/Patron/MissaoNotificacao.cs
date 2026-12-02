using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System.IO;

public class MissionPatron
{
    public float timeLeft;
    public bool notificationActive;
    public bool newGame = true;
    public bool launchBtn = true;
    public bool buyBtn = true;
    public MissionPatron(float leftTime, bool notificationActive, bool _newGame, bool launchBtn, bool buyBtn)
    {
        this.timeLeft = leftTime;
        this.notificationActive = notificationActive;
        this.newGame = _newGame;
        this.launchBtn = launchBtn;
        this.buyBtn = BuyBtn;
    }
    public float LeftTime { get => timeLeft; }
    public bool NotificationActive { get => notificationActive; }
    public bool NewGame { get => newGame; }
    public bool LaunchBtn { get => launchBtn; }
    public bool BuyBtn { get => buyBtn; }
}
public class MissaoNotificacao : MonoBehaviour
{
    [Header("Referências")]
    public Empregado empregado;
    //public MoneyManager moneyManager;
    public ComputerDialogueManager dialogueManager;   // pra saber se o email está aberto
    [SerializeField] private PostsMoneyScriptableObjects _config;
    [Header("UI da Notificação")]
    public GameObject painelNotificacao;
    public Button btnAcceptQuest;
    public Button btnCloseQuest;
    public TextMeshProUGUI textoNotificacao;
    private GameObject btnAcceptQuestObject;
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
    private bool notificationActive = false;
    private Coroutine rotinaExpirar;

    private bool EmailAberto => dialogueManager != null && dialogueManager.PainelAberto;
    [Header("ShopBtns")]
    [SerializeField] private GameObject makeAnAdvertising;
    [SerializeField] private GameObject launchAnAdvertising;
    [SerializeField] private GameObject painelQuest;
    [SerializeField] private GameObject painelTime;
    bool _acceptedQuest = false;
    void Start()
    {
        painelNotificacao.SetActive(false);
        btnAcceptQuest.onClick.AddListener(OnAccept);

        if (btnCloseQuest != null)
            btnCloseQuest.onClick.AddListener(FecharNotificacao);

        btnAcceptQuestObject = btnAcceptQuest.gameObject;
        StartCoroutine(LoopNotificacoes());
    }

    void Update()
    {
        // se o player abrir o email com a notificação na tela, ela some
        /*if (notificacaoAtiva && EmailAberto)
            FecharNotificacao();*/
        if (!notificationActive)
            StartCoroutine(LoopNotificacoes());
    }

    IEnumerator LoopNotificacoes()
    {
        while (!notificationActive)
        {
            yield return new WaitForSeconds(intervaloNotificacao);

            // espera o player sair do email antes de mostrar
            while (EmailAberto)
                yield return null;

            // Não empilha notificações
            if (!notificationActive)
                MostrarNotificacao();
        }
    }

    void MostrarNotificacao()
    {
        if (EmailAberto) return;

        notificationActive = true;
        painelNotificacao.SetActive(true);

        if (textoNotificacao != null)
            textoNotificacao.text = $"Nova missão! Faça e envie uma propaganda ({tempoMissao:F0}s) e ganhe ${recompensa:F0}";

        if (tempoParaAceitar > 0 && !_acceptedQuest)
            rotinaExpirar = StartCoroutine(ExpirarNotificacao());
    }

    IEnumerator ExpirarNotificacao()
    {
        yield return new WaitForSeconds(tempoParaAceitar);
        if (!_acceptedQuest)
        {
            FecharNotificacao();
            notificationActive = false;
        }

    }

    public void FecharNotificacao()
    {
        if (rotinaExpirar != null)
        {
            StopCoroutine(rotinaExpirar);
            rotinaExpirar = null;
        }

        painelNotificacao.SetActive(false);
    }

    void OnAccept()
    {
        // Só fecha o painel se conseguiu pegar um empregado livre     
        /* if (empregado.TryUseEmployee())
         {*/
        makeAnAdvertising.SetActive(true);
        launchAnAdvertising.SetActive(true);
        painelQuest.SetActive(true);
        //painelTimeLeft. (timeToDo)
        btnAcceptQuestObject.SetActive(false);
        _acceptedQuest = true;
        painelTime.SetActive(true);
        FecharNotificacao();
        //}
        // Se não tinha empregado livre, o Empregado já mostra "Sem empregados livres!"
        // e o painel continua aberto até expirar.
    }
    public void AdvertisingLaunch()
    {
        StartCoroutine(MissaoRoutine());
    }
    IEnumerator MissaoRoutine()
    {
        yield return new WaitForSeconds(tempoMissao);
        empregado.ReleaseEmployee();
        _config.moneyAtualizated += recompensa;
        makeAnAdvertising.SetActive(false);
        launchAnAdvertising.SetActive(false);
        painelQuest.SetActive(false);
        painelTime.SetActive(false);
        btnAcceptQuestObject.SetActive(true);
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
    public bool IsQuestAccepted()
    {
        return _acceptedQuest;
    }
    public void ResetQuest()
    {
        _acceptedQuest = false;
        timeToDo = 25f;
        notificationActive = false;
        painelTime.SetActive(false);
        makeAnAdvertising.SetActive(false);
        launchAnAdvertising.SetActive(false);
        btnAcceptQuestObject.SetActive(true);
        painelQuest.SetActive(false);
    }
    private void PatronSave()
    {
        MissionPatron missionPatron = new MissionPatron(timeToDo, notificationActive, notificationActive, notificationActive, notificationActive);
        string json = JsonUtility.ToJson(missionPatron);
        string path = Application.persistentDataPath + "/money.json";
        File.WriteAllText(path, json);
    }
    private void PatronLoad()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/money.json");
        MissionPatron missionPatron = JsonUtility.FromJson<MissionPatron>(json);
    }
}