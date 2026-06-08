using UnityEngine;
using System.Collections;
//using System.Collections.Generic;


public class DamageableController : MonoBehaviour
{
    // 
    // ! Not have a DamageableData scriptable object --damageabe values are set by ShipController, ProjectileController (etc.)
    //

    private float _hullIntegrity;
    public float HullIntegrity => _hullIntegrity;
    public void SetHullIntegrity(float val) => _hullIntegrity = val;
    

    private float _hullIntegrityInitial;
    public float HullIntegrityInitial => _hullIntegrityInitial;
    public void SetHullIntegrityInitial(float val) => _hullIntegrityInitial = val;

    private float _hullIntegrityMax;
    public float HullIntegrityMax => _hullIntegrityMax;
    public void SetHullIntegrityMax(float val) => _hullIntegrityMax = val;


    private bool _isDestroyedFlag;
    public bool IsDestroyedFlag => _isDestroyedFlag;
 
    private float _contactDamage;
    public float ContactDamage => _contactDamage;
    public void SetContactDamage(float val) => _contactDamage = val;
    
    private float _collisionDamageScale;
    public float CollisionDamageScale => _collisionDamageScale;
    public void SetCollisionDamageScale(float val) => _collisionDamageScale = val;
    
    //private float _energyRegenTimer;                                 // Counts UP to _energyRegenDelay

    // Must be set for energy regen to function.
    // Null (default) = no regen -- correct for asteroids, structures, anything without a power source.
    // Ships call this from Awake() with TryUseEnergy.
    // Shield segments call this with the parent ship's TryUseEnergy.
    //private System.Func<float, bool> _tryUseEnergy;

    //public float EnergyIntegrity => _energyIntegrity;
    
    //public float MaxEnergyIntegrity => _maxEnergyIntegrity;
    
    
    //public bool EnergyUp => _energyIntegrity > 0f;



    public const float COLLISION_HULL_DAMAGE_SCALE_FACTOR = 0.1f;      
    // Scale factor for to balance between > contact damage [instantaneous] vs physics-collision damage.


    //public event System.Action                  OnEnergyDepleted;   // Energy integrity just reached zero
    //public event System.Action<float, float>    OnDamaged;          // (energyDamage, hullDamage) actually applied
    public event System.Action<float>   OnDamaged;
    public event System.Action<float>   OnDestroyed;


    private void Awake()
    {
        //Debug.Log("DamageableController " + name + " Awake");
    }


    private void FixedUpdate()
    {
    }


    public void ReceiveDamage(float hullDamage)
    {
        //Debug.Log("DamageableController " + name + " ReceiveDamage: " + hullDamage);

        if (_isDestroyedFlag == true) return;
        if (_hullIntegrity < 0f) return;
        
        if(_hullIntegrity == 0)
        {
            //Debug.LogError("DameagableController " + name + " ReceiveDamage  --_hullIntegrity 0 !");
            //return;
        }

        if(hullDamage == 0)
        {
            //Debug.Log("DameagableController " + name + " ReceiveDamage  --hullDamage 0 !");
            //return;
        }
        
        _hullIntegrity -= hullDamage;

        OnDamaged?.Invoke(hullDamage);

        if (_hullIntegrity <= 0f)
        {
            HandleDestroyed();
        }

        if(_hullIntegrity > _hullIntegrityMax)
        {
            _hullIntegrity = _hullIntegrityMax;
        }
        
    }


/*
    public void RepairHull(float val)
    {
        //if (_hullIntegrity <= 0f) return;                           // Already destroyed
        //_hullIntegrity = Mathf.Min(_maxHullIntegrity, _hullIntegrity + amount);
        _hullIntegrity += val;

        if(_hullIntegrity > _hullIntegrityMax)
        {
            _hullIntegrity = _hullIntegrityMax;
        }

    }
*/

/*
    public void RechargeEnergy(float amount)
    {
        _energyIntegrity = Mathf.Min(_maxEnergyIntegrity, _energyIntegrity + amount);
    }
*/

/*
    public void Repair()
    {
        //_energyIntegrity = _maxEnergyIntegrity;
        _hullIntegrity = _hullIntegrityMax;
        //_energyRegenTimer = 0f;
    }
*/


    private void OnCollisionEnter(Collision collision)
    {
        //
        // Deal damage to whatever we hit
        //

        var target_dc = collision.gameObject.GetComponent<DamageableController>();
        if (target_dc == null)
        {
            Debug.LogError("" + name + " OnCollisionEnter  collision target_dc: " + collision.gameObject.name + " --DameageableController null !");
            return;
        }

        //Debug.Log("DamageableController " + name + " OnCollisionEnter  target_dc: " + target_dc);

        float total_damage = 0f;

        if(_contactDamage != 0f)
        {
            total_damage += _contactDamage;
        }

        if (_collisionDamageScale != 0f)
        {
            float collision_damage = collision.impulse.magnitude * _collisionDamageScale * COLLISION_HULL_DAMAGE_SCALE_FACTOR;
            //Debug.Log("DamageableController " + name + " OnCollisionEnter  target_dc: " + target_dc + ", con_dam: " + _contactDamage + ", col_dam: " + collision_damage);
            total_damage += collision_damage;
        }

        //if (total_damage != 0f)
        //{
            target_dc.ReceiveDamage(total_damage);
        //}

    }


    private void HandleDestroyed()
    {
        _isDestroyedFlag = true;

        // Disable collider immediately so no further collisions
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogError("DamageableController " + name + " DestructionSequence  collider null !");
        }
        collider.enabled = false;

        Transform quad = transform.Find("Quad");
        MeshRenderer quad_meshRenderer = quad.GetComponent<MeshRenderer>();
        quad_meshRenderer.enabled = false;

        OnDestroyed?.Invoke(_hullIntegrity);
        StartCoroutine( DestructionSequence() );

    }


    private IEnumerator DestructionSequence()
    {
        //Debug.Log("DamageableController " + name + " DestructionSequence  start");

        //
        // Listeners handle visuals, VFX, disabling input etc via OnDestroyed
        //

        yield return StartCoroutine(CoroutineUtils.WaitFrames(1));

        Destroy(gameObject);
    }


}