using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Highlight")]
    [SerializeField] private GameObject highlight;

    [Header("Evento ao clicar")]
    [SerializeField] private UnityEvent onClick;

    [Header("Cena - opcional")]
    [SerializeField] private string sceneToLoad;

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

        Debug.Log("🔥 CLIQUE: " + gameObject.name);

        onClick?.Invoke();

        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
    }
}