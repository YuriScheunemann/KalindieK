using TMPro;
using UnityEngine;

public class Avaliations : MonoBehaviour
{
    [SerializeField] private GameObject avaliations;
    void Update()
   {
        print (UpgradeManager.Instance.name);
        if(UpgradeManager.Instance.AvaliationsOn == true)
        {
            avaliations.SetActive(true);
            print("Aba Avaliações ativada");
        }       
   }
}