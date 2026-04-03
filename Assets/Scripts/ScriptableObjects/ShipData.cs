using UnityEngine;


[CreateAssetMenu(fileName = "ShipData", menuName = "Scriptable Objects/Ship Data")]
public class ShipData : ScriptableObject
{
    [Header("Thrusters")]
    public float ThrustForward = 10f;
    public float ThrustBack = 4f;
    public float ThrustSides = 4f;
    public float TurnRate = 100f; // degrees per second

    [Header("Energy")]
    public float EnergyStart = 100f;
    public float EnergyMax = 120f;
    public float EnergyRechargeRate = 1f;

    [Header("Physics")]
    public float PhysicsMass = 100f;
    
}