using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Dialogo : MonoBehaviour
{
    public static Dialogo Instance;
    [Header("Configurações de UI")]
    public GameObject dialogPanel;
    public TextMeshProUGUI textDisplay;
    [Header("Conteúdo")]
    [TextArea(3, 10)]
    public string[] message;
    private int index;
    public int MaxIndex;
    [Header("Events")]
    public UnityEvent DialogoEnd;    
    
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        dialogPanel.SetActive(true);
        index = 0;
        if (message.Length > 0)
            textDisplay.text = message[index];
        StartCoroutine(TypeDialogueText());
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            NextSentence();
        }
    }

    void NextSentence()
    {
        if (index < message.Length - 1)
        {
            index++;
            textDisplay.text = message[index];
        }
        if (index >= MaxIndex)
        {
            HideDialog();
            DialogoEnd.Invoke();                     
        }
    }

    void HideDialog()
    {
        textDisplay.text = "";
        dialogPanel.SetActive(false);
    }

    IEnumerator TypeDialogueText()
    {
        textDisplay.text = message[index];
        textDisplay.maxVisibleCharacters = 0;
        for (int i = 0; i <= message[index].Length; i++)
        {
            textDisplay.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.05f);
        }
    }
}
