using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Machine : MonoBehaviour
{
    [SerializeField] float sodaPrice = 10f;
    [SerializeField] float interactionDistance = 3f;

    [SerializeField] MoneyManager moneyManager;

    [SerializeField] Transform player;
    [SerializeField] Camera playerCamera;

    [SerializeField] Transform spawnPoint;
    [SerializeField] Transform drinkPoint;

    [SerializeField] GameObject sodaPrefab;
    [SerializeField] Vector3 drinkRotation = new Vector3(25f, 10f, 15f);
    [SerializeField] float rotationDuration = 0.4f;

    [SerializeField] ParticleSystem spawnParticle;
    [SerializeField] float drinkDuration = 2f;

    [SerializeField] float dropDuration = 0.5f;
    [SerializeField] float pickupDuration = 0.4f;
    [SerializeField] Ease dropEase = Ease.OutBounce;
    [SerializeField] Ease pickupEase = Ease.InOutQuad;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip buySound;
    [SerializeField] AudioClip drinkSound;

    GameObject currentSoda;
    bool sodaAvailable;
    bool drinking;

    void Update()
    {
        if (player == null)
            return;

        if (drinking)
            return;

        if (sodaAvailable && currentSoda != null)
        {
            TryPickupSoda();
            return;
        }

        TryBuySoda();
    }

    void TryBuySoda()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance > interactionDistance)
            return;

        if (!Input.GetButtonDown("Fire1"))
            return;

        if (sodaPrefab == null || spawnPoint == null || moneyManager == null)
            return;

        //bool bought = moneyManager.SpendMoney(sodaPrice);

        //if (!bought)
            //return;

        if (audioSource != null && buySound != null)
        {
            audioSource.PlayOneShot(buySound);
        }

        SpawnSoda();
    }

    void SpawnSoda()
    {
        currentSoda = Instantiate(sodaPrefab, spawnPoint.position + Vector3.up, spawnPoint.rotation);
        sodaAvailable = true;

        Rigidbody rb = currentSoda.GetComponent<Rigidbody>();

        if (rb != null)
            rb.isKinematic = true;

        if (spawnParticle != null)
        {
            spawnParticle.transform.position = spawnPoint.position;
            spawnParticle.Play();
        }

        currentSoda.transform.DOMove(spawnPoint.position, dropDuration)
            .SetEase(dropEase)
            .SetLink(currentSoda);
    }

    void TryPickupSoda()
    {
        if (!Input.GetButtonDown("Fire1"))
            return;

        if (currentSoda == null || playerCamera == null)
            return;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            return;

        if (hit.transform != currentSoda.transform && !hit.transform.IsChildOf(currentSoda.transform))
            return;

        StartDrinking();
    }

    void StartDrinking()
    {
        if (currentSoda == null)
            return;

        drinking = true;
        sodaAvailable = false;

        if (audioSource != null && drinkSound != null)
        {
            audioSource.PlayOneShot(drinkSound);
        }

        Rigidbody rb = currentSoda.GetComponent<Rigidbody>();

        if (rb != null)
            rb.isKinematic = true;

        Collider[] colliders = currentSoda.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        currentSoda.transform.SetParent(playerCamera.transform, true);

        if (drinkPoint == null)
        {
            FinishDrinking();
            return;
        }

        Sequence pickupSequence = DOTween.Sequence();

        pickupSequence.Join(
            currentSoda.transform.DOMove(drinkPoint.position, pickupDuration)
                .SetEase(pickupEase)
        );

        pickupSequence.Join(
            currentSoda.transform.DORotate(
                currentSoda.transform.eulerAngles + drinkRotation,
                rotationDuration
            ).SetEase(Ease.InOutQuad)
        );

        pickupSequence.SetLink(currentSoda);
        pickupSequence.OnComplete(FinishDrinking);
    }

    void FinishDrinking()
    {
        if (currentSoda == null)
        {
            drinking = false;
            return;
        }

        Sequence drinkSequence = DOTween.Sequence();

        drinkSequence.AppendInterval(drinkDuration);

        drinkSequence.Append(
            currentSoda.transform.DOScale(Vector3.zero, 0.3f)
                .SetEase(Ease.InBack)
        );

        drinkSequence.OnComplete(() =>
        {
            if (currentSoda != null)
                Destroy(currentSoda);

            currentSoda = null;
            drinking = false;
        });
    }
}