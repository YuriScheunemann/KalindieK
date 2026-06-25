using UnityEngine;

public class Comments : MonoBehaviour
{
    private GameObject comment;
    void Start()
    {
        comment = GameObject.Find("ComentariosBnt");       
    }
    public void Show()
    {
        comment.SetActive(true);
    }
}
