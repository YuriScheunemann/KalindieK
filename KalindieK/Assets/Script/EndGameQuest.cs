using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;
using System.IO;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class LastQuest
{
    public float dinheiroAtual;
    public int empregadosAtual;
    public int postsAtual;
    public bool questActived;
    public bool _newGame = true;
    public LastQuest(float dinheiroAtual, int empregadosAtual, int postsAtual, bool questActived, bool newGame)
    {
        this.dinheiroAtual = dinheiroAtual;
        this.empregadosAtual = empregadosAtual;
        this.postsAtual = postsAtual;
        this.questActived = questActived;
        _newGame = newGame;
    }
    public float MoneyAtualizated { get => dinheiroAtual; }
    public int MoneyInBank { get => empregadosAtual; }
    public int MoneyWinPerButtonMax { get => postsAtual; }
    public bool QuestActived { get => questActived; }
    public bool NewGame { get => _newGame; }
}

public class EndGameQuest : MonoBehaviour
{
    [Header("Requisitos")]
    public int postsNecessarios = 10;
    public float dinheiroNecessario = 1500f;
    public int empregadosNecessarios = 15;

    [Header("Ativação da Quest")]
    public ComputerDialogueManager dialogueManager;
    [Tooltip("Quantos diálogos precisam terminar para a quest aparecer")]
    public int dialogosNecessarios = 1;

    [Header("Referências")]
    public Empregado empregado;
    public MoneyManager moneyManager;
    [SerializeField] private PostsMoneyScriptableObjects _config;
    public Button botaoFinal;

    [Header("Painel")]
    public RectTransform painel;
    public CanvasGroup painelCanvasGroup;   // opcional, só pro fade
    private GameObject _painelGameObject;
    public Button botaoFechar;
    public Button botaoAbrir;               // fica fora do painel
    public float duracaoAnimacao = 0.4f;
    public float margemFora = 50f;

    [Header("Textos de Progresso")]
    public TextMeshProUGUI textoDinheiro;
    public TextMeshProUGUI textoEmpregados;
    public TextMeshProUGUI textoPosts;

    [Header("Cores")]
    public Color corIncompleto = Color.white;
    public Color corCompleto = Color.green;

    [Header("Cena")]
    public string nomeCenaCutscene = "Cutscene";

    private bool liberado = false;
    private bool _questActive = false;
    private int dialogosConcluidos = 0;
    private Vector2 posicaoAberta;
    private Vector2 posicaoFechada;
    private Tween tweenPainel;

    [Header("ActualValues")]
    float dinheiroAtual;
    int empregadosAtual;
    int postsAtual;
    bool _canSave = true;
    void Start()
    {
        _painelGameObject = painel.gameObject;
        if (File.Exists(Application.persistentDataPath + "/quest.json"))
            LoadQuest();
        else
        {
            _questActive = false;
            _config.newGameQuest = false;
            _painelGameObject.SetActive(false);
        }


        if (botaoFinal != null)
        {
            botaoFinal.gameObject.SetActive(false);
            botaoFinal.onClick.AddListener(IrParaCutscene);
        }

        if (painel != null)
        {
            // posição que você deixou no editor = posição "aberta"
            posicaoAberta = painel.anchoredPosition;
            posicaoFechada = posicaoAberta + new Vector2(painel.rect.width + margemFora, 0f);
        }

        if (botaoFechar != null)
            botaoFechar.onClick.AddListener(FecharPainel);

        if (botaoAbrir != null)
        {
            botaoAbrir.onClick.AddListener(AbrirPainel);
            botaoAbrir.gameObject.SetActive(false);
        }

        if (dialogueManager != null)
            dialogueManager.OnDialogoConcluido += AoConcluirDialogo;
        else
            Debug.LogWarning("EndGameQuest: dialogueManager não foi atribuído!");
    }

    void OnDestroy()
    {
        tweenPainel?.Kill();

        if (dialogueManager != null)
            dialogueManager.OnDialogoConcluido -= AoConcluirDialogo;
    }

    void AoConcluirDialogo()
    {
        dialogosConcluidos++;

        if (!_questActive && dialogosConcluidos >= dialogosNecessarios)
            AtivarQuest();
    }

    void AtivarQuest()
    {
        _questActive = true;
        AbrirPainel(); // já aparece deslizando; o botão de abrir só surge depois de fechar
    }

