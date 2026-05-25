using UnityEngine;

public class PostButton : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public float moneyWinPerButton;
    public bool viewsPerButton = false;
    public bool avaliationPerButton = false;
    private ViewsSystem viewsSystem;
    public float viewsCap = 50f;

    private void Start()
    {       
        viewsSystem = FindFirstObjectByType<ViewsSystem>();

        if (viewsSystem == null)
        {
            Debug.LogError("Nenhum objeto com ViewsSystem foi encontrado na cena!");
        }
    }

    public void OnButtonDown()
    {
        moneyWinPerButton += 12.5f;
        print("Money win per button: " + moneyWinPerButton);
        GameController.Instance.StartUpdating(Configuration, moneyWinPerButton);
      

        if (viewsSystem != null)
            viewsSystem.ResetAndStartViews(viewsCap);
        avaliationPerButton = true;
       
        gameObject.SetActive(false);
    }
}