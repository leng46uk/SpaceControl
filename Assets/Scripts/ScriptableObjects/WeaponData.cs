using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    // ! Not keep weapon mount [/shot spawn] pos and dir here  >  is held on the weapon transform.

public GameObject ProjectilePrefab;

    [Header("Shot Rigidbody")]
    public float ShotLaunchSpeed = 50f;
    public float ShotMass = 0.1f;

    [Header("Shot Damage-Cause")]
    public float ShotContactDamage = 1f;
    public float ShotCollisionDamageScale = 1f;

    [Header("Shot Damageable")]
    [Tooltip("0 ANY CONTACT DESTROYS")] public float ShotHullIntegrity = 1f;
    [Tooltip("-1 INFINITE")] public float ShotRange = 100f;      // -1 for infinite.
    [Tooltip("-1 INFINITE")] public float ShotLifetime = 100f;      // -1 for infinite.
    
    [Header("Weapon Ammo")]
    public float ShotEnergyCost = 1;        // Energy required to fire.
    [Tooltip("-1 DOES NOT RELOAD")] public float ReloadDuration = 5f;          //
    public float ReloadEnergyCost = 5f;     // Energy for each reload TOTAL. NOT energy-per-time during reload, which is calculated.

    [Tooltip("-1 infinite ammo max")] public int AmmoCountMax = 100;  
    public int AmmoCountInitial = 50; 
    [Tooltip("-1 DOES NOT REGEN")] public float AmmoRegenDuration = 5f;     // Time to regen one ammo.
    public float AmmoRegenEnergyCost = 5f;   // Energy for each regen TOTAL. NOT energy-per-time during regen, which is calculated.

    
    
}