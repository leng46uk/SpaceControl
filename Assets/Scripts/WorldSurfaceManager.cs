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
        foreach (var doc in docs)
        {
        _dynamicObjectsList.AddRange(docs);
        }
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


    private void LateUpdate()
    {
        AlignBillboardsToCamera();
    }


    public void ConstrainDynamicObjectsToWorldSurface()
    {
        foreach (var doc in _dynamicObjectsList)
        {
            doc.ConstrainToWorldSurface();
        }
    }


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
    /// <summary>
    /// Aligns a single quad to face the orthographic camera while preserving tangent orientation.
    /// </summary>
    private void AlignBillboardToCamera_x(DynamicObjectController doc, Vector3 camForward)
    {
        Camera cam = _cameraController.Camera;
        Transform quad = doc.Quad;
        Transform parent = doc.transform;
        Transform sphere = _worldSphereController.transform;

        Vector3 radialDir = (parent.position - sphere.position).normalized;
        Vector3 billboardForward = cam.transform.forward;               // quad faces BACK toward cam
        Quaternion billboard = Quaternion.LookRotation(billboardForward, radialDir);

        Vector3 parentForward = Vector3.ProjectOnPlane(parent.forward, radialDir).normalized;
        Vector3 refDir = Vector3.ProjectOnPlane(Vector3.forward, radialDir).normalized;
        float rollAngle = -Vector3.SignedAngle(refDir, parentForward, radialDir);
        Quaternion roll = Quaternion.AngleAxis(rollAngle, billboardForward);
        quad.rotation = roll * billboard;


        

    }



    private void AlignBillboardToCamera(DynamicObjectController doc, Vector3 camForward)
    {
        Transform quad = doc.Quad;
        Transform parent = doc.transform;
        Vector3 radialDir = (parent.position - _worldSphereController.transform.position).normalized;

        // Quad faces toward camera
        Vector3 billboardForward = camForward;

        // Base rotation: face camera, up = radial direction
        Quaternion billboard = Quaternion.LookRotation(billboardForward, radialDir);

        // Roll to match ship heading on tangent plane
        Vector3 billboardUp = billboard * Vector3.up;
        Vector3 parentForward = Vector3.ProjectOnPlane(parent.forward, radialDir).normalized;
        float rollAngle = Vector3.SignedAngle(billboardUp, parentForward, billboardForward);
        Quaternion roll = Quaternion.AngleAxis(rollAngle, billboardForward);

        quad.rotation = roll * billboard;
    }


}



