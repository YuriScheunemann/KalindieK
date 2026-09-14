using System;
using UnityEngine;
using DG.Tweening;

public class EnergyManager : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] float defaultMaxEnergy = 100f;
    [SerializeField] int energyPerPickup = 5;

    [SerializeField, Range(0f, 1f)]
    float startFractionOfMax = 1f;

    [Header("UI Energia")]
    [SerializeField] RectTransform energyImage;

    [Header("Limite da Barra")]
    [SerializeField] float emptyOffsetY = 100f;

    [Header("Animação")]
    [SerializeField] float animationDuration = 0.35f;
    [SerializeField] Ease animationEase = Ease.OutCubic;

    float currentEnergy;

    float fullHeight;
    float fullY;
    float emptyY;

    public event Action<float> OnEnergyChanged;

    void Start()
    {
        if (energyImage != null)
        {
            fullHeight = energyImage.sizeDelta.y;
            fullY = energyImage.anchoredPosition.y;
            emptyY = fullY - emptyOffsetY;
        }

        currentEnergy = MaxEnergy * startFractionOfMax;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, MaxEnergy);

        UpdateEnergyUI(false);

        OnEnergyChanged?.Invoke(currentEnergy);

        Debug.Log(
            "ENERGIA INICIAL: " +
            currentEnergy +
            " / " +
            MaxEnergy
        );
    }

    public float MaxEnergy
    {
        get
        {
            return defaultMaxEnergy;
        }
    }

    public int EnergyPerPickup
    {
        get
        {
            return energyPerPickup;
        }
    }

    public bool CanConsume(int amount)
    {
        if (amount <= 0)
            return true;

        return currentEnergy >= amount;
    }

    public bool Consume(int amount)
    {
        if (amount <= 0)
            return true;

        if (currentEnergy < amount)
        {
            Debug.Log(
                "SEM ENERGIA! Atual: " +
                currentEnergy +
                " | Necessária: " +
                amount
            );

            return false;
        }

        currentEnergy -= amount;

        currentEnergy =
            Mathf.Clamp(
                currentEnergy,
                0f,
                MaxEnergy
            );

        UpdateEnergyUI(true);

        OnEnergyChanged?.Invoke(
            currentEnergy
        );

        Debug.Log(
            "ENERGIA GASTA: -" +
            amount +
            " | RESTANTE: " +
            currentEnergy +
            " / " +
            MaxEnergy
        );

        return true;
    }

    public void RefillToMax()
    {
        currentEnergy = MaxEnergy;

        UpdateEnergyUI(true);

        OnEnergyChanged?.Invoke(
            currentEnergy
        );

        Debug.Log(
            "ENERGIA RECUPERADA: " +
            currentEnergy +
            " / " +
            MaxEnergy
        );
    }

    void UpdateEnergyUI(bool animate)
    {
        if (energyImage == null)
            return;

        float maxEnergy = MaxEnergy;

        if (maxEnergy <= 0f)
            return;

        float percentage =
            Mathf.Clamp01(
                currentEnergy /
                maxEnergy
            );

        float targetHeight =
            fullHeight *
            percentage;

        if (!animate)
        {
            Vector2 size =
                energyImage.sizeDelta;

            size.y = targetHeight;

            energyImage.sizeDelta = size;

            return;
        }

        energyImage.DOKill();

        energyImage
            .DOSizeDelta(
                new Vector2(
                    energyImage.sizeDelta.x,
                    targetHeight
                ),
                animationDuration
            )
            .SetEase(
                animationEase
            );
    }

    public float GetCurrentEnergy()
    {
        return currentEnergy;
    }

    public float GetEnergyPercentage()
    {
        if (MaxEnergy <= 0f)
            return 0f;

        return Mathf.Clamp01(
            currentEnergy /
            MaxEnergy
        );
    }

    public void AddEnergy(float amount)
    {
        if (amount <= 0f)
            return;

        float oldEnergy = currentEnergy;

        currentEnergy += amount;

        currentEnergy =
            Mathf.Clamp(
                currentEnergy,
                0f,
                MaxEnergy
            );

        float recovered =
            currentEnergy -
            oldEnergy;

        UpdateEnergyUI(true);

        OnEnergyChanged?.Invoke(
            currentEnergy
        );

        Debug.Log(
            "ENERGIA RECUPERADA: +" +
            recovered +
            " | ATUAL: " +
            currentEnergy +
            " / " +
            MaxEnergy
        );
    }
}