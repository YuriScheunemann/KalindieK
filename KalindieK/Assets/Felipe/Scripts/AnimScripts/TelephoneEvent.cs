using UnityEngine;

public class TelephoneEvent : MonoBehaviour, TelephoneRing
{
    public AudioSource audioSource;

    public void TocarETrazerDialogo()
    {
        audioSource.loop = true;  
        audioSource.Play();

        Dialogo.Instance.StartDialogo();
    }

    public void PararTelefone()
    {
        audioSource.Stop();
    }
}
