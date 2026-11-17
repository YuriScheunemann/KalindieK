using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComputerDialogueManager : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject painelDialogo;
    [Header("Chat")]
    [SerializeField] private Transform contentChat;
    [SerializeField] private GameObject prefabMensagemIA;
    [SerializeField] private GameObject prefabMensagemJogador;
    [Header("Botão 1")]
    [SerializeField] private GameObject btn1Prefab;
    [SerializeField] private Button botaoOpcao1;
    [SerializeField] private TextMeshProUGUI textoBotao1;
    [Header("Botão 2")]
    [SerializeField] private GameObject btn2Prefab;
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
    private GameObject emailObject;
    private void Start()
    {
        painelDialogo.SetActive(false);

        botaoOpcao1.onClick.AddListener(ClicouOpcao1);
        botaoOpcao2.onClick.AddListener(ClicouOpcao2);
    }
    // =========================================================
    // ABRIR DIÁLOGO
    // =========================================================

    public void AbrirDialogo(ComputerDialogueSO dialogo)
    {
        Debug.Log("===== ABRINDO CHAT =====");

        if (dialogo == null)
        {
            Debug.LogError("ERRO: dialogo está NULL!");
            return;
        }

        // ISSO ESTAVA FALTANDO
        dialogoAtual = dialogo;

        Debug.Log("Dialogo: " + dialogo.name);
        Debug.Log("Mensagem inicial: " + dialogo.mensagemInicial);

        if (contentChat == null)
        {
            Debug.LogError("ERRO: Content Chat está NULL!");
            return;
        }

        if (prefabMensagemIA == null)
        {
            Debug.LogError("ERRO: Prefab Mensagem IA está NULL!");
            return;
        }

        painelDialogo.SetActive(true);

        CriarMensagemIA(dialogo.mensagemInicial);

        textoBotao1.text = dialogo.opcao1.textoBotao;
        textoBotao2.text = dialogo.opcao2.textoBotao;

        botaoOpcao1.gameObject.SetActive(true);
        botaoOpcao2.gameObject.SetActive(true);

        botaoOpcao1.interactable = true;
        botaoOpcao2.interactable = true;

        AtualizarLayout();
    }
    private void ClicouOpcao1()
    {
        if (dialogoAtual == null)
            return;

        EscolherOpcao(dialogoAtual.opcao1);
    }
    // =========================================================
    // BOTÃO 2
    // =========================================================
    private void ClicouOpcao2()
    {
        if (dialogoAtual == null)
            return;

        EscolherOpcao(dialogoAtual.opcao2);
    }
    // =========================================================
    // ESCOLHER OPÇÃO
    // =========================================================
    private void EscolherOpcao(ComputerDialogueSO.Opcao opcao)
    {
        if (dialogoAtual == null)
            return;


        // Impede clicar várias vezes
        botaoOpcao1.interactable = false;
        botaoOpcao2.interactable = false;


        // =====================================================
        // CRIA MENSAGEM DO JOGADOR
        // =====================================================

        CriarMensagemJogador(opcao.textoBotao);


        emailObject = Instantiate(btn2Prefab);
        emailObject.transform.SetParent(transform, false);

        emailObject = Instantiate(btn1Prefab);
        emailObject.transform.SetParent(transform, false);
        // Esconde os botões
        botaoOpcao1.gameObject.SetActive(false);
        botaoOpcao2.gameObject.SetActive(false);


        // =====================================================
        // RESPOSTA DA IA
        // =====================================================

        if (respostaCoroutine != null)
        {
            StopCoroutine(respostaCoroutine);
        }


        respostaCoroutine = StartCoroutine(MostrarResposta(opcao));
    }
    // =========================================================
    // RESPOSTA DA IA
    // =========================================================
    private IEnumerator MostrarResposta(ComputerDialogueSO.Opcao opcao)
    {
        // Cria uma nova mensagem vazia da IA
        TextMeshProUGUI textoIA = CriarMensagemIA("");


        if (textoIA == null)
        {
            Debug.LogError("CHAT: Não conseguiu encontrar o Text TMP da mensagem IA!");
            yield break;
        }


        // Áudio da resposta
        if (opcao.audioResposta != null && audioSource != null)
        {
            audioSource.PlayOneShot(opcao.audioResposta);
        }


        int contador = 0;


        foreach (char letra in opcao.resposta)
        {
            textoIA.text += letra;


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


            AtualizarLayout();


            yield return new WaitForSeconds(velocidadeTexto);
        }


        respostaCoroutine = null;


        // =====================================================
        // PRÓXIMO DIÁLOGO
        // =====================================================

        if (opcao.proximoDialogo != null)
        {
            yield return new WaitForSeconds(0.3f);

            AbrirProximoDialogoSemApagar(opcao.proximoDialogo);
        }
    }
    // =========================================================
    // CRIAR MENSAGEM IA
    // =========================================================
    private TextMeshProUGUI CriarMensagemIA(string texto)
    {
        if (prefabMensagemIA == null)
        {
            Debug.LogError("Prefab Mensagem IA está NULL!");
            return null;
        }

        if (contentChat == null)
        {
            Debug.LogError("Content Chat está NULL!");
            return null;
        }

        // Cria o objeto
        GameObject objeto = Instantiate(prefabMensagemIA);

        // Coloca no Content
        RectTransform rect = objeto.GetComponent<RectTransform>();

        if (rect == null)
        {
            Debug.LogError("Peter não possui RectTransform!");
            Destroy(objeto);
            return null;
        }

        rect.SetParent(contentChat, false);

        // FORÇA uma configuração UI limpa
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);

        rect.anchoredPosition = new Vector2(20, -20);
        rect.sizeDelta = new Vector2(400, 60);

        objeto.SetActive(true);
        objeto.transform.SetAsLastSibling();

        // Procura qualquer TMP dentro do prefab
        TextMeshProUGUI tmp =
            objeto.GetComponentInChildren<TextMeshProUGUI>(true);

        if (tmp == null)
        {
            Debug.LogError("❌ NÃO EXISTE TMP DENTRO DO PETER!");
            return null;
        }

        // Ativa o TMP
        tmp.gameObject.SetActive(true);

        // Força o texto
        tmp.text = texto;

        // Força tamanho do TMP
        RectTransform tmpRect = tmp.GetComponent<RectTransform>();

        if (tmpRect != null)
        {
            tmpRect.anchorMin = new Vector2(0, 0);
            tmpRect.anchorMax = new Vector2(1, 1);
            tmpRect.offsetMin = new Vector2(10, 5);
            tmpRect.offsetMax = new Vector2(-10, -5);
            tmpRect.localScale = Vector3.one;
        }

        // Força cor visível
        Color cor = tmp.color;
        cor.a = 1f;
        tmp.color = cor;

        // Força o TMP a atualizar
        tmp.ForceMeshUpdate();

        Debug.Log("================================");
        Debug.Log("PETER CRIADO");
        Debug.Log("Texto: " + tmp.text);
        Debug.Log("Posição: " + rect.anchoredPosition);
        Debug.Log("Tamanho: " + rect.sizeDelta);
        Debug.Log("TMP ativo: " + tmp.gameObject.activeInHierarchy);
        Debug.Log("TMP cor: " + tmp.color);
        Debug.Log("================================");

        Canvas.ForceUpdateCanvases();

        return tmp;
    }
    private TextMeshProUGUI CriarMensagemJogador(string texto)
    {
        if (prefabMensagemJogador == null)
        {
            Debug.LogError("Prefab Mensagem Jogador está NULL!");
            return null;
        }

        GameObject objeto = Instantiate(
            prefabMensagemJogador,
            contentChat,
            false
        );

        // IMPORTANTE: garante escala normal
        objeto.transform.localScale = Vector3.one;

        TextMeshProUGUI tmp =
            objeto.GetComponentInChildren<TextMeshProUGUI>(true);

        if (tmp == null)
        {
            Debug.LogError("Prefab do jogador não possui TextMeshProUGUI!");
            Destroy(objeto);
            return null;
        }

        tmp.text = texto;

        AtualizarLayout();

        return tmp;
    }
    private void AbrirProximoDialogoSemApagar(
        ComputerDialogueSO proximo)
    {
        if (proximo == null)
            return;


        dialogoAtual = proximo;


        // Nova mensagem da IA
        CriarMensagemIA(proximo.mensagemInicial);


        // Novas opções
        textoBotao1.text = proximo.opcao1.textoBotao;
        textoBotao2.text = proximo.opcao2.textoBotao;

        emailObject = Instantiate(btn2Prefab);
        emailObject.transform.SetParent(transform, false);

        emailObject = Instantiate(btn1Prefab);
        emailObject.transform.SetParent(transform, false);
       botaoOpcao1.interactable = true;
        botaoOpcao2.interactable = true;


        AtualizarLayout();
    }
    // =========================================================
    // LIMPAR CHAT
    // =========================================================
    private void LimparChat()
    {
        if (contentChat == null)
            return;


        for (int i = contentChat.childCount - 1; i >= 0; i--)
        {
            Destroy(contentChat.GetChild(i).gameObject);
        }
    }
    // =========================================================
    // ATUALIZAR LAYOUT
    // =========================================================
    private void AtualizarLayout()
    {
        if (contentChat == null)
            return;


        Canvas.ForceUpdateCanvases();


        RectTransform contentRect =
            contentChat as RectTransform;


        if (contentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(
                contentRect
            );
        }


        Canvas.ForceUpdateCanvases();


        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
    // =========================================================
    // PRÓXIMO DIÁLOGO PÚBLICO
    // =========================================================
    public void ProximoDialogo(ComputerDialogueSO proximo)
    {
        if (proximo == null)
            return;


        AbrirDialogo(proximo);
    }
}