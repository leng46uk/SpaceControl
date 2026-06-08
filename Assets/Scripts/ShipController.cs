using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(DynamicObjectController))]
//[RequireComponent(typeof(DamageableController))]
public class ShipController : MonoBehaviour
{
    private Rigidbody _rb;
    public Rigidbody Rigidbody => _rb;
 
    private DynamicObjectController _doc;
    public DynamicObjectController DynamicObjectController => _doc;
    public Collider Collider => _doc.Collider;

    private DamageableController _damageableController;
    public DamageableController DamageableController => _damageableController;

    [SerializeField] private ShipData _shipData;
    [SerializeField] private WeaponController _weaponPrimary;
    [SerializeField] private WeaponController _weaponSecondary;

    private float _energy;      // Ship energy for weapons, engines, and special.
    public float Energy => _energy;

    // Input trigger values --floats not bool because for to allown analogue input :D
    private float _inputThrustForward;
    private float _inputThrustBack;
    private float _inputThrustLeft;
    private float _inputThrustRight;
    private float _inputTurnClockwise;
    private float _inputTurnWiddershins;
    private float _inputFirePrimary;
    private float _inputFireSecondary;


    public void InputThrustForward(float val) => _inputThrustForward = val;   // 0..1
    public void InputThrustBack(float val) => _inputThrustBack = val;   // 0..1
    public void InputThrustLeft(float val) => _inputThrustLeft = val;   // 0..1
    public void InputThrustRight(float val) => _inputThrustRight = val;   // 0..1
    public void InputTurnClockwise(float val) => _inputTurnClockwise = val; // 0..1
    public void InputTurnWiddershins(float val) => _inputTurnWiddershins = val; // 0..1
    public void InputFirePrimary(float val) => _inputFirePrimary = val; // 0..1
    public void InputFireSecondary(float val) => _inputFireSecondary = val; // 0..1

    private float _momentOfInertia;
    private const float MOMENT_OF_INERTIA_SCALE_FACTOR = 0.001f;


    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if(_rb == null)
        {
            Debug.LogError("ShipController " + name + " Rigidbody null !");
            return;
        }

        _doc = GetComponent<DynamicObjectController>();
        if(_doc == null)
        {
            Debug.LogError("ShipController " + name + " _doc null !");
            return;
        }

        _damageableController = GetComponent<DamageableController>();
        if(_damageableController == null)
        {
            Debug.LogError("ShipController " + name + " _damageableController null !");
            return;
        }
        _damageableController.OnDamaged += HandleDamaged;
        _damageableController.OnDestroyed += HandleDestroyed;
        //_damageableController.SetDynamicObjectC

        GetWeapons();           // Is separate for auto-update in editor
        
        //
        // Assign non-dynamic ship data to SC here.
        //

        if(_shipData == null)
        {
            //Debug.LogError("ShipController " + name + " _shipData not assigned !");
            return;
        }

        _rb.mass = _shipData.PhysicsMass;
        _momentOfInertia = CalcMomentOfInertia(_rb.mass, _doc.Collider, MOMENT_OF_INERTIA_SCALE_FACTOR);

