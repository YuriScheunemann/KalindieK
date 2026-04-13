using UnityEngine;
using UnityEngine.InputSystem.iOS;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public float moneyWinPerButton;
    public bool viewsPerButton = false;
    public bool avaliationPerButton = false;
    public ViewsSystem viewsSystem;
    public float viewsCap;

    public void OnButtonDown()
    {
        GameController.Instance.StartUpdating(Configuration, moneyWinPerButton);
        viewsSystem.ResetAndStartViews(viewsCap);
        avaliationPerButton = true;
        gameObject.SetActive(false);
    }
}