using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueEmail
{
    public bool newGame = true;
    public int emailCount;
    public DialogueEmail(bool newGame, int emailCount)
    {
        this.newGame = newGame;
        this.emailCount = emailCount;
    }
    public bool NewGame { get => newGame; }
    public int PostCount { get => emailCount; }
}

public class ComputerDialogueManager : MonoBehaviour
{
    // Disparado quando um diálogo termina (última resposta, sem próximo diálogo)
    public event System.Action OnDialogoConcluido;
    public bool PainelAberto => painelDialogo != null && painelDialogo.activeSelf;

    [Header("SaveSystem")]
    [SerializeField] private PostsMoneyScriptableObjects _config;
    private int emailCount;

    [Header("Load")]
    [Tooltip("Primeiro diálogo da cadeia (o mesmo que você passa no AbrirDialogo na 1ª vez).")]
    [SerializeField] private ComputerDialogueSO dialogoInicial;

    [Header("Painel")]
    [SerializeField] private GameObject painelDialogo;

    [Header("Email")]
    [SerializeField] private GameObject btn1Prefab;
    [Tooltip("Onde o email aparece. Se ficar vazio, usa o próprio painel.")]
    [SerializeField] private Transform paiDoEmail;

    [Header("Chat")]
    [SerializeField] private Transform contentChat;
    [SerializeField] private GameObject prefabMensagemIA;
    [SerializeField] private GameObject prefabMensagemJogador;

    [Header("Nomes nos balões")]
    [SerializeField] private string nomeJogador = "You";
    [SerializeField] private string nomeIA = "Pete";

    [Header("Tamanho e posição dos balões")]
    [SerializeField] private float larguraBalao = 490f;
    [SerializeField] private float alturaBalao = 63f;
    [SerializeField] private float margemLateral = 10f;
    [SerializeField] private float margemTopo = 10f;
    [SerializeField] private float espacamento = 10f;
    [SerializeField] private bool jogadorADireita = true;

    [Header("Imagem enviada pelo Pete")]
    [SerializeField] private float larguraMaxImagem = 400f;
    [SerializeField] private float alturaMaxImagem = 250f;
    [SerializeField] private float espacoNome = 28f;
    [SerializeField] private float paddingImagem = 10f;

    [Header("Botão")]
    [SerializeField] private Button botaoOpcao1;
    [SerializeField] private TextMeshProUGUI textoBotao1;

    [Header("Typewriter")]
    [SerializeField] private float velocidadeTexto = 0.03f;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somLetra;

    [Header("Scroll")]
    [SerializeField] private ScrollRect scrollRect;

    private ComputerDialogueSO dialogoAtual;
    private Coroutine respostaCoroutine;
    private GameObject email1;
    private bool listenersConfigurados;

    // Controle do estado restaurado pelo Load
    private bool estadoRestaurado;
    private ComputerDialogueSO raizRestaurada;

    private readonly List<GameObject> balloes = new List<GameObject>();
    private float proximoY;

    private void Start()
    {
        ConfigurarBotoes();
        painelDialogo.SetActive(false);
    }

    private Transform PaiMensagens()
    {
        return paiDoEmail != null ? paiDoEmail : contentChat;
    }

    private void ConfigurarBotoes()
    {
        if (listenersConfigurados) return;

        botaoOpcao1.onClick.RemoveAllListeners();
        botaoOpcao1.onClick.AddListener(ClicouOpcao1);

        listenersConfigurados = true;
    }

    // =========================================================
    // ABRIR DIÁLOGO
    // =========================================================

    public void AbrirDialogo(ComputerDialogueSO dialogo)
    {
        if (dialogo == null)
        {
            return;
        }

        if (PaiMensagens() == null || prefabMensagemIA == null)
        {
            return;
        }

        // Já foi restaurado pelo Load: só mostra o painel, sem apagar nada
        if (estadoRestaurado && dialogo == raizRestaurada)
        {
            painelDialogo.SetActive(true);
            AtualizarLayout();
            return;
        }
        estadoRestaurado = false;

        ConfigurarBotoes();
        PrepararPai();
        LimparMensagens();

        dialogoAtual = dialogo;

        painelDialogo.SetActive(true);

        CriarEmail(dialogo);

        CriarMensagemIA(dialogo.mensagemInicial);
        CriarImagemPete(dialogo.imagemInicial);

        MostrarOpcoes(dialogo);

        AtualizarLayout();
    }

    // =========================================================
    // EMAIL
    // =========================================================

