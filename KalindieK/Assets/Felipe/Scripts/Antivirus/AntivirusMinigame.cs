using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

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

    int selectedIndex = 0;
    int columns;

    [Header("Game")]
    public float timeLeft = 30f;
    public float updateInterval = 0.5f;

    string target;
    bool active;

    public void StartMinigame()
    {
        StopAllCoroutines();

        SetupGrid();
        StartGame();

        StartCoroutine(UpdateNumbersRoutine());
    }

    void SetupGrid()
    {
        columns = grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount
            ? grid.constraintCount
            : 1;

        if (columns <= 0) columns = 1;

        cells = new List<NumberCells>(
            gridParent.GetComponentsInChildren<NumberCells>()
        );

        Debug.Log("Cells: " + cells.Count);
        Debug.Log("Columns: " + columns);
    }

    void StartGame()
    {
        timeLeft = 30f;

        GenerateTarget();
        FillGrid();
        SelectCell(0);

        active = true;
    }

    void Update()
    {
        if (!active) return;

        HandleInput();

        timeLeft -= Time.deltaTime;
        timerText.text = Mathf.Ceil(timeLeft).ToString();

        if (timeLeft <= 0)
        {
            GameState.Instance.IncreaseInfection(0.2f);
            active = false;
        }
    }

    void HandleInput()
    {
        if (cells.Count == 0 || columns <= 0) return;

        int row = selectedIndex / columns;
        int col = selectedIndex % columns;

        if (Input.GetKeyDown(KeyCode.RightArrow)) col++;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) col--;
        if (Input.GetKeyDown(KeyCode.DownArrow)) row++;
        if (Input.GetKeyDown(KeyCode.UpArrow)) row--;

        int maxRow = Mathf.CeilToInt((float)cells.Count / columns) - 1;

        row = Mathf.Clamp(row, 0, maxRow);
        col = Mathf.Clamp(col, 0, columns - 1);

        int newIndex = row * columns + col;

        if (newIndex >= cells.Count)
            newIndex = cells.Count - 1;

        if (newIndex >= 0 && newIndex < cells.Count)
            SelectCell(newIndex);

        if (Input.GetKeyDown(KeyCode.Return))
            Confirm();
    }

    void SelectCell(int index)
    {
        if (cells.Count == 0) return;

        cells[selectedIndex].SetSelected(false);

        selectedIndex = index;

        cells[selectedIndex].SetSelected(true);
    }

    void Confirm()
    {
        string value = cells[selectedIndex].txt.text;

        if (value == target)
        {
            GameState.Instance.CleanInfection(0.1f);

            GameState.Instance.ResetVirus();
            GameState.Instance.StopVirusTemporarily();
            VirusEventManager.Instance.EndVirus();
            GameState.Instance.SaveCheckpoint();


            active = false;
            StartCoroutine(SuccessFlow());
        }
        else
        {
            GameState.Instance.IncreaseInfection(0.05f);
        }
    }

    void GenerateTarget()
    {
        target = Random.Range(1000, 9999).ToString();
        targetText.text = target;
    }

    void FillGrid()
    {
        foreach (var c in cells)
        {
            c.SetNumber(Random.Range(1000, 9999).ToString());
        }

        if (cells.Count > 0)
            cells[Random.Range(0, cells.Count)].SetNumber(target);
    }

    IEnumerator UpdateNumbersRoutine()
    {
        while (true)
        {
            if (active)
                FillGrid();

            yield return new WaitForSeconds(updateInterval);
        }
    }

    IEnumerator SuccessFlow()
    {
        popupAcerto.SetActive(true);
        popupText.text = "ACESSO LIBERADO";

        yield return new WaitForSeconds(2.5f);

        antivirusGroup.SetActive(false);
        popupAcerto.SetActive(false);

        sistemaSeguroPanel.SetActive(true);
    }
}
