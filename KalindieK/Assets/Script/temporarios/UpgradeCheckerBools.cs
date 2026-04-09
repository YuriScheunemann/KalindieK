using UnityEngine;

public class UpgradeCheckerBools : MonoBehaviour
{
    public GameObject abaComentarios;
    public GameObject abaAvaliation;
    public GameObject abaPatrocinio;
    public void BoolCheck()
    {
        if(UpgradeManager.Instance.AbaComentariosOn)
            abaComentarios.SetActive(true);
        if(UpgradeManager.Instance.AvaliationOn)
            abaAvaliation.SetActive(true);
        if(UpgradeManager.Instance.AbaPatrociniosOn)
            abaPatrocinio.SetActive(true);
    }
}
