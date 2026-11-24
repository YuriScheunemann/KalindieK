using System.Collections;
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

    private void Start()
    {
        ConfigurarBotoes();
        painelDialogo.SetActive(false);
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

        if (contentChat == null || prefabMensagemIA == null)
        {
            Debug.LogError("ComputerDialogueManager: Content Chat ou Prefab Mensagem IA não foi atribuído!");
            return;
        }

        ConfigurarBotoes();
        GarantirLayoutDoContent();

        dialogoAtual = dialogo;

        painelDialogo.SetActive(true);

        // Cria o email assim que o painel abre
        CriarEmail();

        CriarMensagemIA(dialogo.mensagemInicial);
        MostrarOpcoes(dialogo);

        AtualizarLayout();
    }

    // =========================================================
    // EMAIL (prefabs que aparecem ao abrir o painel)
    // =========================================================
    private void CriarEmail()
    {
        // Evita duplicar se abrir o painel mais de uma vez
        DestruirEmail();

        Transform pai = paiDoEmail != null ? paiDoEmail : painelDialogo.transform;

        if (btn2Prefab != null)
        {
            email2 = Instantiate(btn2Prefab, pai, false);
            email2.transform.localScale = Vector3.one;
            email2.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Btn2 Prefab não foi atribuído no Inspector.");
        }

        if (btn1Prefab != null)
        {
            email1 = Instantiate(btn1Prefab, pai, false);
            email1.transform.localScale = Vector3.one;
            email1.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Btn1 Prefab não foi atribuído no Inspector.");
        }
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
            Debug.LogError("CHAT: Não encontrou o TMP da mensagem IA!");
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
        if (prefabMensagemIA == null || contentChat == null)
        {
            Debug.LogError("Prefab Mensagem IA ou Content Chat está NULL!");
            return null;
        }

        GameObject objeto = Instantiate(prefabMensagemIA, contentChat, false);
        objeto.transform.localScale = Vector3.one;
        objeto.SetActive(true);
        objeto.transform.SetAsLastSibling();

        TextMeshProUGUI tmp = objeto.GetComponentInChildren<TextMeshProUGUI>(true);

        if (tmp == null)
        {
            Debug.LogError("O prefab da mensagem IA não possui TextMeshProUGUI!");
            Destroy(objeto);
            return null;
        }

        PrepararMensagem(objeto, tmp);

        tmp.gameObject.SetActive(true);
        tmp.text = texto;

        Color cor = tmp.color;
        cor.a = 1f;
        tmp.color = cor;

        AtualizarLayout();

        Debug.Log("MSG IA criada. Filhos no ContentChat: " + contentChat.childCount);

        return tmp;
    }

    // =========================================================
    // CRIAR MENSAGEM JOGADOR
    // =========================================================
    private TextMeshProUGUI CriarMensagemJogador(string texto)
    {
        if (prefabMensagemJogador == null || contentChat == null)
        {
            Debug.LogError("Prefab Mensagem Jogador ou Content Chat está NULL!");
            return null;
        }

        GameObject objeto = Instantiate(prefabMensagemJogador, contentChat, false);
        objeto.transform.localScale = Vector3.one;
        objeto.SetActive(true);
        objeto.transform.SetAsLastSibling();

        TextMeshProUGUI tmp = objeto.GetComponentInChildren<TextMeshProUGUI>(true);

        if (tmp == null)
        {
            Debug.LogError("O prefab do jogador não possui TextMeshProUGUI!");
            Destroy(objeto);
            return null;
        }

        PrepararMensagem(objeto, tmp);

        tmp.text = texto;

        AtualizarLayout();

        Debug.Log("MSG JOGADOR criada: '" + texto + "' | Filhos no ContentChat: " + contentChat.childCount);

        return tmp;
    }

    // =========================================================
    // GARANTE QUE O CONTENT TEM LAYOUT (mensagens empilham e crescem)
    // =========================================================
    private void GarantirLayoutDoContent()
    {
        if (contentChat == null) return;

        if (contentChat.GetComponent<LayoutGroup>() == null)
        {
            VerticalLayoutGroup vlg = contentChat.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.spacing = 10;
            vlg.padding = new RectOffset(10, 10, 10, 10);

            RectTransform rt = contentChat as RectTransform;
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(1, 1);
                rt.pivot = new Vector2(0.5f, 1);
            }
        }

        if (contentChat.GetComponent<ContentSizeFitter>() == null)
        {
            ContentSizeFitter csf = contentChat.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    // =========================================================
    // GARANTE QUE A MENSAGEM TEM TAMANHO (senão fica altura 0)
    // =========================================================
    private void PrepararMensagem(GameObject objeto, TextMeshProUGUI tmp)
    {
        objeto.transform.localScale = Vector3.one;

        tmp.textWrappingMode = TextWrappingModes.Normal;

        // Se o texto está dentro de um balão (filho), o balão passa a medir o texto
        if (tmp.gameObject != objeto && objeto.GetComponent<LayoutGroup>() == null)
        {
            VerticalLayoutGroup vlg = objeto.AddComponent<VerticalLayoutGroup>();
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.padding = new RectOffset(10, 10, 5, 5);
        }

        // Altura mínima, pra nunca ficar invisível
        LayoutElement le = objeto.GetComponent<LayoutElement>();
        if (le == null) le = objeto.AddComponent<LayoutElement>();
        if (le.minHeight < 40f) le.minHeight = 40f;
    }

    // =========================================================
    // LIMPAR CHAT
    // =========================================================
    public void LimparChat()
    {
        if (contentChat == null) return;

        for (int i = contentChat.childCount - 1; i >= 0; i--)
            Destroy(contentChat.GetChild(i).gameObject);
    }

    // =========================================================
    // ATUALIZAR LAYOUT + SCROLL PRA BAIXO
    // =========================================================
    private void AtualizarLayout()
    {
        if (contentChat == null) return;

        Canvas.ForceUpdateCanvases();

        RectTransform contentRect = contentChat as RectTransform;
        if (contentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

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