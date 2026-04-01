using UnityEngine;
using UnityEngine.Events;

public class OpenAbasTest : MonoBehaviour
{
    public UnityEvent OnOpenAbas;
    public void OpenAbas()
    {
        OnOpenAbas.Invoke();
    }
}
