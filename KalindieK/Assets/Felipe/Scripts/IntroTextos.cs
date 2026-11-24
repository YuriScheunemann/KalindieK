using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class SequenciaTextos : MonoBehaviour
{
    [System.Serializable]
    public class TextoDoVideo
    {
        public CanvasGroup texto;
        [Tooltip("Segundo do vídeo em que o texto começa a aparecer")]
        public float tempoDeInicio;
    }

    [Header("Textos ANTES do vídeo (com CanvasGroup)")]
    public List<CanvasGroup> textosIntro;

    [Header("Vídeo")]
    public VideoPlayer videoPlayer;
    [Tooltip("RawImage ou objeto que mostra o vídeo. Fica desativado até o vídeo começar")]
    public GameObject telaDoVideo;

    [Header("Textos DURANTE o vídeo (em ordem crescente de tempo)")]
    public List<TextoDoVideo> textosDoVideo;

    [Header("Créditos")]
    [Tooltip("Painel com fundo preto que contém o texto dos créditos. Só aparece depois que o vídeo acabar e sumir")]
    public GameObject painelCreditos;
    [Tooltip("RectTransform do texto dos créditos (pivot e anchor no centro)")]
    public RectTransform textoCreditos;
    public float velocidadeCreditos = 80f;   // pixels por segundo
    public float duracaoCreditos = 20f;      // tempo total da rolagem, em segundos
    public bool creditosDescem = false;      // false = sobe (cinema), true = desce
    public float pausaAntesDeSair = 1.0f;    // espera depois que o texto sai da tela

    [Header("Configurações de Tempo (em segundos)")]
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
        // Esconde tudo no começo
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

        // Configura o vídeo
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.loopPointReached += AoTerminarVideo;
        videoPlayer.Prepare(); // já vai carregando enquanto os textos rolam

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
        // ---------- FASE 1: textos de introdução (um por vez) ----------
        foreach (CanvasGroup textoAtual in textosIntro)
        {
            if (textoAtual == null) continue;
            yield return StartCoroutine(MostrarTexto(textoAtual));
            yield return new WaitForSeconds(intervaloEntreTextos);
        }

        // ---------- FASE 2: vídeo ----------
        while (!videoPlayer.isPrepared)
            yield return null;

        if (telaDoVideo != null) telaDoVideo.SetActive(true);
        videoPlayer.Play();

        // Textos do vídeo, um por vez
        StartCoroutine(SequenciaTextosDoVideo());

        // Espera o vídeo terminar de verdade
        while (!videoAcabou)
            yield return null;

        // ---------- O VÍDEO SOME ----------
        cutsceneEmAndamento = false;
        videoPlayer.Stop();
        videoPlayer.enabled = false;
        if (telaDoVideo != null) telaDoVideo.SetActive(false);

        // Espera 1 frame pra garantir que o vídeo sumiu antes dos créditos
        yield return null;

        // ---------- FASE 3: créditos (só agora aparecem) ----------
        yield return StartCoroutine(RolarCreditos());

        // ---------- FIM: volta pro menu ----------
        SceneManager.LoadScene(nomeCenaMenu);
    }

    // Mostra os textos do vídeo um por vez, em ordem
    IEnumerator SequenciaTextosDoVideo()
    {
        foreach (TextoDoVideo item in textosDoVideo)
        {
            if (item.texto == null) continue;

            // Espera o vídeo chegar no tempo desse texto
            while (videoPlayer.time < item.tempoDeInicio)
            {
                // Se o vídeo acabou antes, para tudo
                if (!cutsceneEmAndamento || videoAcabou) yield break;
                yield return null;
            }

            if (!cutsceneEmAndamento || videoAcabou) yield break;

            // Só segue quando o texto terminar (fade in, fica, fade out)
            yield return StartCoroutine(MostrarTexto(item.texto));
        }
    }

    // Créditos rolando como no cinema
    // Créditos rolando como no cinema, até a última linha sair da tela
    // Créditos rolando como no cinema, durante o tempo definido
    IEnumerator RolarCreditos()
    {
        if (painelCreditos == null || textoCreditos == null) yield break;

        painelCreditos.SetActive(true);

        // Espera 1 frame pro TextMeshPro/Layout calcular o tamanho real do texto
        yield return null;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textoCreditos);

        // Altura real do texto (inclui todas as linhas)
        float alturaTexto = LayoutUtility.GetPreferredHeight(textoCreditos);
        if (alturaTexto < textoCreditos.rect.height) alturaTexto = textoCreditos.rect.height;
        textoCreditos.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, alturaTexto);

        // Altura da tela (do painel dos créditos)
        float alturaTela = ((RectTransform)painelCreditos.transform).rect.height;

        // Fora da tela embaixo e fora da tela em cima
        float yBaixo = -(alturaTela / 2f + alturaTexto / 2f);
        float yCima = (alturaTela / 2f + alturaTexto / 2f);

        float yInicial = creditosDescem ? yCima : yBaixo;
        float yFinal = creditosDescem ? yBaixo : yCima;

        Vector2 pos = textoCreditos.anchoredPosition;
        pos.y = yInicial;
        textoCreditos.anchoredPosition = pos;

        // Desliza do início ao fim em "duracaoCreditos" segundos
        float tempo = 0f;
        while (tempo < duracaoCreditos)
        {
            tempo += Time.unscaledDeltaTime;
            pos.y = Mathf.Lerp(yInicial, yFinal, tempo / duracaoCreditos);
            textoCreditos.anchoredPosition = pos;
            yield return null;
        }

        // Garante a posição final exata
        pos.y = yFinal;
        textoCreditos.anchoredPosition = pos;

        yield return new WaitForSeconds(pausaAntesDeSair);
    }

    // Fade in -> espera -> fade out -> desativa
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