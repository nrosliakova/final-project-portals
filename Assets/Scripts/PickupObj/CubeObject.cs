using UnityEngine;

namespace Door_Button
{
    public enum Shape
    {
        None = 0,
        Sphere = 1,
        Cube = 2
    }
    
    public class CubeObject : PickupObject
    {
        [Header("Cube Shape")]
        [SerializeField] public Shape shape;
    }
}