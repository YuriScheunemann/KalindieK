using TMPro;
using UnityEngine;

public class Avaliations : MonoBehaviour
{
   public void Show()
   {
        if(UpgradeManager.Instance.AvaliationsOn)
        {
            gameObject.SetActive(true);
            print("Aba Avaliações ativada");
        }       
   }
}