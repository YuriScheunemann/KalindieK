using UnityEngine;
using UnityEngine.Events;

public class Open_site : MonoBehaviour
{
    public UnityEvent onClick;
    private void OnMouseDown()
    {
        onClick.Invoke();
    }
}
