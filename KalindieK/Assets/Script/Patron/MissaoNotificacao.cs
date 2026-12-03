using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System.IO;

public class MissionPatron
{
    public float timeLeft;
    public bool notificationActive;
    public bool launchBtn = true;
    public bool buyBtn = true;
    public bool questAccepted = false;
    public string questTxt;
    public bool newGamePatron = true;
    public float timeToAcceptQuest;
    public MissionPatron(float leftTime, bool notificationActive, bool launchBtn, bool buyBtn, bool questAccepted, string questTxt, bool newGamePatron, float timeToAcceptQuest)
    {
        this.timeLeft = leftTime;
        this.notificationActive = notificationActive;
        this.launchBtn = launchBtn;
        this.buyBtn = buyBtn;
        this.questAccepted = questAccepted;
        this.questTxt = questTxt;
        this.newGamePatron = newGamePatron;
        this.timeToAcceptQuest = timeToAcceptQuest;
    }
    public float LeftTime { get => timeLeft; }
    public bool NotificationActive { get => notificationActive; }
    public bool LaunchBtn { get => launchBtn; }
    public bool BuyBtn { get => buyBtn; }
    public bool QuestAccepted { get => questAccepted; }
    public string QuestTxt { get => questTxt; }
    public bool NewGamePatron { get => newGamePatron; }
    public float TimeToAcceptQuest { get => timeToAcceptQuest; }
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
    [SerializeField] private TextMeshProUGUI questText;
    private GameObject btnAcceptQuestObject;
    [Header("Feedback")]
    public TextMeshProUGUI feedbackText;
    public float feedbackDuration = 2f;

    [Header("Tempos")]
    public float intervaloNotificacao = 150f;   // a cada quantos segundos aparece
    public float MissionTime = 10f;            // tempo até o empregado voltar e pagar
    public float timeToDo = 25f;
    public float timeToAccept = 10f;        // tempo que a notificação fica na tela (0 = infinito)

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
    bool buyBtn = true;
    bool launchBtn = true;
    bool _canSave = true;
    void Start()
    {
        btnAcceptQuestObject = btnAcceptQuest.gameObject;
        if (File.Exists(Application.persistentDataPath + "/patron.json"))
            PatronLoad();
        else
        {
            _config.newGamePatron = false;
            painelNotificacao.SetActive(false);
        }
        btnAcceptQuest.onClick.AddListener(OnAccept);

        if (btnCloseQuest != null)
            btnCloseQuest.onClick.AddListener(FecharNotificacao);

        if (!_acceptedQuest)
            StartCoroutine(LoopNotificacoes());
    }

    void Update()
    {
        // se o player abrir o email com a notificação na tela, ela some
        /*if (notificacaoAtiva && EmailAberto)
            FecharNotificacao();*/
        if (!notificationActive && !_acceptedQuest)
            StartCoroutine(LoopNotificacoes());
        if (_canSave)
            StartCoroutine(SaveCoroutine());
    }

    IEnumerator LoopNotificacoes()
    {
        bool notification = notificationActive;
        bool acceptquest = _acceptedQuest;
        while (!notification && !acceptquest)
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
            textoNotificacao.text = $"Nova missão! Faça e envie uma propaganda ({timeToDo:F0}s) e ganhe ${recompensa:F0}";

        questText.text = textoNotificacao.text;
        if (timeToAccept > 0 && !_acceptedQuest)
            rotinaExpirar = StartCoroutine(ExpirarNotificacao());
    }

    IEnumerator ExpirarNotificacao()
    {
        bool acceptquest;
        yield return new WaitForSeconds(timeToAccept);
        acceptquest = _acceptedQuest;
        if (!acceptquest)
        {
            FecharNotificacao();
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
        notificationActive = false;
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
        yield return new WaitForSeconds(MissionTime);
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
    private IEnumerator SaveCoroutine()
    {
        bool canSaveIE = false;
        _canSave = canSaveIE;
        yield return new WaitForSeconds(3);
        PatronSave();
        canSaveIE = true;
        _canSave = canSaveIE;
    }
    private void PatronSave()
    {
        MissionPatron missionPatron = new MissionPatron(timeToDo, notificationActive, launchBtn, buyBtn, _acceptedQuest, textoNotificacao.text, _config.newGamePatron, timeToAccept);
        string json = JsonUtility.ToJson(missionPatron);
        string path = Application.persistentDataPath + "/patron.json";
        File.WriteAllText(path, json);
    }
    private void PatronLoad()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/patron.json");
        MissionPatron missionPatron = JsonUtility.FromJson<MissionPatron>(json);
        print("MissaoNotificacao: PatronLoad() - " + missionPatron.NotificationActive);
        _config.newGamePatron = missionPatron.NewGamePatron;
        notificationActive = missionPatron.NotificationActive;
        launchBtn = missionPatron.LaunchBtn;
        buyBtn = missionPatron.BuyBtn;
        _acceptedQuest = missionPatron.QuestAccepted;
        timeToDo = missionPatron.LeftTime;
        textoNotificacao.text = missionPatron.QuestTxt;
        questText.text = missionPatron.QuestTxt;
        timeToAccept = missionPatron.TimeToAcceptQuest;
        print("LoadNotBool " + notificationActive);
        painelNotificacao.SetActive(notificationActive);
        print("PainelActive " + painelNotificacao.activeSelf);
        painelQuest.SetActive(_acceptedQuest);
        makeAnAdvertising.SetActive(buyBtn);
        painelTime.SetActive(_acceptedQuest);
        btnAcceptQuestObject.SetActive(!_acceptedQuest);
        launchAnAdvertising.SetActive(launchBtn);
    }
}