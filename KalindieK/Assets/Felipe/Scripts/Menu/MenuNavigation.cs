using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class MenuNavigation : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Highlight")]
    [SerializeField] private GameObject highlight;

    [Header("Evento ao clicar")]
    [SerializeField] private UnityEvent onClick;

    private void Start()
    {
        if (highlight != null)
            highlight.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (highlight != null)
            highlight.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (highlight != null)
            highlight.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        Debug.Log("MENU → " + gameObject.name + " CLICADO!");

        if (onClick != null)
            onClick.Invoke();
    }
}