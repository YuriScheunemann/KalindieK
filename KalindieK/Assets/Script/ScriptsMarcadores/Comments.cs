using UnityEngine;

public class Comments : MonoBehaviour
{
    [SerializeField] private GameObject comment;
   
    private void Update()
    {
        print(UpgradeManager.Instance.name + "AAAAAAAAAAAAAAAAAAAA");
        if (UpgradeManager.Instance.AbaComentsOn == true)
        {
            comment.SetActive(true);
            print("Aba Comentários ativada");
        }
    }       
}