    private void CriarEmail(ComputerDialogueSO dialogo)
    {
        DestruirEmail();

        Transform pai = paiDoEmail != null ? paiDoEmail : painelDialogo.transform;

        if (btn1Prefab != null)
        {
            email1 = Instantiate(btn1Prefab, pai);
            email1.SetActive(true);

            PosicionarBalao(email1, false, false);

            PreencherEmail(email1, dialogo.opcao1.textoBotao);
        }
        AtualizarAlturaDoContent();
    }

    private void PreencherEmail(GameObject email, string texto)
    {
        TextMeshProUGUI[] textos = email.GetComponentsInChildren<TextMeshProUGUI>(true);

        if (textos.Length > 0)
            textos[0].text = texto;
    }

    private void DestruirEmail()
    {
        if (email1 != null)
            Destroy(email1);

        email1 = null;
    }

    // =========================================================
    // MOSTRAR OPÇÃO
    // =========================================================

    private void MostrarOpcoes(ComputerDialogueSO dialogo)
    {
        textoBotao1.text = dialogo.opcao1.textoBotao;

        botaoOpcao1.gameObject.SetActive(true);
        botaoOpcao1.interactable = true;

        if (botaoOpcao1.targetGraphic != null)
            botaoOpcao1.targetGraphic.raycastTarget = true;

        botaoOpcao1.transform.SetAsLastSibling();
    }

    // =========================================================
    // CLIQUE
    // =========================================================

    private void ClicouOpcao1()
    {
        Debug.Log("CLICOU OPCAO 1");

        if (dialogoAtual == null)
        {
            return;
        }

        EscolherOpcao(dialogoAtual.opcao1);
    }

    // =========================================================
    // ESCOLHER OPÇÃO
    // =========================================================

    private void EscolherOpcao(ComputerDialogueSO.Opcao opcao)
    {
        if (dialogoAtual == null) return;
        emailCount++;
        SaveEmail();

        botaoOpcao1.interactable = false;

        CriarMensagemJogador(opcao.textoBotao);

        botaoOpcao1.gameObject.SetActive(false);

        if (respostaCoroutine != null)
            StopCoroutine(respostaCoroutine);

        respostaCoroutine = StartCoroutine(MostrarResposta(opcao));
    }

    // =========================================================
    // RESPOSTA DA IA
    // =========================================================

    private IEnumerator MostrarResposta(ComputerDialogueSO.Opcao opcao)
    {
        TextMeshProUGUI textoIA = CriarMensagemIA("");

        if (textoIA == null)
            yield break;

        if (opcao.audioResposta != null && audioSource != null)
            audioSource.PlayOneShot(opcao.audioResposta);

        int contador = 0;
        string resposta = opcao.resposta ?? "";

        foreach (char letra in resposta)
        {
            textoIA.text += letra;

            if (char.IsLetterOrDigit(letra))
            {
                contador++;

                if (contador == 1 || contador % 3 == 0)
                {
                    if (somLetra != null && audioSource != null)
                        audioSource.PlayOneShot(somLetra);
                }
            }

            AtualizarLayout();

            yield return new WaitForSeconds(velocidadeTexto);
        }

        if (opcao.imagemResposta != null)
        {
            yield return new WaitForSeconds(0.3f);
            CriarImagemPete(opcao.imagemResposta);
        }

        respostaCoroutine = null;

        if (opcao.proximoDialogo != null)
        {
            yield return new WaitForSeconds(0.3f);
            AbrirProximoDialogoSemApagar(opcao.proximoDialogo);
        }
        else
        {
            // não tem próximo diálogo: esse diálogo terminou
            OnDialogoConcluido?.Invoke();
        }
    }

    // =========================================================
    // PRÓXIMO DIÁLOGO
    // =========================================================

    private void AbrirProximoDialogoSemApagar(ComputerDialogueSO proximo)
    {
        if (proximo == null) return;

        dialogoAtual = proximo;

        CriarMensagemIA(proximo.mensagemInicial);
        CriarImagemPete(proximo.imagemInicial);

        MostrarOpcoes(proximo);

        AtualizarLayout();
    }

    // =========================================================
    // CRIAR MENSAGEM IA
    // =========================================================

    private TextMeshProUGUI CriarMensagemIA(string texto)
    {
        Transform pai = PaiMensagens();

        if (prefabMensagemIA == null || pai == null)
            return null;

        GameObject objeto = Instantiate(prefabMensagemIA, pai, false);
        objeto.SetActive(true);

        TextMeshProUGUI tmp = PegarTextoDaMensagem(objeto, nomeIA);

        if (tmp == null)
        {
            Destroy(objeto);
            return null;
        }

        PosicionarBalao(objeto, false, true);
        balloes.Add(objeto);

        PrepararMensagem(objeto, tmp);

        tmp.gameObject.SetActive(true);
        tmp.text = texto;

        Color cor = tmp.color;
        cor.a = 1f;
        tmp.color = cor;

        AtualizarLayout();

        return tmp;
    }

