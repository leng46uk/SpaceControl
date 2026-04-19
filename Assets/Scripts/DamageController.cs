using UnityEngine;
using System.Collections;
//using System.Collections.Generic;


public class DamageController : MonoBehaviour
{

    [SerializeField] private DamageData _damageData;
    //public DamageableData DamageableData => _damageableData;

    //[SerializeField] private float _maxEnergyIntegrity = 100f;
    //private float _hullIntegrityMax = 100f;
    //[SerializeField] private float _energyRegenRate = 10f;          // Integrity per second
    //[SerializeField] private float _energyRegenPowerCost = 1f;      // Ship energy per unit of integrity regen
    //[SerializeField] private float _energyRegenDelay = 3f;          // Seconds after last hit before regen resumes

    //private float _energyIntegrity;
    private float _hullIntegrity;
    public float HullIntegrity => _hullIntegrity;

    private bool  _destroyed = false;
    public bool  Destroyed => _destroyed;

    public float HullIntegrityMax => _damageData.HullIntegrityMax;
    //private float _energyRegenTimer;                                 // Counts UP to _energyRegenDelay

    // Must be set for energy regen to function.
    // Null (default) = no regen -- correct for asteroids, structures, anything without a power source.
    // Ships call this from Awake() with TryUseEnergy.
    // Shield segments call this with the parent ship's TryUseEnergy.
    //private System.Func<float, bool> _tryUseEnergy;

    //public float EnergyIntegrity => _energyIntegrity;
    
    //public float MaxEnergyIntegrity => _maxEnergyIntegrity;
    
    //public bool EnergyUp => _energyIntegrity > 0f;

    //public event System.Action                  OnEnergyDepleted;   // Energy integrity just reached zero
    //public event System.Action<float, float>    OnDamaged;          // (energyDamage, hullDamage) actually applied
    public event System.Action<float>   OnDamaged;
    public event System.Action<float>   OnDestroyed;


    private void Awake()
    {
        if(_damageData == null)
        {
            Debug.LogError("DamageController " + name + " _damageData not set !");
            return;
        }

        //_energyIntegrity = _maxEnergyIntegrity;
        _hullIntegrity = _damageData.HullIntegrityStart;
        //_energyRegenTimer = 0f;
    }

/*
    public void SetEnergySource(System.Func<float, bool> tryUseEnergy)
    {
        _tryUseEnergy = tryUseEnergy;
    }
*/

    private void FixedUpdate()
    {
        //UpdateEnergyRegen();
    }

/*
    private void UpdateEnergyRegen()
    {
        if (_tryUseEnergy == null) return;                          // No energy source -- no regen
        if (_energyIntegrity >= _maxEnergyIntegrity) return;

        // Wait out the regen delay after last hit
        if (_energyRegenTimer < _energyRegenDelay)
        {
            _energyRegenTimer += Time.fixedDeltaTime;
            return;
        }

        float regen_amount = _energyRegenRate * Time.fixedDeltaTime;
        float power_cost = regen_amount * _energyRegenPowerCost;

        if (!_tryUseEnergy(power_cost)) return;                     // Insufficient ship energy -- regen stalls

        _energyIntegrity = Mathf.Min(_maxEnergyIntegrity, _energyIntegrity + regen_amount);
    }
*/

    //public void ReceiveDamage(float hullDamage, float energyDamage)
    public void ReceiveDamage(float hullDamage)
    {
        if (_hullIntegrity <= 0f) return;

/*
        float actual_energy_damage = 0f;
        float actual_hull_damage = 0f;

        // --- Energy layer first ---
        if (energyDamage > 0f && _energyIntegrity > 0f)
        {
            float prev_energy = _energyIntegrity;
            _energyIntegrity = Mathf.Max(0f, _energyIntegrity - energyDamage);
            actual_energy_damage = prev_energy - _energyIntegrity;

            // Reset regen delay timer on every hit
            _energyRegenTimer = 0f;

            if (_energyIntegrity <= 0f)
            {
                OnEnergyDepleted?.Invoke();
            }
                
        }
*/

        // --- Hull only reachable when energy is fully down ---
        //if (_energyIntegrity <= 0f && hullDamage > 0f)
        //{
            //float prev_hull = _hullIntegrity;
            //_hullIntegrity = Mathf.Max(0f, _hullIntegrity - hullDamage);
            //actual_hull_damage = prev_hull - _hullIntegrity;

        //}

        //if (actual_energy_damage > 0f || actual_hull_damage > 0f)

        if(hullDamage == 0) return;

        _hullIntegrity -= hullDamage;

        //if(hullDamage > 0)
        //{
        OnDamaged?.Invoke(hullDamage);

        
        //}

        if (_hullIntegrity <= 0f)
        {
            OnDestroyed?.Invoke(_hullIntegrity);
            StartCoroutine(DestructionSequence());
        }

        if(_hullIntegrity > _damageData.HullIntegrityMax)
        {
            _hullIntegrity = _damageData.HullIntegrityMax;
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
        // Deal damage to whatever we hit

        var target = collision.gameObject.GetComponent<DamageController>();
        if (target == null)
        {
            Debug.LogError("DamageController " + name + " OnCollisionEnter  collision target DamageController null !");
            return;
        }

        float contact_damage = 0f;
        if(_damageData.ContactDamage != 0f)
        {
            contact_damage = _damageData.ContactDamage;
        }

        float collision_damage = 0f;
        if (_damageData.CollisionDamageScale != 0f)
        {
            collision_damage = collision.impulse.magnitude * _damageData.CollisionDamageScale;
        }

        float damage = contact_damage + collision_damage;
        if (damage != 0f)
        {
            target.ReceiveDamage(damage);
        }

    }

    private IEnumerator DestructionSequence()
    {
        // Disable collider immediately so no further collisions
        var collider = GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogError("DamageController " + name + " DestructionSequence  collider null !");
        }
        collider.enabled = false;

        // Listeners handle visuals, VFX, disabling input etc via OnDestroyed

        //yield return new WaitFrames(1);
        yield return StartCoroutine(CoroutineUtils.WaitFrames(1));

        Destroy(gameObject);
    }

}