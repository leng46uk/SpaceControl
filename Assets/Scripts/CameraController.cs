using UnityEngine;

[ExecuteAlways]
public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    public Camera Camera => _camera;

    [SerializeField] private Transform _followTarget;   // Object to follow  >> change to _targets list > follow midpoint of
    public Transform FollowTarget => _followTarget;
     public void SetFollowTarget(Transform followTarget)
    {
        _followTarget = followTarget;
    }

    [SerializeField] private Transform _worldCenter;   // WorldSphere transform; runtime get from gameController. Editor time hard get component..
    public Transform WorldCenter => _worldCenter;
    public void SetWorldCenter(Transform wc)
    {
        _worldCenter = wc;
    }

    public float OrthoSize()
    {
        if(_camera == null) return 0;

        return _camera.orthographicSize;
    }
    public void SetOrthoSize(float val)
    {
        _camera.orthographicSize = Mathf.Clamp(val, _orthoSizeMin, _orthoSizeMax);
    }

    [SerializeField] private float _posRadiusSurfaceOffset = 100f;
    private float _posRadius;     // Radius of camera pos from _worldCenter  >> get gameplay-surface-radius and add an offset...
    //public float PosRadius => _posRadius;


    [SerializeField] private float _orthoSizeMin = 2f;
    [SerializeField] private float _orthoSizeMax = 20f;      // >> make to be a function of sphere size >>

    private const float ORTHO_SIZE_SCALE = 1f;  // tune to match typical gameplay zoom

    // !!
    // !! Using own (duplicate) fields for clipping plane distances  > for because Unity seems to reset camera's values...
    // !!
    [SerializeField] private float _clipPlaneNear = 1f;
    public float ClipPlaneNear => _clipPlaneNear;
    public void SetClipPlaneNear(float val)
    {
         _clipPlaneNear = val;
         UpdateClipPlanes();
    }
    //
    // Far plane only needs to clear the local surface patch (curvature + objects hovering above
    // the surface). It must NOT reach the sphere centre / far hemisphere, so it is derived from
    // the camera-to-surface offset plus this depth -- independent of world radius. See UpdateClipPlanes().
    [SerializeField] private float _clipFarPatchDepth = 60f;
    //
    [SerializeField] private float _clipPlaneFar = 1000f;   // Derived in UpdateClipPlanes(); serialized only for inspector visibility.
    public float ClipPlaneFar => _clipPlaneFar;


    //private Vector3 _radialVector;
    //public Vector3 RadialVector => _radialVector;

    //private Vector3 _surfacePos;
    //public Vector3 SurfacePos => _surfacePos;

    //private Vector3 _velocity;


    private void Awake()
    {
        //Debug.Log("CameraController " + gameObject.name + ": " + "Awake");

        if(_camera == null)
        {
            //_camera = GetComponent<Camera>();
            Debug.LogError("CameraController Awake  --_camera not set !");
        }  

        //_camera.orthographic = true;

        if (!Application.isPlaying)
        {
            //
            // Editor Time Only
            //

        }

        //Debug.Log("CameraController  _camera clipNear: " + _camera.nearClipPlane + ", clipFar: " + _camera.farClipPlane);
        //Debug.Log("CameraController " + gameObject.name + ": " + "Awake end  --_camera: " + _camera);
    }


    private void Start()
    {
        SetWorldSurfaceRadius(WorldSurfaceSphereController.Instance.Radius);   // routes through UpdateClipPlanes()

        if(Application.isPlaying) return;

        //
        // Editor Time Only
        //

        
    }


    public void SetWorldSurfaceRadius(float val)
    {
        //Debug.Log("CameraController SetWorldSurfaceRadius: " + val);

        _posRadius = val + _posRadiusSurfaceOffset;

        if(_camera == null)
        {
            //_camera = GetComponent<Camera>();
            Debug.LogError("CameraController SetWorldGameplayRadius  --_camera null !");
            return;
        }

        UpdateClipPlanes();

        if (!Application.isPlaying)
        {
            //
            // Editor Time
            //
            UpdateFollowTarget();
        }

    }
    

    void LateUpdate()
    {
        if(!Application.isPlaying) return;

        //
        // Runtime Only
        //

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
            //
            // Editor Time
            //

            //Debug.Log("> CC et UpdatePosition  _followTarget: " + _followTarget.name + ", _worldCenter: " + _worldCenter.name);
            
            if(_worldCenter == null)
            {
                Debug.LogError("> CC FollowTarget_updatePosition  --_worldCenter  NULL  !");
                return;
                //_worldCenter = GameObject.Find("WorldSphere").transform;
            }
            
            if (_posRadius == 0f)
            {
                //Debug.LogError("> CC rt UpdatePosition _posRadius null !");
                //return;
                SetWorldSurfaceRadius(WorldSurfaceSphereController.Instance.Radius);
            }
            
        }
    
        //
        // Runtime
        //

        if (_posRadius == 0f)
        {
            Debug.LogError("> CC rt UpdatePosition _posRadius 0f !");
            return;
        }

        if(_followTarget == null)
        {
            return;
        }

        Vector3 target_normal = (_followTarget.position - _worldCenter.position).normalized;
        Vector3 pos = _worldCenter.position + (target_normal * _posRadius );
        _camera.transform.position = pos;
    }
    
    

    void FollowTarget_updateRotation()
    {
        //if (!Application.isPlaying) return;
        if (_worldCenter == null) {
            Debug.Log(">CC FollowTarget_updateRotation --_worldCenter  NULL !");
            return;
        }

        Vector3 center = _worldCenter.position;
        Vector3 up = _camera.transform.up;

        bool target_rotation_lock_flag = false;
        if(target_rotation_lock_flag == true)
        {
         up = _followTarget.transform.up;   
        }
        
        _camera.transform.LookAt(center, up);    
    }
    


    public float CalcOrthoScale()
    {
        if (_camera == null)
        {
            Debug.LogError("CameraController CalcOrthoScale  --_camera == null !");
            return 1f;
        } 

        float ortho_size = _camera.orthographicSize;
        
        //if (ortho_size <= 0f) return 1f;

        return ORTHO_SIZE_SCALE / ortho_size;
    }


    public void UpdateClipPlanes()
    {
        if(_camera == null) return;

        // Single source of truth for the far plane -- keep it clear of the sphere centre / far side.
        _clipPlaneFar = _posRadiusSurfaceOffset + _clipFarPatchDepth;

        _camera.nearClipPlane = _clipPlaneNear;
        _camera.farClipPlane = _clipPlaneFar;
    }


    

}
