using UnityEngine;

public class TriggerDialogo : MonoBehaviour
{
    [TextArea]
    public string fala;

    public GameObject painelDialogo;

    public void AbrirDialogo()
    {
        painelDialogo.SetActive(true);

        Debug.Log(fala);
    }
}