using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerTriggerComputer : MonoBehaviour
{
    public string sceneName;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
