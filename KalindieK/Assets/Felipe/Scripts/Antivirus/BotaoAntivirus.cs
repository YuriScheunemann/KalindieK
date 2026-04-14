using UnityEngine;
using TMPro;
using System.Collections;

public class BotaoAntivirus : MonoBehaviour
{
   [Header("UI")]
    public GameObject botao;
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject antivirusGroup;

    bool tutorialActive = false;

    public void StartFlow()
    {
        botao.SetActive(false);
        tutorialPanel.SetActive(true);

        tutorialText.text =
        "ENCONTRE O NÚMERO CORRETO\n\n\n" +
        "USE AS SETAS PARA NAVEGAR\n\n\n" +
        "PRESSIONE ENTER PARA CONFIRMAR\n\n\n" +
        "PRESSIONE E PARA PULAR";

        tutorialActive = true;
        StartCoroutine(TutorialTimer());
    }

    void Update()
    {
        if (!tutorialActive) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            SkipTutorial();
        }
    }

    IEnumerator TutorialTimer()
    {
        yield return new WaitForSeconds(20f);
        StartGame();
    }

    void SkipTutorial()
    {
        StopAllCoroutines();
        StartGame();
    }

    void StartGame()
    {
        tutorialActive = false;

        tutorialPanel.SetActive(false);
        antivirusGroup.SetActive(true);
    }
}