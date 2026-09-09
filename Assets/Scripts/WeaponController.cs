using UnityEngine;

public class WeaponController : MonoBehaviour
{

    private ShipController _parentSc;

    [SerializeField] private WeaponData _weaponData;
    public WeaponData WeaponData => _weaponData;

    private int _ammoCount;
    private int _shotCounter;
    private float _ammoRegenTimer;  // Timers count UP
    private float _ammoRegenPowerConsumption;
    private bool _isLoaded;
    private float _reloadTimer;     // Timers count UP
    private float _reloadPowerConsumption;
    private const float ENERGY_POWER_TIME_FACTOR = 0.001f;
    
    
    
    public void SetParentShip(ShipController sc)
    {
        //Debug.Log("WeaponController " + name + " SetParentShip: " + sc.name);

        _parentSc = sc;
        
        //       
        // WeaponController name is set in ShipController GetWeapon.
        //

    }


    private void Awake()
    {
        if(_weaponData == null) return;
         
        // Done this way, via Energy and Duration, rather than > because easier to tune/balance.
        _ammoRegenPowerConsumption = CalcAmmoRegenPowerConsumption();
        _reloadPowerConsumption = CalcReloadPowerConsumption();

        //Resupply();
        
    }


    private void Start()
    {
        _shotCounter = 0;
        _ammoRegenTimer = 0f;
        _reloadTimer = 0f;
        _isLoaded = false;

        if(_weaponData == null)
        {
            //Debug.LogError("WeaponController Start " + name + " Start  --_weaponData null !");
            return;
        }

        _ammoCount = _weaponData.AmmoCountInitial;
    }


    private float CalcAmmoRegenPowerConsumption()
    {
        if(_weaponData.AmmoRegenEnergyCost == -1)  return -1;
        if(_weaponData.AmmoRegenDuration == -1)  return -1;

        if(_weaponData.AmmoRegenEnergyCost == 0)  return 0;
        if(_weaponData.AmmoRegenDuration == 0) return _weaponData.AmmoRegenEnergyCost;

        float ammo_regen_power_consumption = _weaponData.AmmoRegenEnergyCost * ENERGY_POWER_TIME_FACTOR / _weaponData.AmmoRegenDuration;
        return ammo_regen_power_consumption;
    }


     private float CalcReloadPowerConsumption()
    {
        if(_weaponData.ReloadEnergyCost == -1)  return -1;
        if(_weaponData.ReloadDuration == -1)  return -1;

        if(_weaponData.ReloadEnergyCost == 0)  return 0;
        if(_weaponData.ReloadDuration == 0) return _weaponData.ReloadEnergyCost;
        
        float weapon_reload_power_consumption = _weaponData.ReloadEnergyCost * ENERGY_POWER_TIME_FACTOR / _weaponData.ReloadDuration;
        return weapon_reload_power_consumption;
    }



    private void FixedUpdate()
    {
        if(_weaponData == null) return;
        if (_parentSc == null) return;

        UpdateRegenAmmo();
        UpdateReload();
        
    }


    private void UpdateRegenAmmo()
    {
        //Debug.Log("UpdateRegenAmmo " + name + " UpdateRegenAmmo");

        /*
        if(_weaponData == null)
        {
            Debug.LogError("UpdateRegenAmmo " + name + " UpdateRegenAmmo  --_weaponData null !");
            return;
        } 

        if (_parentSc == null)
        {
            Debug.LogError("UpdateRegenAmmo " + name + " UpdateRegenAmmo  --_parentSc null !");
            return;
        } 
        */

        if(_weaponData.AmmoRegenDuration == -1) return;
        if(_ammoCount >= _weaponData.AmmoCountMax) return;
        
        float time_remaining = _weaponData.AmmoRegenDuration - _ammoRegenTimer;
        float energy_required = time_remaining * _ammoRegenPowerConsumption;

        float energy_instant = _ammoRegenPowerConsumption * Time.fixedDeltaTime;
        if(energy_instant > energy_required)
        {
            energy_instant = energy_required;
        }

        //Debug.Log("UpdateRegenAmmo " + name + " UpdateRegenAmmo --_parentSc: " + _parentSc.name);

        bool got_energy_flag = _parentSc.TryUseEnergy(energy_instant);
        if(got_energy_flag == false)
        {
            Debug.Log("WeaponController " + name + " > Weapon ammo regen:  insufficient energy.");
            return;
        }

        _ammoRegenTimer += Time.fixedDeltaTime;
        if(_ammoRegenTimer >= _weaponData.AmmoRegenDuration)
        {
            //
            // Regenerated ammo +1
            //

            _ammoCount += 1;
            _ammoRegenTimer = 0;

        }

    }


