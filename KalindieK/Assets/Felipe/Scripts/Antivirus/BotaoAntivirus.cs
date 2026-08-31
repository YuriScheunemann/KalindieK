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

    public AntivirusMinigame minigame;

    private bool tutorialActive = false;
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
    public void StartFlow()
    {
        listener.PlayOneShot(clickSound);
        if (VirusEventManager.Instance == null)
            return;

        if (!VirusEventManager.Instance.virusActive)
        {
            Debug.Log("Sem vírus ativo");
            return;
        }

        // =====================================================
        // DESLIGA O VÍRUS ATUAL
        // =====================================================

        GameState.Instance.StartAntivirusTreatment();

        botao.SetActive(false);
        tutorialPanel.SetActive(true);

        tutorialText.text =
        @"<line-height=400%><b>ENCONTRE O NÚMERO CORRETO\n" +
        "USE AS SETAS PARA NAVEGAR\n" +
        "PRESSIONE ENTER PARA CONFIRMAR\n" +
        "PRESSIONE E PARA PULAR</b></line-height>";

        tutorialActive = true;

        StartCoroutine(
            TutorialTimer()
        );
    }

    void Update()
    {
        if (!tutorialActive)
            return;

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

        minigame.StartMinigame();

        Debug.Log(
            "Minigame iniciado"
        );
    }
}