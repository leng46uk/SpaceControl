using UnityEngine;


[CreateAssetMenu(fileName = "ShipData", menuName = "Scriptable Objects/Ship")]
public class ShipData : ScriptableObject
{
    
    [Header("Thruster Force Linear")]
    public float ThrustForward = 10f;
    public float ThrustBack = 4f;
    public float ThrustLeft = 4f;
    public float ThrustRight = 4f;
    public float ThrustersLinearForceScale = 10f;
    
    [Header("Thruster Force Turn")]
    public float TurnForce = 100f;
    public float TurnForceScale = 1f;

    [Header("Energy")]
    public float EnergyInitial = 100f;
    public float EnergyMax = 110f;
    public float EnergyRechargeRate = 1f;

    [Header("Physics")]
    public float Mass = 100f;

    [Header("Damageable")]
    public float HullIntegrityInitial = 10f;
    public float HullIntegrityMax = 10f;
    
    [Header("Damage Cause")]
    public float ContactDamage = 0f;
    public float CollisionDamageScale = 1f;


    // Linear thruster force by type. Turn thrusters (TurnCW / TurnCCW) use TurnForce instead.
    public float GetThrustForce(ThrusterType t)
    {
        switch (t)
        {
            case ThrusterType.Forward: return ThrustForward;
            case ThrusterType.Back:    return ThrustBack;
            case ThrusterType.Left:    return ThrustLeft;
            case ThrusterType.Right:   return ThrustRight;
            default:                   return 0f;
        }
    }


}