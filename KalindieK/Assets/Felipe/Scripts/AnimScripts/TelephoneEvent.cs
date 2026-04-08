using UnityEngine;

public class TelephoneEvent : MonoBehaviour, TelephoneRing
{
    public AudioSource audioSource;

    public void TocarETrazerDialogo()
    {
        audioSource.Play();

        Dialogo.Instance.StartDialogo();
    }
}
