using UnityEngine;

public class WeaponController : MonoBehaviour
{

    private ShipController _parentSc;
    //private Rigidbody _parentShipRb;

    [SerializeField] private WeaponData _weaponData;

    private int _ammo;
    private float _ammoRegenTimer;  // Timers count UP
    private float _ammoRegenPowerConsumption;
    private bool _isLoaded;
    private float _reloadTimer;     // Timers count UP
    private float _reloadPowerConsumption;
    
    
    public void SetParentShip(ShipController sc)
    {
        _parentSc = sc;
        //_parentShipRb = _parentSc.Rb;
        //ebug.Log("WeaponController " + name + " SetParentShip: " + sc.name);
    }


    private void Awake()
    {
        if(_weaponData == null) return;

        string ship_name = "";
        if (_parentSc)
        {
           ship_name =  _parentSc.name;
        }
        name = ship_name + "_" + _weaponData.name;

        // Done this way, via Energy and Duration > because nicer to balance.
        //_ammoRegenPowerConsumption = _weaponData.AmmoRegenEnergy / _weaponData.AmmoRegenDuration;
        //_reloadPowerConsumption = _weaponData.ReloadEnergy / _weaponData.ReloadDuration;
        _ammoRegenPowerConsumption = GetAmmoRegenPowerConsumption();
        _reloadPowerConsumption = GetReloadPowerConsumption();

        Resupply();
        
    }


    private float GetAmmoRegenPowerConsumption()
    {
        if(_weaponData.AmmoRegenEnergy == -1)  return -1;
        if(_weaponData.AmmoRegenDuration == -1)  return -1;

        if(_weaponData.AmmoRegenEnergy == 0)  return 0;
        if(_weaponData.AmmoRegenDuration == 0) return _weaponData.AmmoRegenEnergy;

        return (_weaponData.AmmoRegenEnergy / _weaponData.AmmoRegenDuration);
    }

     private float GetReloadPowerConsumption()
    {
        if(_weaponData.ReloadEnergy == -1)  return -1;
        if(_weaponData.ReloadDuration == -1)  return -1;

        if(_weaponData.ReloadEnergy == 0)  return 0;
        if(_weaponData.ReloadDuration == 0) return _weaponData.AmmoRegenEnergy;

        return (_weaponData.ReloadEnergy / _weaponData.ReloadDuration);
    }


    public void Resupply()
    {
        if(_weaponData == null) return;

        _ammo = _weaponData.AmmoStart;
        _isLoaded = true;
        
        _ammoRegenTimer = 0;
        _reloadTimer = 0;

    } 
    

    private void FixedUpdate()
    {
        if(_weaponData == null) return;

        //UpdateRegenAmmo();
        UpdateReload();
        
    }


    private void UpdateRegenAmmo()
    {
        //Debug.Log("UpdateRegenAmmo " + name + " UpdateRegenAmmo");
        
        if (_parentSc == null)
        {
            Debug.LogError("UpdateRegenAmmo " + name + " UpdateRegenAmmo  _parentSc null !");
            return;
        } 

        if(_weaponData.AmmoRegenDuration == -1) return;
        if(_ammo >= _weaponData.AmmoMax) return;
        
        float time_remaining = _weaponData.AmmoRegenDuration - _ammoRegenTimer;
        float energy_required = time_remaining * _ammoRegenPowerConsumption;

        float energy_instant = _ammoRegenPowerConsumption * 0.001f * Time.fixedDeltaTime;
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

            _ammo += 1;
            _ammoRegenTimer = 0;

        }

    }


    private void UpdateReload()
    {
        //
        // Infinite ammo is handled in FireExecute  >> does not decrease ammo counter. 
        //

        if(_ammo == 0) return;
        if(_isLoaded == true) return;
        if(_weaponData.ReloadDuration == -1) return;
                
        //if (_reloadTimer > 0f)
        //{
        //_reloadTimer += Time.fixedDeltaTime;
        //}

        float time_remaining = _weaponData.ReloadDuration - _reloadTimer;
        float energy_required = time_remaining * _reloadPowerConsumption;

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

        bool got_energy = _parentSc.TryUseEnergy(_weaponData.ShotEnergy);
        if(got_energy == false)
        {
            //Debug.Log(_parentSc.gameObject.name + " WeaponController " + name + " TriggerFire > insufficient energy: " + ((_parentSc.Energy - _weaponData.ShotEnergy) / _weaponData.ShotEnergy) );
            return;
        }
        
        // ! Currently no shot_duration,  no firing delay.

        FireExecute();   
        
        _isLoaded = false;

    }


    private void FireExecute()
    {
        //Debug.Log(_parentSc.gameObject.name + " WeaponController " + name + " FireExecute" );

        Vector3 world_pos = transform.position;
        Quaternion world_rot = transform.rotation;

        GameObject projectile = Instantiate(_weaponData.ProjectilePrefab, world_pos, world_rot);

        DynamicObjectController projectile_doc = projectile.GetComponent<DynamicObjectController>();
        if (projectile_doc)
        {
            Vector3 launch_vel = transform.up * _weaponData.ShotSpeed;
            
            Rigidbody parent_ship_rb = _parentSc.Rb;
            Vector3 lin_vel = parent_ship_rb.linearVelocity + launch_vel;
            //Vector3 lin_vel = launch_vel;

            Rigidbody projectile_rb = projectile_doc.Rigidbody;
            projectile_rb.linearVelocity = lin_vel;
        }

    }



}