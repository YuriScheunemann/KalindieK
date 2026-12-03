using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CRTQuit : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] float duracaoFechar = 0.35f;
    [SerializeField] float duracaoLinha = 0.25f;
    [SerializeField] float pausaFinal = 0.15f;
    [SerializeField] float espessuraLinha = 4f;

    RectTransform painelCima;
    RectTransform painelBaixo;
    RectTransform linha;
    GameObject overlay;
    bool fechando;

    public void OnPointerClick(PointerEventData eventData)
    {
        Sair();
    }

    public void Sair()
    {
        if (fechando) return;
        fechando = true;
        CriarOverlay();
        StartCoroutine(Fechar());
    }

    void CriarOverlay()
    {
        overlay = new GameObject("CRTQuitOverlay");
        Canvas canvas = overlay.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;

        painelCima = CriarImagem("PainelCima", Color.black);
        painelBaixo = CriarImagem("PainelBaixo", Color.black);
        linha = CriarImagem("Linha", Color.white);
        linha.gameObject.SetActive(false);

        DefinirPaineis(0f);
    }

    RectTransform CriarImagem(string nome, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(overlay.transform, false);
        Image img = go.AddComponent<Image>();
        img.color = cor;
        img.raycastTarget = false;
        return img.rectTransform;
    }

    void DefinirPaineis(float h)
    {
        painelCima.anchorMin = new Vector2(0f, 1f - h);
        painelCima.anchorMax = new Vector2(1f, 1f);
        painelCima.offsetMin = Vector2.zero;
        painelCima.offsetMax = Vector2.zero;

        painelBaixo.anchorMin = new Vector2(0f, 0f);
        painelBaixo.anchorMax = new Vector2(1f, h);
        painelBaixo.offsetMin = Vector2.zero;
        painelBaixo.offsetMax = Vector2.zero;
    }

    void DefinirLinha(float w)
    {
        linha.anchorMin = new Vector2(0.5f - w / 2f, 0.5f);
        linha.anchorMax = new Vector2(0.5f + w / 2f, 0.5f);
        linha.pivot = new Vector2(0.5f, 0.5f);
        linha.offsetMin = new Vector2(0f, -espessuraLinha / 2f);
        linha.offsetMax = new Vector2(0f, espessuraLinha / 2f);
    }

    IEnumerator Fechar()
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duracaoFechar)
        {
            DefinirPaineis(Mathf.Lerp(0f, 0.5f, t * t));
            yield return null;
        }
        DefinirPaineis(0.5f);

        linha.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duracaoLinha)
        {
            DefinirLinha(Mathf.Lerp(1f, 0f, t * t));
            yield return null;
        }
        linha.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(pausaFinal);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}