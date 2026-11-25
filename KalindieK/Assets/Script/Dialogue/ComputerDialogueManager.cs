using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComputerDialogueManager : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject painelDialogo;

    [Header("Email (aparece quando o painel abre)")]
    [SerializeField] private GameObject btn1Prefab;
    [SerializeField] private GameObject btn2Prefab;
    [Tooltip("Onde o email aparece. Se ficar vazio, usa o próprio painel.")]
    [SerializeField] private Transform paiDoEmail;

    [Header("Chat")]
    [SerializeField] private Transform contentChat;
    [SerializeField] private GameObject prefabMensagemIA;
    [SerializeField] private GameObject prefabMensagemJogador;

    [Header("Nomes nos balões")]
    [SerializeField] private string nomeJogador = "You";
    [SerializeField] private string nomeIA = "Pete";

    // CORRIGIDO: posicionamento manual dos balões (sem Layout Group)
    [Header("Tamanho e posição dos balões")]
    [Tooltip("Tamanho do Rect Transform do prefab (sem contar o Scale). O Peter(Clone) tinha 489.874 x 63.324")]
    [SerializeField] private float larguraBalao = 490f;
    [SerializeField] private float alturaBalao = 63f;
    [SerializeField] private float margemLateral = 10f;
    [SerializeField] private float margemTopo = 10f;
    [SerializeField] private float espacamento = 10f;
    [Tooltip("Marcado: You fica na direita e Pete na esquerda. Desmarcado: os dois na esquerda.")]
    [SerializeField] private bool jogadorADireita = true;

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

    [Header("Scroll")]
    [SerializeField] private ScrollRect scrollRect;

    private ComputerDialogueSO dialogoAtual;
    private Coroutine respostaCoroutine;
    private GameObject email1;
    private GameObject email2;
    private bool listenersConfigurados;

    // CORRIGIDO: controle da posição dos balões
    private readonly List<GameObject> balloes = new List<GameObject>();
    private float proximoY;

    private void Start()
    {
        ConfigurarBotoes();
        painelDialogo.SetActive(false);
    }

    // Um único lugar que define onde as mensagens nascem
    private Transform PaiMensagens()
    {
        return paiDoEmail != null ? paiDoEmail : contentChat;
    }

    // Garante que os botões funcionem mesmo se o Start ainda não rodou
    private void ConfigurarBotoes()
    {
        if (listenersConfigurados) return;

        // Remove listeners do Inspector e de testes antigos pra não rodar duas vezes
        botaoOpcao1.onClick.RemoveAllListeners();
        botaoOpcao2.onClick.RemoveAllListeners();

        botaoOpcao1.onClick.AddListener(ClicouOpcao1);
        botaoOpcao2.onClick.AddListener(ClicouOpcao2);

        listenersConfigurados = true;
        Debug.Log("Botões de opção configurados");
    }

    // =========================================================
    // ABRIR DIÁLOGO (chame este método ao abrir o painel)
    // =========================================================
    public void AbrirDialogo(ComputerDialogueSO dialogo)
    {
        if (dialogo == null)
        {
            Debug.LogError("ComputerDialogueManager: dialogo está NULL!");
            return;
        }

        if (PaiMensagens() == null || prefabMensagemIA == null)
        {
            Debug.LogError("ComputerDialogueManager: Pai das mensagens (Content Chat / Pai Do Email) ou Prefab Mensagem IA não foi atribuído!");
            return;
        }

        Debug.Log($"SO: {dialogo.name} | msgInicial: '{dialogo.mensagemInicial}' | op1: '{dialogo.opcao1.textoBotao}' | op2: '{dialogo.opcao2.textoBotao}'");

        ConfigurarBotoes();
        PrepararPai();        // CORRIGIDO
        LimparMensagens();    // CORRIGIDO: evita balões duplicados ao reabrir

        dialogoAtual = dialogo;

        painelDialogo.SetActive(true);

        // Cria o email assim que o painel abre
        CriarEmail(dialogo);

        CriarMensagemIA(dialogo.mensagemInicial);
        MostrarOpcoes(dialogo);

        AtualizarLayout();
    }

    // =========================================================
    // EMAIL (prefabs que aparecem ao abrir o painel)
    // =========================================================
    private void CriarEmail(ComputerDialogueSO dialogo)
    {
        // Evita duplicar se abrir o painel mais de uma vez
        DestruirEmail();

        Transform pai = paiDoEmail != null ? paiDoEmail : painelDialogo.transform;

        if (btn2Prefab != null)
        {
            email2 = Instantiate(btn2Prefab, pai);
            email2.SetActive(true);
            PosicionarBalao(email2, false, false); // CORRIGIDO: mantém o tamanho do prefab

            // Troque o campo do SO pelo que deve aparecer no email
            PreencherEmail(email2, dialogo.opcao2.textoBotao);
        }
        else
        {
            Debug.LogWarning("Btn2 Prefab não foi atribuído no Inspector.");
        }

        if (btn1Prefab != null)
        {
            email1 = Instantiate(btn1Prefab, pai);
            email1.SetActive(true);
            PosicionarBalao(email1, false, false); // CORRIGIDO: mantém o tamanho do prefab

            // Troque o campo do SO pelo que deve aparecer no email
            PreencherEmail(email1, dialogo.opcao1.textoBotao);
        }
        else
        {
            Debug.LogWarning("Btn1 Prefab não foi atribuído no Inspector.");
        }

        AtualizarAlturaDoContent();
    }

    private void PreencherEmail(GameObject email, string texto)
    {
        TextMeshProUGUI[] textos = email.GetComponentsInChildren<TextMeshProUGUI>(true);

        Debug.Log($"Email '{email.name}' tem {textos.Length} TMP(s)");
        for (int i = 0; i < textos.Length; i++)
            Debug.Log($"  TMP[{i}] = {textos[i].name}");

        if (textos.Length > 0)
            textos[0].text = texto;
    }

    private void DestruirEmail()
    {
        if (email1 != null) Destroy(email1);
        if (email2 != null) Destroy(email2);

        email1 = null;
        email2 = null;
    }

    // Atualiza texto dos botões e liga eles
    private void MostrarOpcoes(ComputerDialogueSO dialogo)
    {
        textoBotao1.text = dialogo.opcao1.textoBotao;
        textoBotao2.text = dialogo.opcao2.textoBotao;

        botaoOpcao1.gameObject.SetActive(true);
        botaoOpcao2.gameObject.SetActive(true);

        botaoOpcao1.interactable = true;
        botaoOpcao2.interactable = true;

        // Garante que o clique consegue chegar nos botões
        if (botaoOpcao1.targetGraphic != null) botaoOpcao1.targetGraphic.raycastTarget = true;
        if (botaoOpcao2.targetGraphic != null) botaoOpcao2.targetGraphic.raycastTarget = true;

        // Garante que os botões ficam na frente de tudo dentro do painel
        botaoOpcao1.transform.SetAsLastSibling();
        botaoOpcao2.transform.SetAsLastSibling();

        if (UnityEngine.EventSystems.EventSystem.current == null)
            Debug.LogError("Não existe EventSystem na cena! Sem ele nenhum botão recebe clique.");
    }

    // =========================================================
    // CLIQUES
    // =========================================================
    private void ClicouOpcao1()
    {
        Debug.Log("CLICOU OPCAO 1");
        if (dialogoAtual == null)
        {
            Debug.LogError("dialogoAtual é NULL: o AbrirDialogo nunca foi chamado (ou foi chamado sem diálogo). Confira o PainelEmailAbrir no PanelEmail.");
            return;
        }
        EscolherOpcao(dialogoAtual.opcao1);
    }

    private void ClicouOpcao2()
    {
        Debug.Log("CLICOU OPCAO 2");
        if (dialogoAtual == null)
        {
            Debug.LogError("dialogoAtual é NULL: o AbrirDialogo nunca foi chamado (ou foi chamado sem diálogo). Confira o PainelEmailAbrir no PanelEmail.");
            return;
        }
        EscolherOpcao(dialogoAtual.opcao2);
    }

    // =========================================================
    // ESCOLHER OPÇÃO
    // =========================================================
    private void EscolherOpcao(ComputerDialogueSO.Opcao opcao)
    {
        if (dialogoAtual == null) return;

        Debug.Log("ESCOLHEU -> botao: '" + opcao.textoBotao + "' | resposta: '" + opcao.resposta + "'");

        botaoOpcao1.interactable = false;
        botaoOpcao2.interactable = false;

        CriarMensagemJogador(opcao.textoBotao);

        botaoOpcao1.gameObject.SetActive(false);
        botaoOpcao2.gameObject.SetActive(false);

        if (respostaCoroutine != null)
            StopCoroutine(respostaCoroutine);

        respostaCoroutine = StartCoroutine(MostrarResposta(opcao));
    }

    // =========================================================
    // RESPOSTA DA IA (typewriter)
    // =========================================================
    private IEnumerator MostrarResposta(ComputerDialogueSO.Opcao opcao)
    {
        TextMeshProUGUI textoIA = CriarMensagemIA("");

        if (textoIA == null)
        {
            yield break;
        }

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

        respostaCoroutine = null;

        if (opcao.proximoDialogo != null)
        {
            yield return new WaitForSeconds(0.3f);
            AbrirProximoDialogoSemApagar(opcao.proximoDialogo);
        }
    }

    // =========================================================
    // PRÓXIMO DIÁLOGO (mantém o histórico do chat)
    // =========================================================
    private void AbrirProximoDialogoSemApagar(ComputerDialogueSO proximo)
    {
        if (proximo == null) return;

        dialogoAtual = proximo;

        CriarMensagemIA(proximo.mensagemInicial);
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
        {
            return null;
        }

        GameObject objeto = Instantiate(prefabMensagemIA, pai, false);
        objeto.SetActive(true);

        TextMeshProUGUI tmp = PegarTextoDaMensagem(objeto, nomeIA);

        if (tmp == null)
        {
            Destroy(objeto);
            return null;
        }

        PosicionarBalao(objeto, false, true); // CORRIGIDO: IA sempre na esquerda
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
    // CRIAR MENSAGEM JOGADOR
    // =========================================================
    private TextMeshProUGUI CriarMensagemJogador(string texto)
    {
        Transform pai = PaiMensagens();

        if (prefabMensagemJogador == null || pai == null)
        {
            return null;
        }

        GameObject objeto = Instantiate(prefabMensagemJogador, pai, false);
        objeto.SetActive(true);

        TextMeshProUGUI tmp = PegarTextoDaMensagem(objeto, nomeJogador);

        if (tmp == null)
        {
            Destroy(objeto);
            return null;
        }

        PosicionarBalao(objeto, jogadorADireita, true); // CORRIGIDO
        balloes.Add(objeto);

        PrepararMensagem(objeto, tmp);

        tmp.text = texto;

        AtualizarLayout();
        return tmp;
    }

    // Acha o TMP da mensagem dentro do balão.
    // Se o prefab tem mais de um TMP: o primeiro é o rótulo (nome) e o último é a mensagem.
    private TextMeshProUGUI PegarTextoDaMensagem(GameObject objeto, string nome)
    {
        TextMeshProUGUI[] todos = objeto.GetComponentsInChildren<TextMeshProUGUI>(true);

        if (todos.Length == 0) return null;

        string lista = "";
        for (int i = 0; i < todos.Length; i++)
            lista += $"[{i}] {todos[i].name}  ";
        Debug.Log($"Balão '{objeto.name}' TMPs: {lista}");

        if (todos.Length > 1)
        {
            todos[0].text = nome;
            return todos[todos.Length - 1];
        }

        return todos[0];
    }

    // =========================================================
    // CORRIGIDO: NOVO. Posiciona o balão manualmente.
    // - Âncora no canto superior esquerdo ou direito
    // - Tamanho fixo (sem ninguém redimensionar por dentro)
    // - Mantém o Scale do prefab (0.5)
    // =========================================================
    private void PosicionarBalao(GameObject objeto, bool direita, bool forcarTamanho)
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
            rt.sizeDelta = new Vector2(larguraBalao, alturaBalao);
            altura = alturaBalao;
        }
        else
        {
            // email: mantém o tamanho do prefab
            altura = rt.sizeDelta.y > 1f ? rt.sizeDelta.y : alturaBalao;
        }

        float margem = direita ? -margemLateral : margemLateral;
        rt.anchoredPosition = new Vector2(margem, -proximoY);

        float escala = Mathf.Abs(rt.localScale.y) > 0.001f ? rt.localScale.y : 1f;
        proximoY += altura * escala + espacamento;

        AtualizarAlturaDoContent();
    }

    // =========================================================
    // CORRIGIDO: prepara o pai (desliga layouts que brigariam com o posicionamento manual)
    // =========================================================
    private void PrepararPai()
    {
        Transform pai = PaiMensagens();
        if (pai == null) return;

        LayoutGroup lg = pai.GetComponent<LayoutGroup>();
        if (lg != null) lg.enabled = false;

        ContentSizeFitter csf = pai.GetComponent<ContentSizeFitter>();
        if (csf != null) csf.enabled = false;

        // Âncora no topo, esticada na largura, pra o conteúdo crescer pra baixo
        RectTransform rt = pai as RectTransform;
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
        }
    }

    private void LimparMensagens()
    {
        for (int i = 0; i < balloes.Count; i++)
            if (balloes[i] != null) Destroy(balloes[i]);

        balloes.Clear();
        proximoY = margemTopo;
    }

    // Se o pai for o Content do ScrollRect, ajusta a altura pra rolagem funcionar
    private void AtualizarAlturaDoContent()
    {
        RectTransform rt = PaiMensagens() as RectTransform;
        if (rt == null || scrollRect == null || scrollRect.content != rt) return;

        rt.sizeDelta = new Vector2(rt.sizeDelta.x, proximoY + margemTopo);
    }

    // Só ajusta a quebra de linha, não mexe no visual do prefab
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
    // ATUALIZAR LAYOUT + SCROLL PRA BAIXO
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
}