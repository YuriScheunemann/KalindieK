using UnityEngine;


public class ViewTxt : MonoBehaviour
{
    private ViewsSystem viewsSystem;
    void Start()
    {
        viewsSystem = FindFirstObjectByType<ViewsSystem>();
        if (viewsSystem == null)
        {
            Debug.LogError("Nenhum objeto com ViewsSystem foi encontrado na cena!");
        }
    }
    void Update()
    {
        if (viewsSystem.views >= viewsSystem.viewsCap)
        {
            GetComponent<TMPro.TextMeshProUGUI>().text = $"Views: {viewsSystem.views:0}";
            gameObject.tag = "Untagged";
        }
    }
}
