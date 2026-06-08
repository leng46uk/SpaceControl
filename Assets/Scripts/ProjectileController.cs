using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class ProjectileController : MonoBehaviour
{
    private ShipController _ownerShip;
    //private Collider _ownerShipCollider;    // Collider of weapon that spawned the this projectile.
    private float _ignoreOwnerCollisionDistance;    // Size/radius of owner collider --as quadrance  >>  for surface arc-distance check
    private float _ignoreOwnerCollisionQuadrance;   // Quadrance version --for use when distances are small -- because Wildberger :D

    private bool _ownerShipCollisionRestoredFlag;


    private Rigidbody _selfRb;
    private Collider _selfCollider;


    private float _spawnTimeStamp;
    private float _spawnTimer;
    private Vector3 _spawnPos;
    private float _lifetime;
    private const float LIFETIME_SCALE = 1000f;
    private float _range;


    private DamageableController _damageableController;
    //public DamageableController DamageableController => _damageableController;


    private void Awake()
    {
        _selfRb = GetComponent<Rigidbody>();
        _selfCollider = GetComponent<Collider>();
        _damageableController = GetComponent<DamageableController>();

        _spawnTimeStamp = Time.time;
        _spawnPos = _selfRb.position;

    }


    public void Initialize(ShipController ownerShip, float contactDamage, float collisionDamageScale, float lifetime, float range,
        float hullIntegrity)

    {
        //
        // Rigidbody params are set in WeaponController FireExecute.
        //

        //Debug.Log("ProjectileController Initialize --ownerShip: " + ownerShip + ", contactDamage: " + contactDamage + ", collisionDamageScale: " + collisionDamageScale + ", lifetime: " + lifetime + ", range: " + range);
        
        _ownerShip = ownerShip;
        if (_ownerShip == null)
        {
            Debug.LogError("ProjectileController " + name + " _ownerShip null !");
            return; 
        }

        Collider ownerShip_collider = _ownerShip.Collider;
        if (ownerShip_collider == null)
        {
            Debug.LogError("ProjectileController " + name + " ownerShip_collider not found !");
            return;
        }

        Physics.IgnoreCollision(ownerShip_collider, _selfCollider, true);

        //
        // Get owner ship collider largest extent for to do distance check --using quadrance. 
        //

        float largest_bounds_extent = UtilitiesCollider.LargestBoundsExtent(ownerShip_collider);
        _ignoreOwnerCollisionDistance = largest_bounds_extent * 2f;
        _ignoreOwnerCollisionQuadrance = UtilitiesMath.Square(largest_bounds_extent) * 2f;

        //
        // Set passed values
        //

        _lifetime = lifetime * LIFETIME_SCALE;
        _range = range;

        //
        // DamageableController
        //

        _damageableController.SetContactDamage( contactDamage );
        _damageableController.SetCollisionDamageScale( collisionDamageScale );

        _damageableController.SetHullIntegrityInitial( hullIntegrity );
        _damageableController.SetHullIntegrityMax( hullIntegrity );
        _damageableController.SetHullIntegrity( hullIntegrity );

    }


    private void FixedUpdate()
    {
        UpdateOwnerDistanceCleared();
        UpdateLifetime();
        UpdateRange();

    }


    private void UpdateLifetime()
    {
        _spawnTimer = Time.time - _spawnTimeStamp;

        //
        // Check lifetime exceeded.
        //

        if (_spawnTimer > _lifetime)
        {
            Debug.Log("ProjectileController " + name + " lifetime esceeded.");
            Destroy(gameObject);    // Replace with DamageableController.DestroySelf
            return;
        }

    }


    private void UpdateRange()
    {
        float world_radius = WorldSurfaceSphereController.Instance.GameplayRadius;
        float surface_arc_travelled = UtilitiesMathSpherical.SurfaceArcLength(_selfRb.position, _spawnPos, world_radius);

        //
        // Check range exceeded.
        //

        if (surface_arc_travelled > _range)
        {
            //Debug.Log("ProjectileController " + name + " range exceeded.");
            Destroy(gameObject);    //// Replace with DamageableController.DestroySelf
            return;
        }

    }


    private void UpdateOwnerDistanceCleared()
    {
        if(_ownerShipCollisionRestoredFlag == true) return;

        //Debug.Log("ProjectileController " + name + " UpdateOwnerDistanceCleared  --_selfRb: " + _selfRb + ", _ownerShip: " + _ownerShip + ", _ignoreOwnerCollisionQuadrance: " + _ignoreOwnerCollisionQuadrance);

        Rigidbody ownerShip_rb = _ownerShip.Rigidbody;
        //Debug.Log("ProjectileController " + name + " UpdateOwnerDistanceCleared  --ownerShip_rb: " + ownerShip_rb);

        bool distance_cleared_flag = UtilitiesMathRational.CheckExceededQuadrance_rb(_selfRb, ownerShip_rb, _ignoreOwnerCollisionQuadrance);
        if(distance_cleared_flag == true)
        {
            //Debug.Log("ProjectileController " + name + " UpdateOwnerDistanceCleared  --ownerShip_rb: " + ownerShip_rb + " > distance cleared TRUE");
            RestoreOwnerCollision();
        }
        
    }


    private void RestoreOwnerCollision()
    {
        if (_ownerShipCollisionRestoredFlag == true) return;

        //Debug.Log("ProjectileController " + name + ", RestoreOwnerCollision: " + _ownerShip);

        if (_selfCollider == null)
        {
            Debug.Log("ProjectileController " + name + " RestoreOwnerCollision --_selfCollider null !");
            return;
        } 

        Collider ownerShip_collider = _ownerShip.Collider;
        if (ownerShip_collider == null)
        {
            Debug.Log("ProjectileController " + name + ", RestoreOwnerCollision --_ownerShip: " + _ownerShip + " > ownerShip_collider null !");
            return;
        } 

        Physics.IgnoreCollision(ownerShip_collider, _selfCollider, false);

        _ownerShipCollisionRestoredFlag = true;

    }


    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("ProjectileController " + name + " OnCollisionEnter: " + collision.gameObject.name);
    }


    private void OnDestroy()
    {
        RestoreOwnerCollision();
    }

    
}