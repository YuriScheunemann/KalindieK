using UnityEngine;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;

    public void OnButtonDown()
    {
        if (Configuration == null)
        {
            Debug.LogError($"Arraste o ScriptableObject para o botão: {gameObject.name}");
            return;
        }

        if (GameController.Instance != null)
        {
            GameController.Instance.StartUpdating(Configuration);
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("GameController não encontrado na cena!");
        }
    }
}