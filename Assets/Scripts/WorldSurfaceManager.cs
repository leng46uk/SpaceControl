using UnityEngine;
using System.Collections.Generic;
//using System.Linq;  // For IEnumerable Count


public class WorldSurfaceManager : MonoBehaviour
{
    [SerializeField] private CameraController _cameraController;
    //[SerializeField] private Transform worldSphereCenter;
    [SerializeField] private WorldSphereController _worldSphereController;
    [SerializeField] private List<DynamicObjectController> _dynamicObjectsList;


    private void Awake()
    {
        //Debug.Log("> WorldSurfaceManager Awake");
    }


    public void Initialize(WorldSphereController wsc, CameraController cc)
    {
        _worldSphereController = wsc;
        _cameraController = cc;
    }


    private void Start()
    { 
    }


    public void RegisterDynamicObject(DynamicObjectController doc)
    {
        _dynamicObjectsList.Add(doc);
        //Debug.Log("WorldSurfaceManager RegisteredDynamicObject: " + doc.name);
    }
    //
    public void RegisterDynamicObjects(IEnumerable<DynamicObjectController> docs)
    {
        //foreach (var doc in docs)
        //{
        _dynamicObjectsList.AddRange(docs);
        //}
        //Debug.Log("WorldSurfaceManager RegisteredDynamicObjects: " + docs.Count() );
    }


    public void UnregisterDynamicObject(DynamicObjectController doc)
    {
        _dynamicObjectsList.Remove(doc);
        //Debug.Log("WorldSurfaceManager UnregisteredDynamicObject: " + doc.name);
    }
    //
    public void UnregisterDynamicObjects(IEnumerable<DynamicObjectController> docs)
    {
        foreach (var doc in docs)
        {
            if (doc != null) _dynamicObjectsList.Remove(doc);
            //Debug.Log("WorldSurfaceManager UnregisteredDynamicObject: " + doc.name);
        }
    }


    private void FixedUpdate()
    {
        ConstrainDynamicObjectsToWorldSurface();
    }
    //
    public void ConstrainDynamicObjectsToWorldSurface()
    {
        foreach (DynamicObjectController doc in _dynamicObjectsList)
        {
            //doc.ConstrainToWorldSurface();
            ConstrainToWorldSurface(doc);
        }
    }

     public void ConstrainToWorldSurface(DynamicObjectController doc)
    {
        Vector3 pos = doc.transform.position;
        Rigidbody rb = doc.Rigidbody;

        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(pos);
        
        Vector3 surface_pos = _worldSphereController.CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        //_rigidbody.position = surface_pos;
        rb.position = surface_pos;

        Vector3 vel_tangential = Vector3.ProjectOnPlane(rb.linearVelocity, surface_normal);
        rb.linearVelocity = vel_tangential;

        // Rotation -- re-align to surface but PRESERVE current heading
        Vector3 current_up = rb.rotation * Vector3.up;
        Vector3 tangent_up = Vector3.ProjectOnPlane(current_up, surface_normal).normalized;
        if (tangent_up.sqrMagnitude < 0.001f)
        {
            tangent_up = Vector3.ProjectOnPlane(rb.rotation * Vector3.right, surface_normal).normalized;
        }

        rb.rotation = Quaternion.LookRotation(surface_normal, tangent_up);

    }


    private void LateUpdate()
    {
        AlignBillboardsToCamera();
    }
    //
    /// <summary>
    /// Aligns all dynamic object quads to face the orthographic camera,
    /// keeping them tangent to the spherical surface.
    /// </summary>
    public void AlignBillboardsToCamera()
    {
        Camera cam = _cameraController.Camera; 
        Vector3 cam_forward = cam.transform.forward; 
          
        foreach (DynamicObjectController doc in _dynamicObjectsList)
        {
            AlignBillboardToCamera(doc, cam_forward);
        }

    }
    //
    /// <summary>
    /// Aligns a single quad to face the orthographic camera while preserving tangent orientation.
    /// </summary>    
    private void AlignBillboardToCamera(DynamicObjectController doc, Vector3 camForward)
    {
        Transform quad = doc.Quad;
        Transform parent = doc.transform;
        Vector3 radial_dir = (parent.position - _worldSphereController.transform.position).normalized;
        Vector3 billboard_forward = -radial_dir;

        Quaternion billboard = Quaternion.LookRotation(billboard_forward, radial_dir);
        Vector3 billboard_up = billboard * Vector3.up;
        Vector3 parent_up = Vector3.ProjectOnPlane(parent.up, radial_dir).normalized;  // <-- was parent.forward
        float roll_angle = Vector3.SignedAngle(billboard_up, parent_up, billboard_forward);
        Quaternion roll = Quaternion.AngleAxis(roll_angle, billboard_forward);
        quad.rotation = roll * billboard;
    }


}



