using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoDescansar : MonoBehaviour
{
    [SerializeField] private string cenaDialogo;

    public void IrParaDialogo()
    {
        SceneManager.LoadScene(cenaDialogo);
    }
}