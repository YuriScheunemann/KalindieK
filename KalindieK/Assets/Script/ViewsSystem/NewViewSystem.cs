using UnityEngine;

public class NewViewSystem
{
    [SerializeField] private GameObject viewPrefab;
    private ViewTxt viewScript;
    [SerializeField] private bool isCoroutineRunning = false;

    public NewViewSystem (GameObject viewPrefab)
    {
        viewScript = viewPrefab.GetComponentInChildren<ViewTxt>();
        Debug.Log("ViewTxt component found: " + (viewScript != null));
        /* this.viewPrefab = viewPrefab;
         viewScript = viewPrefab.GetComponent<ViewTxt>();*/
    }
}
