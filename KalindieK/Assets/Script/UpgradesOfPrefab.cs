using UnityEngine;

public class UpgradesOfPrefab : MonoBehaviour
{
    public GameObject[] upgrades;

    public static bool[] upgradesStatus;
    void Start()
    {
        upgradesStatus = new bool[upgrades.Length];
    }
}