    // =========================================================
    // IMAGEM ENVIADA PELO PETE
    // =========================================================

    private void CriarImagemPete(Sprite sprite)
    {
        Transform pai = PaiMensagens();

        if (sprite == null || pai == null || prefabMensagemIA == null)
            return;

        GameObject balao = Instantiate(prefabMensagemIA, pai, false);
        balao.SetActive(true);

        TextMeshProUGUI[] textos = balao.GetComponentsInChildren<TextMeshProUGUI>(true);

        if (textos.Length > 0)
            textos[0].text = nomeIA;

        for (int i = 1; i < textos.Length; i++)
            textos[i].gameObject.SetActive(false);

        float maxLargura = Mathf.Min(larguraMaxImagem, larguraBalao - 2f * paddingImagem);

        float fator = Mathf.Min(
            maxLargura / sprite.rect.width,
            alturaMaxImagem / sprite.rect.height
        );

        float imgLargura = sprite.rect.width * fator;
        float imgAltura = sprite.rect.height * fator;

        float alturaTotal = espacoNome + imgAltura + paddingImagem;

        PosicionarBalao(balao, false, true, alturaTotal);

        balloes.Add(balao);

        GameObject objImg = new GameObject("ImagemPete", typeof(RectTransform), typeof(Image));

        objImg.transform.SetParent(balao.transform, false);

        RectTransform rt = objImg.GetComponent<RectTransform>();

        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);

        rt.sizeDelta = new Vector2(imgLargura, imgAltura);
        rt.anchoredPosition = new Vector2(paddingImagem, -espacoNome);

        Image img = objImg.GetComponent<Image>();

        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;

