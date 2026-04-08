using UnityEngine;

public class TimeLineManager : MonoBehaviour
{
 public MonoBehaviour playerMove;
public MonoBehaviour mouseLook;
public Camera camPlayer;
public Camera camTimeline;

public void DesativarPlayer()
{
    playerMove.enabled = false;
    mouseLook.enabled = false;
}

public void AtivarPlayer()
{
    playerMove.enabled = true;
    mouseLook.enabled = true;
}


public void AtivarTimeline()
{
    camPlayer.enabled = false;
    camTimeline.enabled = true;
}

public void VoltarPlayer()
{
    camPlayer.enabled = true;
    camTimeline.enabled = false;
}

}