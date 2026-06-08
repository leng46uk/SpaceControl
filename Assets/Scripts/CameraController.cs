using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    
    [SerializeField] private Transform _followTarget;   // Object to follow  >> change to _targets list > follow midpoint of
    [SerializeField] private Transform _lookTarget;   // WorldSphere transform; runtime get from gameController. Editor time hard get component..
    [SerializeField] private float _posRadiusSurfaceOffset = 100f;
    private float _posRadius;     // Radius of camera pos from _lookTarget  >> get gameplay-surface-radius and add an offset...
    public float PosRadius => _posRadius;

    //private bool _useFollowTargetUp = false;               // 

    [SerializeField] private float _sizeMin = 2f;
    [SerializeField] private float _sizeMax = 20f;      // >> make to be a function of sphere size >>
    private const float BASELINE_ORTHO_SIZE = 1f;  // tune to match typical gameplay zoom

    [SerializeField] private Camera _camera;
    public Camera Camera => _camera;

    private Vector3 _velocity;


    private void Awake()
    {

        //Debug.Log("CameraController " + gameObject.name + ": " + "Awake");
        if(_camera == null)
        {
            _camera = GetComponent<Camera>();
        }  

        //_camera.orthographic = true;

        if (!Application.isPlaying)
        {
            // Editor Time
        }

        //Debug.Log("CameraController " + gameObject.name + ": " + "Awake end  --_camera: " + _camera);
    }


    public void SetWorldGameplayRadius(float val)
    {
        //Debug.Log("CameraController SetWorldSurfaceRadius: " + newRadius);
        _posRadius = val + _posRadiusSurfaceOffset;

        if(_camera == null)
        {
            _camera = GetComponent<Camera>();
        }

        _camera.farClipPlane = _posRadius;      // Sets far clip plane at the sphere center. Maybe is too long...

        if (!Application.isPlaying)
        {
            // Editor Time

            UpdateFollowTarget();
        }

    }
    

    public void SetWorldGraphicRadiusInner(float val)
    {
        Debug.Log("SetWorldGraphicRadius-inner: " + val);
    }


    public void SetWorldGraphicRadiusOuter(float val)
    {
        Debug.Log("SetWorldGraphicRadius-outer: " + val);
    }


    public void SetFollowTarget(Transform followTarget)
    {
        _followTarget = followTarget;
    }


    public void SetLookTarget(Transform lookTarget)
    {
        _lookTarget = lookTarget;
    }


    public void SetOrthoSize(float val)
    {
        _camera.orthographicSize = Mathf.Clamp(val, _sizeMin, _sizeMax);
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

    

    private void Start()
    {
        if(Application.isPlaying) return;
        // Editor Time Only

        //SetWorldSurfaceRadius(WorldSurfaceSphereController.Instance.Radius);
    }


    void LateUpdate()
    {
        /*
        if(!Application.isPlaying) return;

        //
        // Runtime Only
        //
        */

        if(_followTarget)
        {
            UpdateFollowTarget();
        }
        
    }


    void UpdateZoom()
    {
    }


    private void UpdateFollowTarget()
    {
        FollowTarget_updatePosition();
        FollowTarget_updateRotation();
    }
    

    void FollowTarget_updatePosition()
    {
        if (!Application.isPlaying)
        {
            // Editor Time

            //Debug.Log("> CC et UpdatePosition  _followTarget: " + _followTarget.name + ", _lookTarget: " + _lookTarget.name);

            if(_followTarget == null) return;

            if(_lookTarget == null)
            {
                _lookTarget = GameObject.Find("WorldSphere").transform;
            }
            
            if (_posRadius == 0f)
        {
            //Debug.LogError("> CC rt UpdatePosition _posRadius null !");
            //return;
            SetWorldGameplayRadius(WorldSurfaceSphereController.Instance.GameplayRadius);
        }

        }
    

        // Runtime

        if (_posRadius == 0f)
        {
            Debug.LogError("> CC rt UpdatePosition _posRadius null !");
            return;
        }

        Vector3 target_normal = (_followTarget.position - _lookTarget.position).normalized;
        Vector3 pos = _lookTarget.position + (target_normal * _posRadius );
        _camera.transform.position = pos;
    }
    
    

    void FollowTarget_updateRotation()
    {
        //if (!Application.isPlaying) return;
        if (_lookTarget == null) return;

        Vector3 center = _lookTarget.position;
        Vector3 up = transform.up;
        transform.LookAt(center, up);    
    }
    


    public float CalcOrthoScale()
    {
        if (_camera == null) return 1f;
        float ortho_size = _camera.orthographicSize;
        if (ortho_size <= 0f) return 1f;
        return BASELINE_ORTHO_SIZE / ortho_size;
    }


}
