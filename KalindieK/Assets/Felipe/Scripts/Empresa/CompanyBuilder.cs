using UnityEngine;

public class CompanyBuilder : MonoBehaviour
{
    public GameObject[] partes;

    public void LiberarParte(int index)// se quiser liberar apos uma acao, so colocar empresaBuilder.LiberarParte(0), 1, 2 e etc
    
    {
        if(index >= 0 && index < partes.Length)
        {
            partes[index].SetActive(true);
        }
    }
}
