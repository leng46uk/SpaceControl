using UnityEngine;


[CreateAssetMenu(fileName = "ShipData", menuName = "Scriptable Objects/ShipData")]
public class ShipData : ScriptableObject
{
    public float ThrustersLinearForceScale = 10f;
    [Header("Thruster Force Linear")]
    public float ThrustForward = 10f;
    public float ThrustBack = 4f;
    public float ThrustSides = 4f;
    
    [Header("Thruster Force Turn")]
    public float TurnForce = 100f;
    public float TurnForceScale = 1f;

    [Header("Energy")]
    public float EnergyInitial = 100f;
    public float EnergyMax = 110f;
    public float EnergyRechargeRate = 1f;

    [Header("Physics")]
    public float PhysicsMass = 100f;

    [Header("Damageable")]
    public float HullIntegrityInitial = 10f;
    public float HullIntegrityMax = 10f;
    
    [Header("Damage Cause")]
    public float ContactDamage = 0f;
    public float CollisionDamageScale = 1f;

    
}