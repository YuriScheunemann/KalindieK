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

    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;

    private bool tutorialActive = false;

    // =========================================================
    // CLIQUE NO BOTÃO
    // =========================================================

    public void StartFlow()
    {
        if (listener != null && clickSound != null)
            listener.PlayOneShot(clickSound);

        // Evita abrir o tutorial de novo enquanto ele já está rodando
        if (tutorialActive)
            return;

        if (VirusEventManager.Instance == null)
            return;

        if (!VirusEventManager.Instance.virusActive)
        {
            Debug.Log("Sem vírus ativo");
            return;
        }

        // Desliga o vírus atual
        GameState.Instance.StartAntivirusTreatment();

        tutorialPanel.SetActive(true);

        tutorialText.text =
            "<line-height=400%><b>ENCONTRE O NÚMERO CORRETO\n" +
            "USE AS SETAS PARA NAVEGAR\n" +
            "PRESSIONE ENTER PARA CONFIRMAR\n" +
            "PRESSIONE E PARA PULAR</b></line-height>";

        tutorialActive = true;

        StopAllCoroutines();
        StartCoroutine(TutorialTimer());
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

        Debug.Log("Minigame iniciado");
    }
}