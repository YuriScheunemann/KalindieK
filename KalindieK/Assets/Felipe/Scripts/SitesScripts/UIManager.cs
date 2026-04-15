/*using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MoneyUIManager : MonoBehaviour
{
    [Header("Lista de objetos que geram dinheiro")]
    public List<GameObject> moneyObjects;

    [Header("UI")]
    public TextMeshProUGUI totalText;

    //private List<IMoneySource> sources = new List<IMoneySource>();

    void Start()
    {
        // pega todos os scripts automaticamente
        foreach (GameObject obj in moneyObjects)
        {
            //IMoneySource source = obj.GetComponent<IMoneySource>();

            if (source != null)
            {
                sources.Add(source);
            }
            else
            {
                Debug.LogWarning(obj.name + " n�o tem IMoneySource!");
            }
        }
    }

    void Update()
    {
        float total = 0f;

        foreach (var source in sources)
        {
            total += source.GetMoneyPerSecond();
        }

        totalText.text = "Renda: $" + total.ToString("F0") + "/s";
    }
}*/
