using UnityEngine;
using System.Collections.Generic;

public class BillboardManager : MonoBehaviour
{
    public static BillboardManager Instance { get; private set; }

    private readonly List<BillboardController> _billboardsList = new();

    //private Camera _camera;
    private CameraController _cameraController;
    private Camera _camera;

    public void SetCameraController(CameraController cc)
    {
        _cameraController = cc;
        if(_cameraController != null)
        {
            _camera = _cameraController.Camera;
        }
        //Debug.Log("BillboardManager SetCamera: " + _camera);
    }


    private void Awake()
    {
        Instance = this;
    }


    public void Register(BillboardController bc)
    {
        if (!_billboardsList.Contains(bc))
        {
            _billboardsList.Add(bc);
            //Debug.Log("BC registered: " + bc.Parent.name);
        }

    }
    //
    public void Unregister(BillboardController bc)
    {
        if (_billboardsList.Contains(bc))
        {
          _billboardsList.Remove(bc);
          //Debug.Log("BC unregistered: " + bc.Parent);
        }

    }


    private void LateUpdate()
    {
        
        if(_cameraController == null)
        {
            Debug.LogError("BillboardManager LateUpdate  --_cameraController null !");
            return;
        }

        CullDestroyed();
        CalcVisible();
        AlignBillboardsToCamera();

    }


    private void CullDestroyed()
    {
        for (int i = _billboardsList.Count - 1; i >= 0; i--)
        {
            var bc = _billboardsList[i];
            if (bc == null)
            {
                _billboardsList.RemoveAt(i);
                continue;
            }
        }
        
    }


    private void CalcVisible()
    {
        //for (int i = _billboardsList.Count - 1; i >= 0; i--)
        for (int i = 0; i < _billboardsList.Count; i ++)
        {
            var bc = _billboardsList[i];
            Vector3 bc_pos = bc.transform.position;
            bool is_camera_side = CheckIsCameraSide(bc_pos);
            bc.SetIsCameraSideFlag(is_camera_side);
        }
        
    }


    public bool CheckIsCameraSide(Vector3 pos)
    {
        Vector3 cam_pos = _camera.transform.position;
        Vector3 cam_surface_pos = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(_camera.transform.position);  

        float range = WorldSurfaceSphereController.Instance.Radius / 1f;

        bool is_camera_side = UtilitiesVector3.CheckPointsAreWithinRange(pos, cam_surface_pos, range);
        return is_camera_side;
    }


    /// <summary>
    /// Aligns all dynamic object quads to face the orthographic camera,
    /// keeping them tangent to the spherical surface.
    /// </summary>
    private void AlignBillboardsToCamera()
    {
        Vector3 cam_forward = _camera.transform.forward; 
        //Debug.Log("bm AlignBillboardsToCamera  cam_forward: " + cam_forward);

        foreach (BillboardController bc in _billboardsList)
        {
            if(bc.IsCameraSide() == false)
            {
                continue;
            }

            AlignBillboardToCamera(bc, cam_forward);
        }

    }
    
    /// <summary>
    /// Aligns a single quad to face the orthographic camera while preserving tangent orientation.
    /// </summary>    
    private void AlignBillboardToCamera(BillboardController bc, Vector3 camForward)
    {
        Transform parent = bc.Parent;
        Vector3 billboard_forward = camForward;

        //Debug.Log("bm " + bc.Parent.name + " AlignBillboardToCamera  bc: " + bc + ", parent: " + parent);

        // Project parent heading onto plane perpendicular to camera
        Vector3 parent_up = Vector3.ProjectOnPlane(parent.up, camForward).normalized;
        if (parent_up.sqrMagnitude < 0.001f)
            parent_up = Vector3.ProjectOnPlane(parent.right, camForward).normalized;

        bc.transform.rotation = Quaternion.LookRotation(billboard_forward, parent_up);
        
        //Debug.Log("BillboardManager " + bc.Parent.name + " AlignBillboardToCamera  end");

        //Debug.Log($"cam_forward:{camForward} parent_up:{parent_up} parent.up:{parent.up}");

    }

    

}
