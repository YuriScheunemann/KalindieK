using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class MenuManager : MonoBehaviour 
{
    [Header("Botões do Menu")]
    [Space(10)]
    [SerializeField] private Button startButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;

    [Header("Painéis")]
    [Space(10)]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    public void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (creditsButton != null)
            creditsButton.onClick.AddListener(OpenCredits);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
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

