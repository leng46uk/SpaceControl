using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Transform _followTarget;   // Object to follow  >> change to _targets list > follow midpoint of
    [SerializeField]
    private Transform _lookTarget;   // WorldSphere transform; runtime get from gameController. Editor time hard get component..

    [SerializeField]
    private float _posRadiusSurfaceOffset = 100f;
    private float _posRadius;     // Radius of camera pos from _lookTarget  >> get surface radius and add an offset...

    //private bool _useFollowTargetUp = false;               // 

    [SerializeField] private float _sizeMin = 2f;
    [SerializeField] private float _sizeMax = 20f;      // >> make to be a function of sphere size >>

    [SerializeField]
    private Camera _camera;
    private Vector3 _velocity;


    private void Awake()
    {
        //Debug.Log("CameraController " + gameObject.name + ": " + "Awake");

        if(_camera == null)
        {
            _camera = GetComponent<Camera>();
        }
        
        //_camera.orthographic = true;
    }


    #region Public API

    public Camera Camera => _camera;


    public void SetWorldSurfaceRadius(float newRadius)
    {
        //Debug.Log("CameraController SetWorldSurfaceRadius: " + newRadius);
        _posRadius = newRadius + _posRadiusSurfaceOffset;

        if(_camera == null)
        {
            _camera = GetComponent<Camera>();
        }

        _camera.farClipPlane = _posRadius;      // Sets far clip plane at the sphere center. Maybe is too long...

        UpdateFollowTarget();

    }


    public void SetFollowTarget(Transform followTarget)
    {
        _followTarget = followTarget;
    }


    public void SetLookTarget(Transform lookTarget)
    {
        _lookTarget = lookTarget;
    }


    public void SetSize(float val)
    {
        _camera.orthographicSize = Mathf.Clamp(val, _sizeMin, _sizeMax);;
    }


    public void SetClippingPlaneNear(float clipNear)
    {
        _camera.nearClipPlane = clipNear;
    }

/*
     public void SetClippingPlaneFar(float clipFar)
    {
        _camera.farClipPlane = clipFar;
    }
*/

    #endregion


    private void Start()
    {
        
    }


    void LateUpdate()
    {
        //if (target == null) return;
        //UpdateZoom();
        //UpdatePosition_followTarget();
        //UpdateRotation_followTarget();

        if(_followTarget)
        {
            UpdateFollowTarget();
        }
        
    }


    #region Zoom
    void UpdateZoom()
    {
        
    }
    #endregion


    private void UpdateFollowTarget()
    {
        UpdatePosition_followTarget();
        UpdateRotation_followTarget();
    }
    

    void UpdatePosition_followTarget()
    {
        if (!Application.isPlaying)
        {
            //Debug.Log("> CC et UpdatePosition  _followTarget: " + _followTarget.name + ", _lookTarget: " + _lookTarget.name);
            if(_lookTarget == null)
            {
                _lookTarget = GameObject.Find("WorldSphere").transform;
            }
        }
        
        if(_posRadius == 0f){
            Debug.LogError("> CC rt UpdatePosition _posRadius null !");
        }

        Vector3 target_normal = (_followTarget.position - _lookTarget.position).normalized;
        Vector3 pos = _lookTarget.position + (target_normal * _posRadius );
        _camera.transform.position = pos;

    }
    
    

    void UpdateRotation_followTarget()
    {
        Vector3 center = _lookTarget.position;
        Vector3 up = transform.up;
        transform.LookAt(center, up);    
    }
    




}
