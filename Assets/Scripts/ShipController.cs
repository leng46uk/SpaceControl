using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(DynamicObjectController))]
//[RequireComponent(typeof(DamageController))]
public class ShipController : MonoBehaviour
{
    private Rigidbody _rb;
    public Rigidbody Rb => _rb;
 
    private DynamicObjectController _doc;
    public DynamicObjectController DynamicObjectController => _doc;

    private DamageController _damageController;
    public DamageController DamageController => _damageController;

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

        _damageController = GetComponent<DamageController>();
        if(_doc == null)
        {
            Debug.LogError("ShipController " + name + " _damageController null !");
            return;
        }
        _damageController.OnDamaged += HandleDamaged;
        _damageController.OnDestroyed += HandleDestroyed;

        GetWeapons();           // Is separate for auto-update in editor
        InitialiseWeapons();

        //
        // Assign non-dynamic ship data to SC here.
        //

        if(_shipData == null)
        {
            //Debug.LogError("ShipController " + name + " _shipData not assigned !");
            return;
        }

        _rb.mass = _shipData.PhysicsMass;

        //Resupply();

    }


    private void GetWeapons()
    {
        // Separated from InitialiseWeapons because  > for to auto-update in editor.
        
        Transform w1 = transform.Find("WeaponPrimary");
        Transform w2 = transform.Find("WeaponSecondary");
        //Debug.Log("ShipController " + name + " GetWeapons w1: " + w1 + ", w2: " + w2);

        if(w1 != null)
        {
            _weaponPrimary = w1.gameObject.GetComponent<WeaponController>();
        }

        if(w2 != null)
        {
            _weaponSecondary = w2.gameObject.GetComponent<WeaponController>();
        }

        //Debug.Log("ShipController " + name + " Get WCs _wp: " + _weaponPrimary + ", _ws: " + _weaponSecondary);

    }


    private void InitialiseWeapons()
    {
        //Debug.Log("ShipController " + name + " InitialiseWeapons");

        if(_shipData == null) return;

        if (_weaponPrimary)
        {
            _weaponPrimary.SetParentShip(this);
        }

        if (_weaponSecondary)
        {
            _weaponSecondary.SetParentShip(this);
        }

    }

/*
    public void Resupply()
    {
        if(_shipData == null)
        {
            return;
        }


        _energy = _shipData.EnergyStart;

        if (_weaponPrimary)
        {
            _weaponPrimary.Resupply();
        }

        if (_weaponSecondary)
        {
            _weaponSecondary.Resupply();
        }


    }
    */

    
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
            if(_weaponPrimary == null || _weaponSecondary == null){
                GetWeapons();
            }

        //
        #endif
        //
    }





    private void FixedUpdate()
    {
        if(_shipData == null) return;

        DoEnergyRegen();

        DoInputsThrust();
        DoInputsTurn();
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


    private void DoInputsThrust()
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


    private void DoInputsTurn()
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
        float force = val * _shipData.ThrustForward;
        ApplyThrust(transform.up, force);
    } 
    //
     private void ThrustBack(float val)
    {
        float force_magnitude = val * _shipData.ThrustBack;
        ApplyThrust(-transform.up, force_magnitude);
    } 
    //
     private void ThrustLeft(float val)
    {
        float force_magnitude = val * _shipData.ThrustSides;
        ApplyThrust( (-1f *transform.right), force_magnitude);
    } 
    //
     private void ThrustRight(float val)
    {
        float force_magnitude = val * _shipData.ThrustSides;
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
        float turn = 1f * val * _shipData.TurnRate;
        ApplyTurn(turn);
    }     
    //
    private void TurnWiddershins(float val)
    {
        float turn = -1f * val * _shipData.TurnRate;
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
        //Debug.Log("ShipController " + name + " HandleDamaged: " + hullDamage + " / " + _damageController.HullIntegrityMax);
    }


    private void HandleDestroyed(float hullDamage)
    {
        // explode, disable, notify spawn system, etc.
        //Debug.Log("ShipController " + name + " HandleDestroyed  hullDamage: " + hullDamage + " / " + _damageController.HullIntegrityMax);

    }


    private void OnDestroy()
    {
        // Unity calls this automatically when GameObject is destroyed
        if (_damageController != null)
        {
            _damageController.OnDamaged -= HandleDamaged;
            _damageController.OnDestroyed -= HandleDestroyed;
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
