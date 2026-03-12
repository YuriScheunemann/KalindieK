using UnityEngine;

public class PostButton : MonoBehaviour
{
    public bool clickTrue = false;
    public bool _once = false;
    public static PostButton Instance;
    private void Awake()
    {
        // This sets up the Singleton so other scripts can find it
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnButtonDown()
    {
        clickTrue = true;        
    }
}
