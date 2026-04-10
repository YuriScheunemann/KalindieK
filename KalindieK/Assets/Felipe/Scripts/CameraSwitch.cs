using System.Collections;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject cameraPlayer;
    public GameObject cameraCutscene;
    public Fade  fade;

    public void TrocarParaCutscene()
    {
        StartCoroutine(TrocaCutscene());
    }

    IEnumerator TrocaCutscene()
    {
        yield return fade.FadeOut();

        cameraPlayer.SetActive(false);
        cameraCutscene.SetActive(true);

        yield return fade.FadeIn();
    }

    public void VoltarProPlayer()
    {
        StartCoroutine(VoltaPlayer());
    }

    IEnumerator VoltaPlayer()
    {
        yield return fade.FadeOut();

        cameraCutscene.SetActive(false);
        cameraPlayer.SetActive(true);

        yield return fade.FadeIn();
    }
}
