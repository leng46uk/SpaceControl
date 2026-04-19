using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public GameObject ProjectilePrefab;

    public float ShotSpeed = 50f;
    // ! Not keep mount pos and dir here > is held on the weapon transform.
    public float ShotEnergy = 1;        // Energy required to fire.
    [Tooltip("-1 DOES NOT RELOAD")] public float ReloadDuration = 5f;          //
    public float ReloadEnergy = 5f;     // Energy for each reload TOTAL. NOT energy-per-time during reload --this is calculated.

    [Tooltip("-1 infinite ammo")] public int AmmoMax = 100;  
    [Tooltip("-1 infinite ammo-max")] public int AmmoStart = 100; 
    [Tooltip("-1 DOES NOT REGEN")] public float AmmoRegenDuration = 5f;
    public float AmmoRegenEnergy = 5f;


    
}