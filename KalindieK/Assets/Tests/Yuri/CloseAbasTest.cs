using UnityEngine;
using UnityEngine.Events;
public class CloseAbasTest : MonoBehaviour
{
    public UnityEvent OnCloseAbas;
    public void CloseAbas()
    {
        OnCloseAbas.Invoke();         
    }
}
