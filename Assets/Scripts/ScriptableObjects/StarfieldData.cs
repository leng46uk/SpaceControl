using UnityEngine;

[CreateAssetMenu( fileName = "StarfieldData", menuName = "Scriptable Objects/Starfield")]
public class StarfieldData : ScriptableObject
{
    [Header("Distribution")]
    public int RandomSeed = 0000;
    public int StarCount = 10000;
    public float Radius = 100f;

    [Header("Appearance")]
    public Color[] Palette = new Color[] { Color.white };
    public Vector2 BrightnessRange = new(0.2f, 1.0f);
    public Vector2 SizeRange = new(0.1f, 1.0f);

    [Header("Animation")]
    public bool TwinkleEnabled = false;
    public float TwinkleRate = 1f;

    [Header("Movement")]
    [Range(0f, 1f)]
    public float RotationFactor = 0.25f;
    
}