using System;
using UnityEngine;


[ExecuteAlways]
public class WorldSphereController : MonoBehaviour
{
    public static WorldSphereController Instance { get; private set; }

    [SerializeField] private float _radius = 10f;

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

        Instance = this;
        
    }


    private void Start()
    {
        if(Application.isPlaying == true) return;
        // Editor Only

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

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
            _previousRadius = _radius;
            OnRadiusChanged?.Invoke(_radius);
        }

        //
        #endif
        //
    }

    
    private void OnValidate()
    {
        //
        #if UNITY_EDITOR
        //

        //_radius = Mathf.Max(0.01f, _radius);
        if (!Mathf.Approximately(_previousRadius, _radius))
        {
            _previousRadius = _radius;
            UpdateScale();
            OnRadiusChanged?.Invoke(_radius);
        }

        //
        #endif
        //
    }
   
  
    private void UpdateScale()
    {
        float diam = _radius * 2f;
        transform.localScale = new Vector3(diam, diam, diam);
    }


    public float Radius => _radius;
    //
    public void SetRadius(float newRadius)
    {
        //newRadius = Mathf.Max(0.0f, val);
        if (Mathf.Approximately(newRadius, _radius)) return;

        _radius = newRadius;
        UpdateScale();
        OnRadiusChanged?.Invoke(newRadius);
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


}


