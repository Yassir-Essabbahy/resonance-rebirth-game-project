using UnityEngine;

public class ColorManager : MonoBehaviour
{
    [Header("controlling the misaha of colors from her : ")]
    [Range(1f, 50f)]
    public float radiusSize = 10f; 

    public static float currentRadius;

    void Update()
    {
        currentRadius = radiusSize;
    }
}   