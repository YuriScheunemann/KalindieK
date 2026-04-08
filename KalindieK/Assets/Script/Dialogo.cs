using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Dialogo : MonoBehaviour
{

    [Header("Sons")]
    [Space(10)]
    public AudioSource audioSource;
    public AudioClip[] falas;

    public static Dialogo Instance;
    [Header("Configura��es de UI")]
    public GameObject dialogPanel;
    public TextMeshProUGUI textDisplay;
    [Header("Conte�do")]
    [TextArea(3, 10)]
    public string[] message;
    private int index = 0;
    public int MaxIndex;
    [Header("Events")]
    public UnityEvent DialogoEnd;  
    [Header("Controle")]
    public bool iniciarAutomatico = true;
  
    
    private void Awake()
    {
        Instance = this;
    }
        private void Start()
    {
        if (iniciarAutomatico)
        {
        dialogPanel.SetActive(true);
        StartCoroutine(TypeDialogueText());
        }
    }

    public void StartDialogo()
    {
        public void StartDialogo()
{
    dialogPanel.SetActive(true);
    index = 0;

    StopAllCoroutines(); // evita bug
    StartCoroutine(TypeDialogueText());
}


    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (index >= MaxIndex)
            {
                HideDialog();
                DialogoEnd.Invoke();
            }
            NextSentence();
            StartCoroutine(TypeDialogueText());
        }
    }

    void NextSentence()
    {
        if (index < message.Length - 1)
        {
            index++;
            textDisplay.text = message[index];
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
        if (falas != null && index < falas.Length)
    {
        audioSource.clip = falas[index];
        audioSource.Play();
    }

        textDisplay.maxVisibleCharacters = 0;
        for (int i = 0; i <= message[index].Length; i++)
        {
            textDisplay.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.05f);
        }
    }
}