        AtualizarLayout();
    }

    // =========================================================
    // CRIAR MENSAGEM JOGADOR
    // =========================================================

    private TextMeshProUGUI CriarMensagemJogador(string texto)
    {
        Transform pai = PaiMensagens();

        if (prefabMensagemJogador == null || pai == null)
            return null;

        GameObject objeto = Instantiate(prefabMensagemJogador, pai, false);
        objeto.SetActive(true);

        TextMeshProUGUI tmp = PegarTextoDaMensagem(objeto, nomeJogador);

        if (tmp == null)
        {
            Destroy(objeto);
            return null;
        }

        PosicionarBalao(objeto, jogadorADireita, true);

        balloes.Add(objeto);

        PrepararMensagem(objeto, tmp);

        tmp.text = texto;

        AtualizarLayout();

        return tmp;
    }

    // =========================================================
    // PEGAR TEXTO DA MENSAGEM
    // =========================================================

    private TextMeshProUGUI PegarTextoDaMensagem(GameObject objeto, string nome)
    {
        TextMeshProUGUI[] todos = objeto.GetComponentsInChildren<TextMeshProUGUI>(true);

        if (todos.Length == 0)
            return null;

        if (todos.Length > 1)
        {
            todos[0].text = nome;
            return todos[todos.Length - 1];
        }

        return todos[0];
    }

    // =========================================================
    // POSICIONAR BALÃO
    // =========================================================

    private void PosicionarBalao(GameObject objeto, bool direita, bool forcarTamanho, float alturaCustom = 0f)
    {
        RectTransform rt = objeto.transform as RectTransform;

        if (rt == null) return;

        float x = direita ? 1f : 0f;

        rt.anchorMin = new Vector2(x, 1f);
        rt.anchorMax = new Vector2(x, 1f);
        rt.pivot = new Vector2(x, 1f);

        float altura;

        if (forcarTamanho)
        {
            altura = alturaCustom > 0f ? alturaCustom : alturaBalao;
            rt.sizeDelta = new Vector2(larguraBalao, altura);
        }
        else
        {
            altura = rt.sizeDelta.y > 1f ? rt.sizeDelta.y : alturaBalao;
        }

        float margem = direita ? -margemLateral : margemLateral;

        rt.anchoredPosition = new Vector2(margem, -proximoY);

        float escala = Mathf.Abs(rt.localScale.y) > 0.001f ? rt.localScale.y : 1f;

        proximoY += altura * escala + espacamento;

        AtualizarAlturaDoContent();
    }

    // =========================================================
    // PREPARAR PAI
    // =========================================================

    private void PrepararPai()
    {
        Transform pai = PaiMensagens();

        if (pai == null) return;

        LayoutGroup lg = pai.GetComponent<LayoutGroup>();

        if (lg != null)
            lg.enabled = false;

        ContentSizeFitter csf = pai.GetComponent<ContentSizeFitter>();

        if (csf != null)
            csf.enabled = false;

        RectTransform rt = pai as RectTransform;

        if (rt != null)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
        }
    }

    // =========================================================
    // LIMPAR MENSAGENS
    // =========================================================

    private void LimparMensagens()
    {
        for (int i = 0; i < balloes.Count; i++)
        {
            if (balloes[i] != null)
                Destroy(balloes[i]);
        }

        balloes.Clear();

        proximoY = margemTopo;
    }

    // =========================================================
    // ALTURA DO CONTENT
    // =========================================================

    private void AtualizarAlturaDoContent()
    {
        RectTransform rt = PaiMensagens() as RectTransform;

        if (rt == null || scrollRect == null || scrollRect.content != rt)
            return;

        rt.sizeDelta = new Vector2(rt.sizeDelta.x, proximoY + margemTopo);
    }

    // =========================================================
    // PREPARAR MENSAGEM
    // =========================================================

    private void PrepararMensagem(GameObject objeto, TextMeshProUGUI tmp)
    {
        tmp.textWrappingMode = TextWrappingModes.Normal;
    }

    // =========================================================
    // LIMPAR CHAT
    // =========================================================

    public void LimparChat()
    {
        LimparMensagens();

        if (contentChat == null) return;

        for (int i = contentChat.childCount - 1; i >= 0; i--)
            Destroy(contentChat.GetChild(i).gameObject);
    }

    // =========================================================
    // ATUALIZAR LAYOUT
    // =========================================================

    private void AtualizarLayout()
    {
        Canvas.ForceUpdateCanvases();

        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 0f;
    }

    // =========================================================
    // FECHAR
    // =========================================================

    public void FecharDialogo()
    {
        if (respostaCoroutine != null)
        {
            StopCoroutine(respostaCoroutine);
            respostaCoroutine = null;
        }

        DestruirEmail();

        painelDialogo.SetActive(false);
    }

    // =========================================================
    // SAVE / LOAD
    // =========================================================

    private void SaveEmail()
    {
        DialogueEmail dialogueEmail = new DialogueEmail(_config.newGame, emailCount);
        string json = JsonUtility.ToJson(dialogueEmail);
        string path = Application.persistentDataPath + "/email.json";
        File.WriteAllText(path, json);
    }

    public void LoadEmail()
    {
        LoadEmail(dialogoInicial);
    }

    public void LoadEmail(ComputerDialogueSO inicial)
    {
        string path = Application.persistentDataPath + "/email.json";

        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        DialogueEmail dialogueEmail = JsonUtility.FromJson<DialogueEmail>(json);

        _config.newGameEmail = dialogueEmail.newGame;
        emailCount = dialogueEmail.emailCount;

        // Nenhum email respondido ainda: o AbrirDialogo normal cuida de tudo
        if (emailCount <= 0 || inicial == null) return;

        RestaurarDialogos(inicial, emailCount);
    }

    private void RestaurarDialogos(ComputerDialogueSO inicial, int quantidade)
    {
        if (PaiMensagens() == null || prefabMensagemIA == null) return;

        ConfigurarBotoes();
        PrepararPai();
        LimparMensagens();
        DestruirEmail();

        dialogoAtual = inicial;

        // Começo da conversa (igual ao AbrirDialogo)
        CriarEmail(inicial);
        CriarMensagemIA(inicial.mensagemInicial);
        CriarImagemPete(inicial.imagemInicial);

        bool concluido = false;

        // Reproduz instantaneamente cada resposta já dada
        for (int i = 0; i < quantidade; i++)
        {
            ComputerDialogueSO.Opcao opcao = dialogoAtual.opcao1;

            CriarMensagemJogador(opcao.textoBotao);      // balão do jogador
            CriarMensagemIA(opcao.resposta ?? "");       // resposta completa, sem typewriter
            CriarImagemPete(opcao.imagemResposta);       // ignora se for null

            if (opcao.proximoDialogo != null)
            {
                dialogoAtual = opcao.proximoDialogo;

                CriarMensagemIA(dialogoAtual.mensagemInicial);
                CriarImagemPete(dialogoAtual.imagemInicial);
            }
            else
            {
                // a cadeia acabou aqui
                concluido = true;
                break;
            }
        }

        if (concluido)
        {
            botaoOpcao1.gameObject.SetActive(false);
        }
        else
        {
            // parou num diálogo que ainda precisa de resposta: mostra o botão
            MostrarOpcoes(dialogoAtual);
        }

        estadoRestaurado = true;
        raizRestaurada = inicial;

        AtualizarLayout();
    }
}