        //
        // Values from ShipData and DamageableData are set in Start.
        //

    }


    float CalcMomentOfInertia(float mass, Collider collider, float inertiaScale)
    {
        //float mass = rb.mass;
        float radius = collider.bounds.extents.magnitude;
        return inertiaScale * mass * radius * radius;
    }


    private void GetWeapons()
    {
        if(_shipData == null) return;

        _weaponPrimary = GetWeapon("WeaponPrimary");
        if (_weaponPrimary)
        {
            _weaponPrimary.SetParentShip(this);
        }

        _weaponSecondary = GetWeapon("WeaponSecondary");
        if (_weaponSecondary)
        {
            _weaponSecondary.SetParentShip(this);
        }

        //Debug.Log("ShipController " + name + " GetWeapons --_wP: " + _weaponPrimary + ", _wS: " + _weaponSecondary);
    }


    private WeaponController GetWeapon(string goName)
    {
        // Separated from InitialiseWeapons because  > for to auto-update in editor.
        
        Transform weapon_transform = transform.Find(goName);
        if(weapon_transform == null)
        {
            //Debug.LogError("ShipController " + name + " GetWeapons --missing WeaponPrimary gameObject  !");
            return null;
        }

        WeaponController weapon_wc = weapon_transform.gameObject.GetComponent<WeaponController>();
        if(weapon_wc == null)
        {
            //Debug.LogError("ShipController " + name + "GetWeapons --_weaponPrimary WeaponController null !");
            return null;
        }

        WeaponData weapon_wd = weapon_wc.WeaponData;
        if(weapon_wd == null)
        {
            //Debug.LogError("ShipController " + name + "GetWeapons --_weaponPrimary WeaponData null !");
            return null;
        }

        //Debug.Log("ShipController " + name + " GetWeapon Got WeaponData: " + weapon_wd.name);
        
        weapon_wc.name = name + "_" + weapon_wd.name;

        return weapon_wc; 
    }

    
    private void OnEnable()
    {
        //
        #if UNITY_EDITOR
        //

        //
        #endif
        //
    }


    // Auto get ship data if same name exists...
    
    private void OnValidate()
    {   
        //
        #if UNITY_EDITOR
        //

            // Auto-assign weapons :D
            if(_weaponPrimary == null || _weaponSecondary == null)
            {
                GetWeapons();
            }

        //
        #endif
        //
    }



    private void Start()
    {
        //Debug.Log("ShipController " + name + " Start");

        //
        // ShipController
        //

        if(_shipData == null)
        {
            Debug.Log("ShipController " + name + " Start --_shipData null");
            return;
        }

        _energy = _shipData.EnergyInitial;

        //
        // DamageableController
        //

        _damageableController.SetHullIntegrityInitial( _shipData.HullIntegrityInitial );
        _damageableController.SetHullIntegrity( _shipData.HullIntegrityInitial );
        _damageableController.SetHullIntegrityMax( _shipData.HullIntegrityMax );
        
        _damageableController.SetContactDamage( _shipData.ContactDamage );
        _damageableController.SetCollisionDamageScale( _shipData.CollisionDamageScale );
        
        //
        // Spawn container 
        //

        //Transform _spawnContainer = SpawnController.Instance.

    }



    private void FixedUpdate()
    {
        if(_shipData == null) return;

        DoEnergyRegen();

        DoInputsThrustersLinear();
        DoInputsThrustersTurn();
        DoInputsFire();
       
        
    }


    private void DoEnergyRegen()
    {
        if(_shipData == null) return;
        
        if(_energy >= _shipData.EnergyMax) return;
       
        _energy += _shipData.EnergyRechargeRate * Time.fixedDeltaTime;
        
        if(_energy > _shipData.EnergyMax)
        {
            _energy = _shipData.EnergyMax;
        }

        if(name == "cirrus")
        {
            //Debug.Log("ShipController " + name + " DoEnergyRegen  _energy: " + _energy);
        }

    }


    private void DoInputsThrustersLinear()
    {
        
        if(_inputThrustForward != 0f)
        {
            ThrustForward(_inputThrustForward);
        }

        if(_inputThrustBack != 0f)
        {
            ThrustBack(_inputThrustBack);
        }

        if(_inputThrustLeft != 0f)
        {
            ThrustLeft(_inputThrustLeft);
        }

        if(_inputThrustRight != 0f)
        {
            ThrustRight(_inputThrustRight);
        }

    }


    private void DoInputsThrustersTurn()
    {
        if(_inputTurnClockwise != 0f)
        {
            TurnClockwise(_inputTurnClockwise);
        }

        if(_inputTurnWiddershins != 0f)
        {
            TurnWiddershins(_inputTurnWiddershins);
        }

    }

    private void DoInputsFire()
    {
        if(_inputFirePrimary != 0f)
        {
            FirePrimary();
        }

        if(_inputFireSecondary != 0f)
        {
           FireSecondary(); 
        }

    }


    private void ThrustForward(float val)
    {
        float force = val * _shipData.ThrustForward * _shipData.ThrustersLinearForceScale;
        ApplyThrust(transform.up, force);
    } 
    //
     private void ThrustBack(float val)
    {
        float force_magnitude = val * _shipData.ThrustBack * _shipData.ThrustersLinearForceScale;
        ApplyThrust(-transform.up, force_magnitude);
    } 
    //
     private void ThrustLeft(float val)
    {
        float force_magnitude = val * _shipData.ThrustSides * _shipData.ThrustersLinearForceScale;
        ApplyThrust( (-1f *transform.right), force_magnitude);
    } 
    //
     private void ThrustRight(float val)
    {
        float force_magnitude = val * _shipData.ThrustSides * _shipData.ThrustersLinearForceScale;
        ApplyThrust( (1f * transform.right), force_magnitude);
    } 
    //
    private void ApplyThrust(Vector3 localDir, float magnitude)
    {
        Vector3 force = localDir.normalized * magnitude;
        _rb.AddForce(force, ForceMode.Force);
    }


    private void TurnClockwise(float val)
    {
        //float turn = 1f * val * _shipData.TurnRate;
        float turn = 1f * val * _shipData.TurnForce * _shipData.TurnForceScale /  _momentOfInertia;
        ApplyTurn(turn);
    }     
    //
    private void TurnWiddershins(float val)
    {
        //float turn = -1f * val * _shipData.TurnRate;
        float turn = -1f * val * _shipData.TurnForce * _shipData.TurnForceScale / _momentOfInertia;
        ApplyTurn(turn);
    }
    //
    private void ApplyTurn(float turnVal)
    {
        Vector3 surface_normal = _doc.SurfaceNormal;
        
        // ! Simplest solution for turning > direct, arcade: turn cancels angularVelocity, impose turnRate.
        _rb.angularVelocity = Vector3.zero;
        // !

        float turn_degrees = turnVal * Time.fixedDeltaTime;

        Quaternion rotation_delta = Quaternion.AngleAxis(turn_degrees, surface_normal);
        Quaternion target_rotation = rotation_delta * _rb.rotation;
        _rb.MoveRotation(target_rotation);
    }

    
    private void FirePrimary()
    {
        //Debug.Log("ShipController " + name + " FirePrimary: " + _weaponPrimary.name);

        if (_weaponPrimary)
        {
            _weaponPrimary.TriggerFire(1f);
        }

    }

    private void FireSecondary()
    {
        //Debug.Log("ShipController " + name + " FireSecondary");
        if (_weaponSecondary)
        {
            _weaponSecondary.TriggerFire(1f);
        }
    }


    private void LateUpdate()
    {
        InputsToZero();

    }
    //
    private void InputsToZero()
    {
        _inputThrustForward = 0f;
        _inputThrustBack = 0f;
        _inputThrustLeft = 0f;
        _inputThrustRight = 0f;

        _inputTurnClockwise = 0f;
        _inputTurnWiddershins = 0f;

        _inputFirePrimary = 0f;
        _inputFireSecondary = 0f;

    }


    private void HandleDamaged(float hullDamage)
    {
        // respond to damage -- flash hull, play sound, etc.
        //Debug.Log("ShipController " + name + " Damaged: " + hullDamage + " / " + _damageableController.HullIntegrityInitial);
    }


    private void HandleDestroyed(float hullDamage)
    {
        // explode, disable, notify spawn system, etc.
        Debug.Log("ShipController " + name + " Destroyed  hullDamage: " + hullDamage + " / " + _damageableController.HullIntegrityInitial);

    }


    private void OnDestroy()
    {
        // Unity calls this automatically when GameObject is destroyed
        if (_damageableController != null)
        {
            _damageableController.OnDamaged -= HandleDamaged;
            _damageableController.OnDestroyed -= HandleDestroyed;
        }
    }


    public bool TryUseEnergy(float val)
    {
        if (val > _energy)
        {
            return false;
        }

        //
        // TryGetEnergy > success
        //
        _energy -= val;
        return true;
    }

}
