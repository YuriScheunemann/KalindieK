using UnityEngine;


public class ViewTxt : MonoBehaviour
{
    [SerializeField] private int _viewsNumberMax;
    [SerializeField] private int _viewsNumberPerSecond;
    [SerializeField] private int _viewsNumberPerTick;
    public ViewTxt(int viewsNumberMax, int viewsNumberPerSecond, int viewsNumberPerTick)
    {
        _viewsNumberMax = viewsNumberMax;
        _viewsNumberPerSecond = viewsNumberPerSecond;
        _viewsNumberPerTick = viewsNumberPerTick;
    }

}
