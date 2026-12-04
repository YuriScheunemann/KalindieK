using UnityEngine;
using TMPro;
using System.Collections;

public class BotaoAntivirus : MonoBehaviour
{
    [Header("Referências")]
    public GameObject botao;
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject antivirusGroup;
    [SerializeField] private GameObject virusObjectMiniGame;
    public AntivirusMinigame minigame;
    private bool tutorialActive = false;
    private bool oneTimeTutorial = false;
    // =========================================================
    // CLIQUE NO BOTÃO
    // =========================================================

    public void StartFlow()
    {
        if (VirusEventManager.Instance == null)
            return;

        if (!VirusEventManager.Instance.virusActive)
        {
            return;
        }        
        if (!tutorialActive)
        {
            GameState.Instance.StartAntivirusTreatment();
            tutorialPanel.SetActive(true);
            tutorialText.text =
                "<line-height=400%><b>ENCONTRE O NÚMERO CORRETO\n" +
                "PRESSIONE E PARA PULAR</b></line-height>";
            tutorialActive = true; 
            StopAllCoroutines();
            StartCoroutine(TutorialTimer());
        }
        else
        {
            GameState.Instance.StartAntivirusTreatment(); 
            StopAllCoroutines();
            StartGame();
        }
       
    }

    void Update()
    {
        if (tutorialActive && oneTimeTutorial)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            SkipTutorial();
            oneTimeTutorial = true;
        }
    }

    IEnumerator TutorialTimer()
    {
        yield return new WaitForSeconds(8f);
        oneTimeTutorial = true;
        StartGame();
    }

    void SkipTutorial()
    {
        StopAllCoroutines();

        StartGame();
    }

    void StartGame()
    {
        oneTimeTutorial = true;
        tutorialPanel.SetActive(false);
        antivirusGroup.SetActive(true);
        minigame.StartMinigame();
        virusObjectMiniGame.SetActive(true);
    }
}