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

    private int selectedIndex = 0;
    private int columns;

    [Header("Game")]
    public float timeLeft = 30f;
    public float updateInterval = 0.5f;

    private string target;
    private bool active;

    // =========================================================
    // COMEÇAR
    // =========================================================

    public void StartMinigame()
    {
        StopAllCoroutines();

        SetupGrid();

        StartGame();

        StartCoroutine(
            UpdateNumbersRoutine()
        );
    }

    // =========================================================
    // GRID
    // =========================================================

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

        Debug.Log(
            "Cells: " +
            cells.Count
        );

        Debug.Log(
            "Columns: " +
            columns
        );
    }

    // =========================================================
    // COMEÇAR JOGO
    // =========================================================

    void StartGame()
    {
        timeLeft = 30f;

        GenerateTarget();

        FillGrid();

        SelectCell(0);

        active = true;
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        if (!active)
            return;

        HandleInput();

        timeLeft -= Time.deltaTime;

        timerText.text =
            Mathf.Ceil(timeLeft).ToString();

        // =====================================================
        // TEMPO ACABOU
        // =====================================================

        if (timeLeft <= 0)
        {
            active = false;

            Debug.Log(
                "ANTIVIRUS: tempo acabou!"
            );

            // Tratamento falhou
            if (GameState.Instance != null)
            {
                GameState.Instance
                    .FinishAntivirusTreatment(false);
            }
        }
    }

    // =========================================================
    // INPUT
    // =========================================================

    void HandleInput()
    {
        if (cells.Count == 0 || columns <= 0)
            return;

        int row =
            selectedIndex / columns;

        int col =
            selectedIndex % columns;

        if (Input.GetKeyDown(KeyCode.RightArrow))
            col++;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            col--;

        if (Input.GetKeyDown(KeyCode.DownArrow))
            row++;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            row--;

        int maxRow =
            Mathf.CeilToInt(
                (float)cells.Count / columns
            ) - 1;

        row = Mathf.Clamp(
            row,
            0,
            maxRow
        );

        col = Mathf.Clamp(
            col,
            0,
            columns - 1
        );

        int newIndex =
            row * columns + col;

        if (newIndex >= cells.Count)
            newIndex = cells.Count - 1;

        if (
            newIndex >= 0 &&
            newIndex < cells.Count
        )
        {
            SelectCell(newIndex);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            Confirm();
        }
    }

    // =========================================================
    // SELECIONAR
    // =========================================================

    void SelectCell(int index)
    {
        if (cells.Count == 0)
            return;

        cells[selectedIndex]
            .SetSelected(false);

        selectedIndex = index;

        cells[selectedIndex]
            .SetSelected(true);
    }

    // =========================================================
    // CONFIRMAR
    // =========================================================

    void Confirm()
    {
        string value =
            cells[selectedIndex].txt.text;

        // =====================================================
        // ACERTO
        // =====================================================

        if (value == target)
        {
            active = false;

            if (GameState.Instance != null)
            {
                // NÃO aumenta nem diminui a infecção.
                // Apenas elimina o vírus atual.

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

        // =====================================================
        // ERRO
        // =====================================================

        else
        {
            Debug.Log(
                "ANTIVIRUS: resposta errada!"
            );

            // Erro NÃO cria outro vírus.
            // Apenas continua o minigame.
        }
    }

    // =========================================================
    // TARGET
    // =========================================================

    void GenerateTarget()
    {
        target =
            Random.Range(
                1000,
                9999
            ).ToString();

        targetText.text = target;
    }

    // =========================================================
    // GRID
    // =========================================================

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

    // =========================================================
    // ATUALIZAR NÚMEROS
    // =========================================================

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

    // =========================================================
    // SUCESSO
    // =========================================================

    IEnumerator SuccessFlow()
    {
        popupAcerto.SetActive(true);

        popupText.text =
            "ACESSO LIBERADO";

        yield return new WaitForSeconds(
            2.5f
        );

        antivirusGroup.SetActive(false);

        popupAcerto.SetActive(false);

        sistemaSeguroPanel.SetActive(true);
    }
}