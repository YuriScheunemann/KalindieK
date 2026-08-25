using UnityEngine;

public class AvaliationOldUisAtualizator : MonoBehaviour
{
    bool atualizateOldUis = false;
    private void OnEnable()
    {
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !atualizateOldUis)
        {
            print("Atualizando UIs antigas");
            LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
            StartCoroutine(likeAndDislike.OldLikesUis());
            StartCoroutine(likeAndDislike.OldDislikesUis());
            atualizateOldUis = true;
        }
    }
}