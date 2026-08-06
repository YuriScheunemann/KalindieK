using UnityEngine;
using TMPro;

public class LikeIdentification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI likeText;    

    void Start()
    {
        LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
       
        likeAndDislike.likesIndexList.Add(likeText);
    }

}
