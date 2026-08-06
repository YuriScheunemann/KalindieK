using UnityEngine;
using TMPro;

public class LikeIdentification : MonoBehaviour
{
    [SerializeField] private TMP_Text likeText;    

    void Start()
    {
        LikeAndDislike likeAndDislike = GetComponent<LikeAndDislike>();
       
        likeAndDislike.likesIndexList.Add(likeText);
    }

}
