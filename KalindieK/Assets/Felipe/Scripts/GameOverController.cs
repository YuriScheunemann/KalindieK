using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverController : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(ReturnRoutine());
    }

    IEnumerator ReturnRoutine()
    {
        yield return new WaitForSeconds(15f);

        SceneManager.LoadScene("MainGame");

        yield return null;

        GameState.Instance.LoadCheckpoint();
    }
}
