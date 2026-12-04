using UnityEngine;
using TMPro;
using System.Collections;
using System.IO;

[System.Serializable]
public class MiniGameTutorial
{
    public bool tutorialActive;
    public bool tutorialFinished;
    public bool newGameMiniGameVirus;
    public MiniGameTutorial(bool tutorialActive, bool tutorialFinished, bool newGameMiniGameVirus)
    {
        this.tutorialActive = tutorialActive;
        this.tutorialFinished = tutorialFinished;
        this.newGameMiniGameVirus = newGameMiniGameVirus;
    }
    public bool TutorialActive { get => tutorialActive; }
    public bool TutorialFinished { get => tutorialActive; }
    public bool NewGameMiniGameVirus { get => newGameMiniGameVirus; }
}
public class BotaoAntivirus : MonoBehaviour
{
    [Header("Referências")]
    public GameObject botao;
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject antivirusGroup;
    [SerializeField] private GameObject virusObjectMiniGame;
    [SerializeField] private PostsMoneyScriptableObjects _config;
    public AntivirusMinigame minigame;
    private bool tutorialActive = false;
    private bool oneTimeTutorial = false;
    // =========================================================
    // CLIQUE NO BOTÃO
    // =========================================================

    private void Start()
    {
        if (File.Exists(Application.persistentDataPath + "/virusminigame.json"))
            LoadMiniGame();       
    }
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
            _config.newGameMiniGameVirus = false;
            StopAllCoroutines();
            StartCoroutine(TutorialTimer());
            SaveMiniGame();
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
    private void SaveMiniGame()
    {
        MiniGameTutorial miniGameTutorial = new MiniGameTutorial(tutorialActive, oneTimeTutorial, _config.newGameMiniGameVirus);
        string json = JsonUtility.ToJson(miniGameTutorial);
        string path = Application.persistentDataPath + "/virusminigame.json";
        File.WriteAllText(path, json);
    }

    private void LoadMiniGame()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/virusminigame.json");
        MiniGameTutorial miniGameTutorial = JsonUtility.FromJson<MiniGameTutorial>(json);
        tutorialActive = miniGameTutorial.tutorialActive;
        oneTimeTutorial = miniGameTutorial.tutorialFinished;
        _config.newGameMiniGameVirus = miniGameTutorial.newGameMiniGameVirus;       
    }
    public void ActiveminigameLoad()
    {
        virusObjectMiniGame.SetActive(true);
        StartGame();
    }
}