using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    public GameObject cameraPlayer;
    public GameObject cameraCutscene;

    public void AtivarCutscene()
    {
        cameraPlayer.SetActive(false);
        cameraCutscene.SetActive(true);
    }

    public void VoltarProPlayer()
    {
        cameraCutscene.SetActive(false);
        cameraPlayer.SetActive(true);
    }
}