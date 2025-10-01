using System.Collections.Generic;
using UnityEngine;

public class ColorManager : MonoBehaviour
{
    [SerializeField] private List<Color> _colorList;
    
    public Color GetRandomColor()
    {
        var randomIndex = Random.Range(0, 3);
        return _colorList[randomIndex];
    }
}