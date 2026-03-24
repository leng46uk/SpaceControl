using UnityEngine;

[RequireComponent(typeof(DynamicObjectController))]
public class ShipController : MonoBehaviour
{

    private static WorldSphereController _worldSphereController;

    private DynamicObjectController _doc;
 

    [SerializeField] private float _thrustForce_forward  = 100f;
    [SerializeField] private float _thrustForce_back  = 40f;
    [SerializeField] private float _thrustForce_sides  = 40f;

    [SerializeField] private float _turnRate     = 100f; // degrees per second


    private void Awake()
    {
        _doc = GetComponent<DynamicObjectController>();
    }


    //
    #if UNITY_EDITOR
    //
    private void OnEnable(){
        if (_worldSphereController == null) 
        { 
            _worldSphereController = FindFirstObjectByType<WorldSphereController>();
        }
    }
    #endif
    //


    public void Initialize(WorldSphereController wsc)
    {
        if(_worldSphereController == null)
        {
            _worldSphereController = wsc;
        }
        
    }


    public void ThrustForward()
    {
        //Debug.Log("ShipController " + name + " ThrustForward");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        Vector3 dir = Vector3.ProjectOnPlane(transform.up, surface_normal).normalized;
        Vector3 force = dir * _thrustForce_forward;
        _doc.Rigidbody.AddForce(force, ForceMode.Force);
    }
    //
    public void ThrustBack()
    {
        //Debug.Log("ShipController " + name + " ThrustBack");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        Vector3 dir = Vector3.ProjectOnPlane(-transform.up, surface_normal).normalized;
        Vector3 force = dir * _thrustForce_back;
        _doc.Rigidbody.AddForce(force, ForceMode.Force);
    }
    //
    public void ThrustLeft()
    {
        //Debug.Log("ShipController " + name + " ThrustLeft");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        Vector3 dir = Vector3.ProjectOnPlane(transform.right, surface_normal).normalized;
        Vector3 force = dir * _thrustForce_sides;
        _doc.Rigidbody.AddForce(force, ForceMode.Force);
    }
    //
    public void ThrustRight()
    {
        //Debug.Log("ShipController " + name + " ThrustRight");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        Vector3 dir = Vector3.ProjectOnPlane(transform.right, surface_normal).normalized;
        Vector3 force = dir * _thrustForce_sides;
        _doc.Rigidbody.AddForce(-force, ForceMode.Force);
    }
    //
    public void TurnClockwise()
    {
        //Debug.Log("ShipController " + name + " TurnClockwise");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        // Rotate around radial axis (transform.forward)
        float turn_degrees  = _turnRate * Time.fixedDeltaTime;
        Quaternion turn_rot = Quaternion.AngleAxis(turn_degrees, surface_normal);
        // Rotate current heading (transform.up) around surface normal
        Vector3 new_up = turn_rot * transform.up;

        Debug.Log("TurnClockwise -- before: " + transform.up + "  after: " + new_up);

        _doc.Rigidbody.angularVelocity = Vector3.zero;
        _doc.Rigidbody.MoveRotation(Quaternion.LookRotation(transform.forward, new_up));

    }

    public void TurnWiddershins()
    {
        //Debug.Log("ShipController " + name + " TurnWiddershins");

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);

        // Rotate around radial axis (transform.forward)
        float turn_degrees  = -_turnRate * Time.fixedDeltaTime;
        Quaternion turn_rot = Quaternion.AngleAxis(turn_degrees, surface_normal);
        // Rotate current heading (transform.up) around surface normal
        Vector3 new_up      = turn_rot * transform.up;

         //Debug.Log("TurnWiddershins -- before: " + transform.up + "  after: " + new_up);

        _doc.Rigidbody.angularVelocity = Vector3.zero;
        _doc.Rigidbody.MoveRotation(Quaternion.LookRotation(transform.forward, new_up));

    }
    
    public void FirePrimary()
    {
        Debug.Log("ShipController " + name + " FirePrimary");
    }

    public void FireSecondary()
    {
        Debug.Log("ShipController " + name + " FireSecondary");
    }


}