    private void UpdateReload()
    {
        /*
        if(_weaponData == null)
        {
            Debug.LogError("UpdateRegenAmmo " + name + " UpdateRegenAmmo  --_weaponData null !");
            return;
        } 

        if (_parentSc == null)
        {
            Debug.LogError("UpdateRegenAmmo " + name + " UpdateRegenAmmo  --_parentSc null !");
            return;
        } 
        */

        //
        // Infinite ammo is handled in FireExecute  >> does not decrease ammo counter. 
        //

        if(_ammoCount <= 0) return;
        if(_isLoaded == true) return;
        if(_weaponData.ReloadDuration == -1) return;    // -1 = Does not reload.
                
        float time_remaining = _weaponData.ReloadDuration - _reloadTimer;
        float energy_required = time_remaining * _reloadPowerConsumption;   // _reloadPowerConsumption already includes ENERGY_POWER_TIME_FACTOR (see CalcReloadPowerConsumption)

        float energy_instant = _reloadPowerConsumption * Time.fixedDeltaTime;
        if(energy_instant > energy_required)
        {
            energy_instant = energy_required;
        }

        bool got_energy = _parentSc.TryUseEnergy(energy_instant);
        if(got_energy == false)
        {
            Debug.Log("" + name + " Weapon reload insufficient energy.");
            return;
        }

        _reloadTimer += Time.fixedDeltaTime;
        if(_reloadTimer >= _weaponData.ReloadDuration)
        {
            //
            // Weapon reloaded 
            //

            _ammoCount -= 1;
            _isLoaded = true;
            _reloadTimer = 0;

        }

    }

    public void TriggerFire(float val)
    {
        //Debug.Log(name + " TriggerFire !");

        //if (_weaponData == null) return;
        if (val <= 0f) return;

        if (_isLoaded == false)
        {
            //Debug.Log(_parentSc.gameObject.name + " WeaponController " + name + " TriggerFire > reload in: " + (_weaponData.ReloadDuration - _reloadTimer ) );
            return;
        }

        bool got_energy = _parentSc.TryUseEnergy(_weaponData.ShotEnergyCost);
        if(got_energy == false)
        {
            //Debug.Log(_parentSc.gameObject.name + " WeaponController " + name + " TriggerFire > insufficient energy: " + ((_parentSc.Energy - _weaponData.ShotEnergyCost) / _weaponData.ShotEnergyCost) );
            return;
        }
        
        // ! Currently no shot_duration,  no firing delay.

        FireExecute();   
        
        _isLoaded = false;

    }


    private void FireExecute()
    {
        Vector3 world_pos = transform.position;
        Quaternion world_rot = transform.rotation;

        DynamicObjectController parent_ship_doc = _parentSc.DynamicObjectController;
        
        Transform spawn_container = parent_ship_doc.SpawnContainer;
        if(spawn_container == null)
        {
            spawn_container = SpawnController.Instance.GetSpawnContainer_byName(_parentSc.name);
            parent_ship_doc.SetSpawnContainer(spawn_container);
        }

        GameObject shot = Instantiate(_weaponData.ProjectilePrefab, world_pos, world_rot, spawn_container);
        shot.name = name + "_shot_" + _shotCounter;
        
        _shotCounter += 1;

        //
        // Shot Rigidbody
        //

        Rigidbody shot_rb = shot.GetComponent<Rigidbody>();
        if (shot_rb == null)
        {
            Debug.LogError("WeaponController: " + _parentSc.name + " > " + name + " --projectile prefab missing Rigidbody");
            return;
        }

        Vector3 launch_lin_vel = transform.up * _weaponData.ShotLaunchSpeed;
        Vector3 ship_lin_vel = _parentSc.Rigidbody.linearVelocity;
        Vector3 shot_lin_vel = launch_lin_vel + ship_lin_vel;
        shot_rb.linearVelocity = shot_lin_vel;

        shot_rb.mass = _weaponData.ShotMass;
        
        //
        // Shot ProjectileController
        //

        ProjectileController shot_pc = shot.GetComponent<ProjectileController>();
        if (shot_pc == null)
        {
            Debug.LogError("WeaponController: " + _parentSc.name + " > " + name + " --projectile prefab missing ProjectileController");
            return;
        }

        shot_pc.Initialize(
            _parentSc,
            _weaponData.ShotContactDamage,
            _weaponData.ShotCollisionDamageScale,
            _weaponData.ShotLifetime,
            _weaponData.ShotRange,
            _weaponData.ShotHullIntegrity
        );


    }



}