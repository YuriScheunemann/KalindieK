using UnityEngine;

public class Comments : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    public void Show()
    {
        comment.SetActive(true);       
    }
}
