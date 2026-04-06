using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour 
{
    [Header("Painéis")]
    [Space(10)]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    void Start()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    void Update()
    {
        // 🎮 START
        if (Input.GetKeyDown(KeyCode.F))
        {
            StartGame();
        }

        // 📜 CREDITS
        if (Input.GetKeyDown(KeyCode.V))
        {
            OpenCredits();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            QuitGame();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            BackToMenu();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenCredits()
    {
        if (creditsPanel != null)
        {
            mainMenuPanel.SetActive(false);
            creditsPanel.SetActive(true);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saiu do jogo");  
    }

    public void BackToMenu()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }
    }
}
