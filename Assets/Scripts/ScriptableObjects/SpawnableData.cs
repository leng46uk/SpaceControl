using UnityEngine;

[CreateAssetMenu(fileName = "SpawnableData", menuName = "Scriptable Objects/SpawnableData")]
public class SpawnableData : ScriptableObject
{
    // public string Name --is auto-created field.
    [Tooltip("UNIQUE IDENTIFIER")] public string Name;
    public DynamicObjectController Prefab;
    [Tooltip("null > USES Name")] public string ContainerName = null;

	[Header("Pos Vel Random")]
	public float SpeedLinearMin = 0f;
    public float SpeedLinearMax = 2f;

    public float SpeedAngularMin = 0f;
    public float SpeedAngularMax = 20f;
    [Tooltip("0 RANDOM DIR")] public float SpeedAngularDir = 0f;

    [Header("Rigidbody")]
	[SerializeField] public float Mass = 1f;

	[Header("Damageable")]
    [Tooltip("-1 INFINITE")] public float Range = -1f;      // -1 for infinite.
    [Tooltip("-1 INFINITE")] public float Lifetime = -1f;      // -1 for infinite.
    [Tooltip("0 ANY CONTACT DESTROYS")] public float HullIntegrity = 10f;

    [Header("Damage Cause")]
    public float ContactDamage = 0f;
    public float CollisionDamageScale = 1f;


    private void OnValidate()
    {
         if (Name == null || Name == "" || Name == " ")
        {
            Debug.LogError($"{name}: Name is required.", this);
        }

        if (Prefab == null)
        {
            Debug.LogError($"{name}: Prefab is required.", this);
        }

    }


}
