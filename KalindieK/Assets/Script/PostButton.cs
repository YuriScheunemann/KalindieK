using UnityEngine;

public class PostButton : MonoBehaviour
{
    public bool clickTrue = false;
    public bool _once = false;
    public static PostButton Instance;
    [SerializeField] public int[] buttonsIndex;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnButtonDown()
    {       
        clickTrue = true;        
    }
}