    public void AbrirPainel()
    {
        if (painel == null) return;

        tweenPainel?.Kill();

        if (botaoAbrir != null)
            botaoAbrir.gameObject.SetActive(false);

        painel.gameObject.SetActive(true);
        painel.anchoredPosition = posicaoFechada;

        if (painelCanvasGroup != null)
        {
            painelCanvasGroup.alpha = 0f;
            painelCanvasGroup.interactable = true;
            painelCanvasGroup.blocksRaycasts = true;
        }

        Sequence seq = DOTween.Sequence().SetUpdate(true);
        seq.Join(painel.DOAnchorPos(posicaoAberta, duracaoAnimacao).SetEase(Ease.OutCubic));

        if (painelCanvasGroup != null)
            seq.Join(painelCanvasGroup.DOFade(1f, duracaoAnimacao));

        tweenPainel = seq;
    }

    public void FecharPainel()
    {
        if (painel == null) return;

        tweenPainel?.Kill();

        if (painelCanvasGroup != null)
        {
            painelCanvasGroup.interactable = false;
            painelCanvasGroup.blocksRaycasts = false;
        }

        Sequence seq = DOTween.Sequence().SetUpdate(true);
        seq.Join(painel.DOAnchorPos(posicaoFechada, duracaoAnimacao).SetEase(Ease.InCubic));

        if (painelCanvasGroup != null)
            seq.Join(painelCanvasGroup.DOFade(0f, duracaoAnimacao));

        seq.OnComplete(() =>
        {
            // painel.gameObject.SetActive(false);

            if (botaoAbrir != null)
                botaoAbrir.gameObject.SetActive(true);
        });

        tweenPainel = seq;
    }

    void Update()
    {
        // só roda depois que os diálogos terminarem
        if (_canSave)
            StartCoroutine(saveCooldown());

        if (!_questActive) return;

        dinheiroAtual = _config.moneyAtualizated;

        empregadosAtual = empregado != null
           ? empregado.totalEmployees : 0;

        postsAtual = GameController.Instance != null
           ? GameController.Instance.postCount : 0;

        AtualizarTexto(textoDinheiro, "Dinheiro",
            $"${dinheiroAtual:F0}/{dinheiroNecessario:F0}",
            dinheiroAtual >= dinheiroNecessario);

        AtualizarTexto(textoEmpregados, "Propagandas",
            $"{empregadosAtual}/{empregadosNecessarios}",
            empregadosAtual >= empregadosNecessarios);

        AtualizarTexto(textoPosts, "Posts",
            $"{postsAtual}/{postsNecessarios}",
            postsAtual >= postsNecessarios);

        if (liberado) return;

        if (dinheiroAtual >= dinheiroNecessario &&
            empregadosAtual >= empregadosNecessarios &&
            postsAtual >= postsNecessarios)
        {
            liberado = true; // trava: o botão não some se o player gastar dinheiro depois

            if (botaoFinal != null)
                botaoFinal.gameObject.SetActive(true);

            Debug.Log("Condições do final cumpridas!");
        }
    }

    void AtualizarTexto(TextMeshProUGUI texto, string titulo, string valor, bool completo)
    {
        if (texto == null) return;

        texto.text = $"{titulo}: {valor}";
        texto.color = completo ? corCompleto : corIncompleto;
    }

    void IrParaCutscene()
    {
        SceneManager.LoadScene(nomeCenaCutscene);
    }
    private void SaveQuest()
    {
        LastQuest lastQuest = new LastQuest(dinheiroAtual, empregadosAtual, postsAtual, _questActive, _config.newGameQuest);
        string json = JsonUtility.ToJson(lastQuest);
        string path = Application.persistentDataPath + "/quest.json";
        File.WriteAllText(path, json);
    }
    private void LoadQuest()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/quest.json");
        LastQuest lastQuest = JsonUtility.FromJson<LastQuest>(json);
        if (lastQuest.questActived)
        {
            _questActive = true;
            _painelGameObject.SetActive(true);
        }
        dinheiroAtual = lastQuest.dinheiroAtual;
        empregadosAtual = lastQuest.empregadosAtual;
        postsAtual = lastQuest.postsAtual;
        _config.newGameQuest = lastQuest._newGame;
    }
    private IEnumerator saveCooldown()
    {
        bool _canSavewIE = false;
        _canSave = _canSavewIE;
        SaveQuest();
        yield return new WaitForSeconds(5f);
        _canSavewIE = true;
        _canSave = _canSavewIE;
    }
}