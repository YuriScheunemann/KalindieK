using UnityEngine;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public int moneyWinPerButton;
    public bool viewsPerButton = false;
    public void OnButtonDown()
    {
        if (Configuration == null)
            return;

        if (GameController.Instance != null)
        {
            GameController.Instance.moneyWinPerButton = moneyWinPerButton;            
            GameController.Instance.StartUpdating(Configuration);
            GameController.Instance.MaxMoneyCapNew = true;
            viewsPerButton = true;
            gameObject.SetActive(false);
        }       
    }
}