using UnityEngine;

public class PostAddictionInScroller : MonoBehaviour
{
    public static PostAddictionInScroller Instance;
    [SerializeField] private GameObject PostBtn;

    private void Awake()
    {
        Instance = this;
    }
    public void AddPostInScroller()
    {
        if (PostBtn == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O Prefab 'PostBtn' não foi arrastado para o script em {gameObject.name}!");
            return; // Sai do método sem tentar o Instantiate, evitando o erro fatal
        }
        GameObject newPostBtn = Instantiate(PostBtn);
        newPostBtn.transform.SetParent(transform, false);
    }
}
