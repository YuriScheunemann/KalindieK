using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO;

[System.Serializable]
public class MiniGameStarted
{
    public bool miniGameActived;
    public string target;
    public float timeLeft;
    public MiniGameStarted(bool tutorialActive, string target, float timeLeft)
    {
        this.miniGameActived = tutorialActive;
        this.target = target;
        this.timeLeft = timeLeft;
    }
    public bool MiniGameActived { get => miniGameActived; }
    public string Target { get => target; }
    public float TimeLeft { get => timeLeft; }
}
public class AntivirusMinigame : MonoBehaviour
{
    [Header("Panels")]
    public GameObject antivirusGroup;
    public GameObject sistemaSeguroPanel;

    [Header("Popup")]
    public GameObject popupAcerto;
    public TMP_Text popupText;

    [Header("UI")]
    public TextMeshProUGUI targetText;
    public TextMeshProUGUI timerText;

    [Header("Grid")]
    public List<NumberCells> cells;
    public GridLayoutGroup grid;
    public Transform gridParent;

    private int selectedIndex = 0;
    private int columns;

    [Header("Game")]
    public float timeLeft = 30f;
    public float updateInterval = 0.5f;
    [Header("References")]
    BotaoAntivirus btnAntiVirus;

    private string target;
    private bool active = false;
    private bool _canSaveTime;
    private void Start()
    {
        if (File.Exists(Application.persistentDataPath + "/virusminigame.json"))
            LoadMiniGame();
    }
    public void StartMinigame()
    {
        StopAllCoroutines();

        SetupGrid();

        StartGame();

        StartCoroutine(
            UpdateNumbersRoutine()
        );
    }

    void SetupGrid()
    {
        columns =
            grid.constraint ==
            GridLayoutGroup.Constraint.FixedColumnCount
            ?
            grid.constraintCount
            :
            1;

        if (columns <= 0)
            columns = 1;

        cells = new List<NumberCells>(
            gridParent.GetComponentsInChildren<NumberCells>()
        );

        for (int i = 0; i < cells.Count; i++)
        {
            cells[i].SetMinigame(this, i);
        }
    }

    void StartGame()
    {
        if (!active) 
        {
            timeLeft = 30f;
            GenerateTarget();
        }     

        FillGrid();

        SelectCell(0);

        active = true;
    }

    void Update()
    {
        if (!active)
            return;

        timeLeft -= Time.deltaTime;
        if(_canSaveTime)
            StartCoroutine(SaveTime());

        timerText.text =
            Mathf.Ceil(timeLeft).ToString();

        if (timeLeft <= 0)
        {
            active = false;

            if (GameState.Instance != null)
            {
                GameState.Instance
                    .FinishAntivirusTreatment(false);
            }
        }
    }
    IEnumerator SaveTime()
    {
        bool canSave = false;
        _canSaveTime = canSave; 
        SaveMiniGame();
        yield return new WaitForSeconds(5f);
        canSave = false;
        _canSaveTime = canSave;
    }
    void SelectCell(int index)
    {
        if (cells.Count == 0)
            return;

        if (
            selectedIndex >= 0 &&
            selectedIndex < cells.Count
        )
        {
            cells[selectedIndex]
                .SetSelected(false);
        }

        selectedIndex = index;

        if (
            selectedIndex >= 0 &&
            selectedIndex < cells.Count
        )
        {
            cells[selectedIndex]
                .SetSelected(true);
        }
    }

    public void ClickCell(int index)
    {
        if (!active)
            return;

        if (index < 0 || index >= cells.Count)
            return;

        SelectCell(index);

        Confirm();
    }

    void Confirm()
    {
        if (!active)
            return;

        string value =
            cells[selectedIndex].txt.text;

        if (value == target)
        {
            active = false;
            SaveMiniGame();
            if (GameState.Instance != null)
            {
                GameState.Instance
                    .FinishAntivirusTreatment(true);
            }

            Debug.Log(
                "ANTIVIRUS: ACERTOU!"
            );

            StartCoroutine(
                SuccessFlow()
            );
        }
        else
        {
            Debug.Log(
                "ANTIVIRUS: resposta errada!"
            );
        }
    }

    void GenerateTarget()
    {
        target =
            Random.Range(
                1000,
                9999
            ).ToString();

        targetText.text = target;
        SaveMiniGame();
    }

    void FillGrid()
    {
        foreach (var c in cells)
        {
            c.SetNumber(
                Random.Range(
                    1000,
                    9999
                ).ToString()
            );
        }

        if (cells.Count > 0)
        {
            cells[
                Random.Range(
                    0,
                    cells.Count
                )
            ].SetNumber(target);
        }
    }

    IEnumerator UpdateNumbersRoutine()
    {
        while (true)
        {
            if (active)
                FillGrid();

            yield return new WaitForSeconds(
                updateInterval
            );
        }
    }

    IEnumerator SuccessFlow()
    {
        popupAcerto.SetActive(true);

        popupText.text =
            "ACESSO LIBERADO";

        yield return new WaitForSeconds(2.5f);

        antivirusGroup.SetActive(false);

        popupAcerto.SetActive(false);

        sistemaSeguroPanel.SetActive(true);
        StartCoroutine(DesactiveSuccesPainel());
    }
    IEnumerator DesactiveSuccesPainel()
    {
        yield return new WaitForSeconds(2f);
        sistemaSeguroPanel.SetActive(false);
    }
    public void HoverCell(int index)
    {
        if (!active)
            return;

        if (index < 0 || index >= cells.Count)
            return;

        if (index == selectedIndex)
            return;

        SelectCell(index);
    }
    private void SaveMiniGame()
    {
        MiniGameStarted miniGameStarted = new MiniGameStarted(active, target, timeLeft);
        string json = JsonUtility.ToJson(miniGameStarted);
        string path = Application.persistentDataPath + "/virusminigame.json";
        File.WriteAllText(path, json);
    }

    private void LoadMiniGame()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/virusminigame.json");
        MiniGameStarted miniGameStarted = JsonUtility.FromJson<MiniGameStarted>(json);
        active = miniGameStarted.miniGameActived;
        target = miniGameStarted.target;
        timeLeft = miniGameStarted.timeLeft;
        if (active == true)
            btnAntiVirus.ActiveminigameLoad();
    }
}