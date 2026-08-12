using UnityEngine;

public class GetGameController : MonoBehaviour
{
    private LikeAndDislike avaliationsList;
    private bool commentsOn;
    private bool avaliationsOn;
    public static GetGameController InstanceGet;
    void Awake()
    {
        if (InstanceGet == null) InstanceGet = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        avaliationsList = GameController.Instance.GetComponent<LikeAndDislike>();
        commentsOn = GameController.Instance.GetComponent<UpgradeManager>().AbaComentsOn;
        avaliationsOn = GameController.Instance.GetComponent<UpgradeManager>().AvaliationsOn;
    }


}
