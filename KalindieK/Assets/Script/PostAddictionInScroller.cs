using UnityEngine;

public class PostAddictionInScroller : MonoBehaviour
{
    [SerializeField] private GameObject PostBtn;

    public void AddPostInScroller()
    {
        GameObject newPostBtn = Instantiate(PostBtn) as GameObject;
        newPostBtn.transform.SetParent(transform, false);
    }
}
