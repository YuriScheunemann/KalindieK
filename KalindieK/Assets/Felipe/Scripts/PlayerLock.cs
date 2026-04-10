using UnityEngine;

public class PlayerLock : MonoBehaviour
{
public FirstPersonMovement movement;
    public FirstPersonLook look;

    public void Travar()
    {
        movement.enabled = false;
        look.enabled = false;

    }

    public void Destravar()
    {
        movement.enabled = true;
        look.enabled = true;

    }
}