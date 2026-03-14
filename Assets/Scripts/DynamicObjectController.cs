using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DynamicObjectController : MonoBehaviour
{
    private static WorldSphereController _worldSphereController;


    private Rigidbody _rigidbody;
    //private Vector3 _surfaceNormal;     // >> Keep for save multiple re-calculate.
    private Transform _quad;        // For 2d render
    //private MeshRenderer _meshRend3d;       // Use for dev only.  >>  enable switch for runtime dev mode
    private MeshRenderer _meshRend2d;


    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        //_meshRend3d = GetComponent<MeshRenderer>();
        //if(_meshRend3d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend3d not found !");

        _quad = transform.Find("Quad");
        if(_quad == null) Debug.LogError("DynamicObjectController " + name + " _quad not found !");     

        _meshRend2d = _quad.GetComponent<MeshRenderer>();
        if(_meshRend2d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend2d not found !");

    }

    
    public void Initialize(WorldSphereController wsc)
    {
        if(_worldSphereController == null) { _worldSphereController = wsc; }
    }
    

    private void Start()
    {
    }


    public Rigidbody Rigidbody => _rigidbody;
    public Transform Quad => _quad;     // Billboard rendering of 2d "sprites"
    
    public Vector3 Position
    {
        get => _rigidbody.position;
        set => _rigidbody.position = value;
    }


    public void MoveToPosition(Vector3 pos)
    {
        _rigidbody.MovePosition(pos);
    }


    public Vector3 Velocity
    {
        // Set teleports to new pos.
        //  for move through transit through to new pos >> use MoveToPosition
        get => _rigidbody.linearVelocity;
        set => _rigidbody.linearVelocity = value;
    }


    public void ConstrainToWorldSurface()
    {
        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);
        Vector3 surface_pos = _worldSphereController.CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        
        _rigidbody.position = surface_pos;
        
        Vector3 vel_tangential = Vector3.ProjectOnPlane(_rigidbody.linearVelocity, surface_normal);
        _rigidbody.linearVelocity = vel_tangential;
        
        Quaternion surface_tangent_forward = _worldSphereController.CalculateSurfaceTangentForward(transform, surface_normal);
        _rigidbody.rotation = surface_tangent_forward;
    }

    
}
