using TMPro;
using UnityEngine;

public class Avaliations : MonoBehaviour
{
   void Update()
   {
        if(UpgradeManager.Instance.AvaliationsOn == true)
        {
            gameObject.SetActive(true);
            print("Aba Avaliações ativada");
        }       
   }
}