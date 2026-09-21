using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NumberCells : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    [Header("Referências")]
    public TextMeshProUGUI txt;
    public Image bg;

    private AntivirusMinigame minigame;
    private int index;

    private Color normalBgColor;
    private Color normalTextColor;

    void Awake()
    {
        if (bg != null)
            normalBgColor = bg.color;

        if (txt != null)
            normalTextColor = txt.color;
    }

    public void SetMinigame(AntivirusMinigame game, int cellIndex)
    {
        minigame = game;
        index = cellIndex;
    }

    public void SetNumber(string number)
    {
        txt.text = number;
    }

    public void SetSelected(bool selected)
    {
        if (bg != null)
            bg.color = selected ? Color.green : normalBgColor;

        // texto preto quando selecionado, senão fica verde em cima do verde
        if (txt != null)
            txt.color = selected ? Color.black : normalTextColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (minigame != null)
            minigame.HoverCell(index);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (minigame == null)
        {
            Debug.LogError("AntivirusMinigame não foi registrado!");
            return;
        }

        minigame.ClickCell(index);
    }
}