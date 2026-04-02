using UnityEngine;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public int moneyWinPerButton;
    public int BtnMaxMoneyWinPerButton;
    public void OnButtonDown()
    {
        if (Configuration == null)
            return;

        if (GameController.Instance != null)
        {
            GameController.Instance.moneyWinPerButton = moneyWinPerButton;
            print($"Configuração de dinheiro por botão definida para: {moneyWinPerButton}");
            GameController.Instance.StartUpdating(Configuration);
            print($"Iniciando atualização de dinheiro para o botão: {gameObject.name} com configuração: {Configuration.name}");                    
            gameObject.SetActive(false);
        }       
    }
}