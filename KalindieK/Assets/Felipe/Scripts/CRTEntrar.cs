using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CRTEntrar : MonoBehaviour
{
    public static bool Ocupado { get; private set; }

    const float duracaoEscurecer = 0.3f;
    const float duracaoLinha = 0.3f;
    const float duracaoAbrir = 0.4f;
    const float espessuraLinha = 4f;

    RectTransform painelCima;
    RectTransform painelBaixo;
    RectTransform linha;

    // Chame assim: CRTEntrar.Entrar("NomeDaCena");
    public static void Entrar(string nomeCena)
    {
        if (Ocupado) return;
        Ocupado = true;

        GameObject go = new GameObject("CRTEntrar");
        DontDestroyOnLoad(go);
        go.AddComponent<CRTEntrar>().Iniciar(nomeCena);
    }

    void Iniciar(string nomeCena)
    {
        CriarOverlay();
        StartCoroutine(Rotina(nomeCena));
    }

    void CriarOverlay()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;

        painelCima = CriarImagem("PainelCima", Color.black);
        painelBaixo = CriarImagem("PainelBaixo", Color.black);
        linha = CriarImagem("Linha", Color.white);
        linha.gameObject.SetActive(false);

        DefinirAbertura(0.5f); // começa totalmente aberto (sem cobrir nada)
    }

    RectTransform CriarImagem(string nome, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(transform, false);
        Image img = go.AddComponent<Image>();
        img.color = cor;
        img.raycastTarget = false;
        return img.rectTransform;
    }

    // Cobertura dos painéis vindo das bordas: 0 = aberto, 0.5 = tela toda preta
    void DefinirCobertura(float h)
    {
        painelCima.anchorMin = new Vector2(0f, 1f - h);
        painelCima.anchorMax = new Vector2(1f, 1f);
        painelBaixo.anchorMin = new Vector2(0f, 0f);
        painelBaixo.anchorMax = new Vector2(1f, h);
        ZerarOffsets();
    }

    // Abertura a partir do centro: 0 = fechado (preto), 0.5 = totalmente aberto
    void DefinirAbertura(float gap)
    {
        painelCima.anchorMin = new Vector2(0f, 0.5f + gap);
        painelCima.anchorMax = new Vector2(1f, 1f);
        painelBaixo.anchorMin = new Vector2(0f, 0f);
        painelBaixo.anchorMax = new Vector2(1f, 0.5f - gap);
        ZerarOffsets();
    }

    void ZerarOffsets()
    {
        painelCima.offsetMin = painelCima.offsetMax = Vector2.zero;
        painelBaixo.offsetMin = painelBaixo.offsetMax = Vector2.zero;
    }

    // w: 0 = sumiu, 1 = largura total
    void DefinirLinha(float w)
    {
        linha.anchorMin = new Vector2(0.5f - w / 2f, 0.5f);
        linha.anchorMax = new Vector2(0.5f + w / 2f, 0.5f);
        linha.pivot = new Vector2(0.5f, 0.5f);
        linha.offsetMin = new Vector2(0f, -espessuraLinha / 2f);
        linha.offsetMax = new Vector2(0f, espessuraLinha / 2f);
    }

    IEnumerator Rotina(string nomeCena)
    {
        // 1) escurece: bordas fecham até cobrir tudo
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duracaoEscurecer)
        {
            DefinirCobertura(Mathf.Lerp(0f, 0.5f, t * t));
            yield return null;
        }
        DefinirCobertura(0.5f);

        // 2) carrega a cena do PC (tela fica preta)
        AsyncOperation op = SceneManager.LoadSceneAsync(nomeCena);
        while (!op.isDone) yield return null;
        yield return null;

        // 3) linha branca se expande na horizontal
        DefinirAbertura(0f);
        linha.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duracaoLinha)
        {
            DefinirLinha(Mathf.Lerp(0f, 1f, 1f - (1f - t) * (1f - t))); // ease out
            yield return null;
        }
        DefinirLinha(1f);

        // 4) abre na vertical revelando a tela
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duracaoAbrir)
        {
            DefinirAbertura(Mathf.Lerp(0f, 0.5f, t * t));
            // linha afina junto com a abertura
            linha.offsetMin = new Vector2(0f, -espessuraLinha / 2f * (1f - t));
            linha.offsetMax = new Vector2(0f, espessuraLinha / 2f * (1f - t));
            yield return null;
        }

        Ocupado = false;
        Destroy(gameObject);
    }
}