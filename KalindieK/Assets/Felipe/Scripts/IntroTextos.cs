using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class SequenciaTextos : MonoBehaviour
{
    [System.Serializable]
    public class TextoDoVideo
    {
        public CanvasGroup texto;
        [Tooltip("Segundo do v�deo em que o texto come�a a aparecer")]
        public float tempoDeInicio;
    }

    [Header("Textos ANTES do v�deo (com CanvasGroup)")]
    public List<CanvasGroup> textosIntro;

    [Header("V�deo")]
    public VideoPlayer videoPlayer;
    [Tooltip("RawImage ou objeto que mostra o v�deo. Fica desativado at� o v�deo come�ar")]
    public GameObject telaDoVideo;

    [Header("Textos DURANTE o v�deo (em ordem crescente de tempo)")]
    public List<TextoDoVideo> textosDoVideo;

    [Header("Cr�ditos")]
    [Tooltip("Painel com fundo preto que cont�m o texto dos cr�ditos. S� aparece depois que o v�deo acabar e sumir")]
    public GameObject painelCreditos;
    [Tooltip("RectTransform do texto dos cr�ditos (pivot e anchor no centro)")]
    public RectTransform textoCreditos;
    public float velocidadeCreditos = 80f;   // pixels por segundo
    public float duracaoCreditos = 20f;      // tempo total da rolagem, em segundos
    public bool creditosDescem = false;      // false = sobe (cinema), true = desce
    public float pausaAntesDeSair = 1.0f;    // espera depois que o texto sai da tela
    [Tooltip("Aproxima o início da tela. Positivo = começa mais perto, negativo = mais longe (em pixels)")]
    public float ajusteInicio = 0f;

    [Header("Configura��es de Tempo (em segundos)")]
    public float tempoParaAparecer = 1.5f;
    public float tempoNaTela = 2.0f;
    public float tempoParaDesaparecer = 1.5f;
    public float intervaloEntreTextos = 0.5f;

    [Header("Cena do Menu")]
    public string nomeCenaMenu = "Menu";

    private bool videoAcabou = false;
    private bool cutsceneEmAndamento = true;

    void Start()
    {
        // Esconde tudo no come�o
        foreach (CanvasGroup t in textosIntro)
        {
            if (t != null) { t.alpha = 0f; t.gameObject.SetActive(false); }
        }

        foreach (TextoDoVideo item in textosDoVideo)
        {
            if (item.texto != null) { item.texto.alpha = 0f; item.texto.gameObject.SetActive(false); }
        }

        if (telaDoVideo != null) telaDoVideo.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(false);

        // Configura o v�deo
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.loopPointReached += AoTerminarVideo;
        videoPlayer.Prepare(); // j� vai carregando enquanto os textos rolam

        StartCoroutine(ExecutarCutscene());
    }

    void OnDestroy()
    {
        if (videoPlayer != null) videoPlayer.loopPointReached -= AoTerminarVideo;
    }

    void AoTerminarVideo(VideoPlayer vp)
    {
        videoAcabou = true;
    }

    IEnumerator ExecutarCutscene()
    {
        // ---------- FASE 1: textos de introdu��o (um por vez) ----------
        foreach (CanvasGroup textoAtual in textosIntro)
        {
            if (textoAtual == null) continue;
            yield return StartCoroutine(MostrarTexto(textoAtual));
            yield return new WaitForSeconds(intervaloEntreTextos);
        }

        // ---------- FASE 2: v�deo ----------
        while (!videoPlayer.isPrepared)
            yield return null;

        if (telaDoVideo != null) telaDoVideo.SetActive(true);
        videoPlayer.Play();

        // Textos do v�deo, um por vez
        StartCoroutine(SequenciaTextosDoVideo());

        // Espera o v�deo terminar de verdade
        while (!videoAcabou)
            yield return null;

        // ---------- O V�DEO SOME ----------
        cutsceneEmAndamento = false;
        videoPlayer.Stop();
        videoPlayer.enabled = false;
        if (telaDoVideo != null) telaDoVideo.SetActive(false);

        // Espera 1 frame pra garantir que o v�deo sumiu antes dos cr�ditos
        yield return null;

        // ---------- FASE 3: cr�ditos (s� agora aparecem) ----------
        yield return StartCoroutine(RolarCreditos());

        // ---------- FIM: volta pro menu ----------
        SceneManager.LoadScene(nomeCenaMenu);
    }

    // Mostra os textos do v�deo um por vez, em ordem
    IEnumerator SequenciaTextosDoVideo()
    {
        foreach (TextoDoVideo item in textosDoVideo)
        {
            if (item.texto == null) continue;

            // Espera o v�deo chegar no tempo desse texto
            while (videoPlayer.time < item.tempoDeInicio)
            {
                // Se o v�deo acabou antes, para tudo
                if (!cutsceneEmAndamento || videoAcabou) yield break;
                yield return null;
            }

            if (!cutsceneEmAndamento || videoAcabou) yield break;

            // S� segue quando o texto terminar (fade in, fica, fade out)
            yield return StartCoroutine(MostrarTexto(item.texto));
        }
    }

    // Créditos rolando sem parar durante "duracaoCreditos" segundos
    IEnumerator RolarCreditos()
    {
        if (painelCreditos == null || textoCreditos == null) yield break;

        painelCreditos.SetActive(true);

        // Anchor no centro e PIVOT NO TOPO: a posição Y passa a ser a do topo do texto
        textoCreditos.anchorMin = new Vector2(0.5f, 0.5f);
        textoCreditos.anchorMax = new Vector2(0.5f, 0.5f);
        textoCreditos.pivot = new Vector2(0.5f, 1f);

        // Texto alinhado no topo, pra não ter espaço vazio antes da primeira linha
        TMP_Text tmp = textoCreditos.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.verticalAlignment = VerticalAlignmentOptions.Top;
            tmp.ForceMeshUpdate();
        }

        // Espera 1 frame pro layout calcular o tamanho real
        yield return null;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textoCreditos);

        // Altura real do texto (só o que ele ocupa)
        float alturaTexto = tmp != null ? tmp.preferredHeight : LayoutUtility.GetPreferredHeight(textoCreditos);
        if (alturaTexto <= 0f) alturaTexto = textoCreditos.rect.height;
        textoCreditos.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, alturaTexto);

        float alturaTela = ((RectTransform)painelCreditos.transform).rect.height;

        // Sobe: topo do texto começa na borda de baixo da tela
        //       e termina quando o fim do texto passa da borda de cima
        float yBaixo = -alturaTela / 2f + ajusteInicio;
        float yCima = alturaTela / 2f + alturaTexto;

        float yInicial = creditosDescem ? yCima : yBaixo;
        float yFinal = creditosDescem ? yBaixo : yCima;
        float direcao = Mathf.Sign(yFinal - yInicial);

        Vector2 pos = textoCreditos.anchoredPosition;
        pos.x = 0f;
        pos.y = yInicial;
        textoCreditos.anchoredPosition = pos;

        float tempoTotal = 0f;

        // Roda sem parar até completar o tempo total
        while (tempoTotal < duracaoCreditos)
        {
            float dt = Time.unscaledDeltaTime;
            tempoTotal += dt;

            pos.y += direcao * velocidadeCreditos * dt;

            // Se o texto saiu da tela antes do tempo acabar, recomeça do início
            if ((direcao > 0 && pos.y >= yFinal) || (direcao < 0 && pos.y <= yFinal))
                pos.y = yInicial;

            textoCreditos.anchoredPosition = pos;
            yield return null;
        }

        yield return new WaitForSeconds(pausaAntesDeSair);
    }
    IEnumerator MostrarTexto(CanvasGroup texto)
    {
        texto.gameObject.SetActive(true);
        yield return StartCoroutine(AnimarAlpha(texto, 0f, 1f, tempoParaAparecer));
        yield return new WaitForSeconds(tempoNaTela);
        yield return StartCoroutine(AnimarAlpha(texto, 1f, 0f, tempoParaDesaparecer));
        texto.gameObject.SetActive(false);
    }

    IEnumerator AnimarAlpha(CanvasGroup grupo, float alphaInicial, float alphaFinal, float duracao)
    {
        float tempoPassado = 0f;
        while (tempoPassado < duracao)
        {
            tempoPassado += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(alphaInicial, alphaFinal, tempoPassado / duracao);
            yield return null;
        }
        grupo.alpha = alphaFinal;
    }
}