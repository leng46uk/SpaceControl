using UnityEngine;
using System.Collections.Generic;

public class BillboardManager : MonoBehaviour
{
    public static BillboardManager Instance { get; private set; }

    private readonly List<BillboardController> _billboardsList = new();

    private Transform _camera;

    public void SetCamera(Transform cam)
    {
        _camera = cam;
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
        AlignBillboardsToCamera();
    }
    /// <summary>
    /// Aligns all dynamic object quads to face the orthographic camera,
    /// keeping them tangent to the spherical surface.
    /// </summary>
    public void AlignBillboardsToCamera()
    {
        if(_camera == null)
        {
            Debug.LogError("BillboardManager AlignBillboardsToCamera  --_camera null !");
            return;
        }

        //
        // Cull destroyed
        //

        for (int i = _billboardsList.Count - 1; i >= 0; i--)
        {
            var bc = _billboardsList[i];
            if (bc == null)
            {
                _billboardsList.RemoveAt(i);
                continue;
            }
        }

        Vector3 cam_forward = _camera.forward; 
        //Debug.Log("bm AlignBillboardsToCamera  cam_forward: " + cam_forward);

        foreach (BillboardController bc in _billboardsList)
        {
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
