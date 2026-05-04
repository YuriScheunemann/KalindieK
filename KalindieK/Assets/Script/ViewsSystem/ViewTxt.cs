using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewViewSystem 
{
    [SerializeField] private List<NewViewSystem> _viewSystem;
    public List<NewViewSystem> ViewSystem { get => _viewSystem; set => _viewSystem = value; }    
    public int ViewsMax { get => _viewsNumberMax; }
    public int ViewsPerSecond { get => _viewsNumberPerSecond; }
}
public class ViewTxt : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ViewsPerSecondRoutine());
    }

    IEnumerator ViewsPerSecondRoutine()
    {
        while (true)
        {
            // Increment views here
            yield return new WaitForSeconds(1f); // Wait for 1 second before the next increment
        }
    }
}
