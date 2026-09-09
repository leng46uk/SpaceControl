using System;
using UnityEngine;


[ExecuteAlways]
public class WorldSurfaceSphereController : MonoBehaviour
{
    public static WorldSurfaceSphereController Instance { get; private set; }

    [SerializeField] private float _radius = 120f;
    public float Radius => _radius;             // Defines world gameplay surface.  !! not actually needs a sphere collider...
    
    public event Action<float> OnRadiusChanged;

    //
    #if UNITY_EDITOR
    //
        private float _previousRadius;
    // 
    #endif
    //


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //
        Instance = this;

        #if UNITY_EDITOR
            _previousRadius = _radius;   // Prime so the first editor OnValidate does not fire a no-op OnRadiusChanged.
        #endif

    }


    private void Start()
    {
        if(Application.isPlaying == true) return;
        //
        // Editor Time Only
        //

        Instance = this;   // Re-assert; static is cleared on domain reload. (Destroy-guard lives in Awake only.)

    }


    private void OnEnable()
    {
        //
        #if UNITY_EDITOR
        //

            if (!Application.isPlaying)
            {
                //
                // Editor Time
                //
                
                //_previousRadius = _radius;
                //OnRadiusChanged?.Invoke(_radius);
            }

        //
        #endif
        //
    }

    
    private void OnValidate()
    {
        if(Application.isPlaying) return;

        //
        // Editor Time Only
        //

        //
        #if UNITY_EDITOR
        //

            if( Mathf.Approximately(_radius, 0f) ) return;

            if (Mathf.Approximately(_previousRadius, _radius) == false)
            {
                _previousRadius = _radius;
                OnRadiusChanged?.Invoke(_radius);
            }

        //
        #endif
        //
    }
   


    public void SetRadius(float newRad)
    {
        if( Mathf.Approximately(newRad, 0f) ) return;
        if( Mathf.Approximately(newRad, _radius) ) return;

        _radius = newRad;
        OnRadiusChanged?.Invoke(newRad);
    }


    public Vector3 CalcSurfaceNormal(Vector3 worldPos)
    {
        Vector3 normal_dir = (worldPos - transform.position).normalized;
        return normal_dir;
    }


    public Vector3 CalcPositionProjectedToSurface_worldPos(Vector3 worldPos)
    {
        Vector3 surface_normal = CalcSurfaceNormal(worldPos);
        Vector3 projected_pos = CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        return projected_pos;
    }
    //
     public Vector3 CalcPositionProjectedToSurface_surfaceNormal(Vector3 surfaceNormal)
    {
        // Projects onto sphere surface from center outward along normal
        Vector3 projected_pos = transform.position + (surfaceNormal * _radius);
        return projected_pos;
    }


    public Quaternion CalculateSurfaceTangentForward(Transform transform, Vector3 surfaceNormal)
    {
        // Parent heading is transform.up -- project onto tangent plane
        Vector3 tangent_up = Vector3.ProjectOnPlane(transform.up, surfaceNormal);

        // Fix instability near zero-vector
        if (tangent_up.sqrMagnitude < 0.001f)
            tangent_up = Vector3.ProjectOnPlane(transform.right, surfaceNormal);

        tangent_up.Normalize();

        return Quaternion.LookRotation(surfaceNormal, tangent_up);  // forward = radial inward, up = heading
    }


    public Vector3 RandomSurfacePosition()
    {
        Vector3 direction = UnityEngine.Random.onUnitSphere;
        Vector3 surface_pos = transform.position + (direction * _radius);
        return surface_pos;
    }


    public Vector3 SurfacePositionTop()
    {
        return transform.position + (transform.up * _radius);
    }


    public Vector3 RandomDirInTangentPlane(Vector3 surfaceNormal)
    {
        Vector3 tangent_dir = Vector3.Cross(UnityEngine.Random.onUnitSphere, surfaceNormal).normalized;
        return tangent_dir;
    }
    

}


