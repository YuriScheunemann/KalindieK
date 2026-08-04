using UnityEngine;

public class UpgradesActivation : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    [SerializeField] private GameObject avaliations;

    // Update is called once per frame
    private void Start()
    {
        
    }
    void Update()
    {
        if (UpgradeManager.Instance.AbaComentsOn == true)
        {
            comment.SetActive(true);
            print("Aba Comentários ativada");
        }
        if (UpgradeManager.Instance.AvaliationsOn == true)
        {
            avaliations.SetActive(true);
            print("Aba Avaliações ativada");
        }
    }
}
