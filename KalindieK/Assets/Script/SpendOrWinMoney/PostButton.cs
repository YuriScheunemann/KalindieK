using UnityEngine;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public int moneyWinPerButton;
    public float moneyWinPerButtonCap;
    public bool viewsPerButton = false;
    public bool avaliationPerButton = false;

    private void Start()
    {
        if(GameController.Instance.eventInvoked && GameController.Instance.moneyWinPerButtonCap >= GameController.Instance.moneyWinPerButtonMax)
            gameObject.SetActive(false);
    }
    public void OnButtonDown()
    {
        if (Configuration == null)
            return;

        if (GameController.Instance != null)
        {
            GameController.Instance.moneyWinPerButton = moneyWinPerButton;            
            GameController.Instance.StartUpdating(Configuration);            
            GameController.Instance.MaxMoneyMaxNew = true;
            GameController.Instance.moneyWinPerButtonCap = moneyWinPerButtonCap;
            viewsPerButton = true;
            avaliationPerButton = true;
            gameObject.SetActive(false);
        }       
    }
}