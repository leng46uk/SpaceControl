using UnityEngine;


[CreateAssetMenu(fileName = "DamageaData", menuName = "Scriptable Objects/Damage Data")]
public class DamageData : ScriptableObject
{
    [Header("Receive")]
    //public float EnergyIntegrityMax = 100f;
    //public float EnergyRegenRate = 10f;
    //public float EnergyRegenDelay = 3f;
    //public float EnergyRegenPowerCost = 1f;
    public float HullIntegrityStart = 100f;
    public float HullIntegrityMax = 112f;
    //public float HullRepairRate = 10f;
    //public float HullRepairDelay = 3f;
    //public float HullRepairPowerCost = 1f;

    [Header("Cause")]
    public float ContactDamage = 0f;       // Normal videogame hit damage
    public float CollisionDamageScale = 1f;    // Physics collision damage

    //[Header("Destruction")]
    //public bool  DestroyOnContact     = false;
    //public float DestructionModes  = [ ];

    
}
