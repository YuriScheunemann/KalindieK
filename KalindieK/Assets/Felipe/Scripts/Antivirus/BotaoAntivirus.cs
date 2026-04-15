using UnityEngine;
using TMPro;
using System.Collections;

public class BotaoAntivirus : MonoBehaviour
{
    [Header("Popup Sem Vírus")]
    public GameObject popupNoVirus;
    public TMP_Text popupNoVirusText;
    public float popupDuration = 3f;

   [Header("UI")]
    public GameObject botao;
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject antivirusGroup;
    AntivirusMinigame minigame;


    bool tutorialActive = false;

void Start()
{
    tutorialPanel.SetActive(false);
    antivirusGroup.SetActive(false);

    minigame = antivirusGroup.GetComponentInChildren<AntivirusMinigame>();
}

    public void StartFlow()
{
    // 🔥 VERIFICA SE TEM VÍRUS
    if (!VirusEventManager.Instance.virusActive)
    {
        StartCoroutine(NoVirusPopup());
        return;
    }

    // fluxo normal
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
        Debug.Log("Iniciou minigame de antivírus");
    }
    IEnumerator NoVirusPopup()
{
    popupNoVirus.SetActive(true);
    popupNoVirusText.text = "✔ NENHUMA AMEAÇA DETECTADA";

    yield return new WaitForSeconds(popupDuration);

    popupNoVirus.SetActive(false);
}

}