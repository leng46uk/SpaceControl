using System;
using UnityEngine;


[ExecuteAlways]
public class WorldSphereController : MonoBehaviour
{
    [SerializeField] private float _radius = 10f;

    public event Action<float> OnRadiusChanged;


    #if UNITY_EDITOR
    private float _previousRadius;
    #endif


    private void Awake()
    {
    }

    //#if UNITY_EDITOR
    private void OnEnable()
    {
        if (!Application.isPlaying)
        {
            _previousRadius = _radius;
            OnRadiusChanged?.Invoke(_radius);
        }
    }
    //#endif
    

    private void UpdateScale()
    {
        float diam = _radius * 2f;
        transform.localScale = new Vector3(diam, diam, diam);
    }


    #if UNITY_EDITOR
    private void OnValidate()
    {
        //_radius = Mathf.Max(0.01f, _radius);
        if (!Mathf.Approximately(_previousRadius, _radius))
        {
            _previousRadius = _radius;
            UpdateScale();
            OnRadiusChanged?.Invoke(_radius);
        }
    }
    #endif
  


    public float Radius => _radius;
    //
    public void SetRadius(float newRadius)
    {
        //newRadius = Mathf.Max(0.0f, val);
        if (Mathf.Approximately(newRadius, _radius))
            return;

        _radius = newRadius;
        UpdateScale();
        OnRadiusChanged?.Invoke(newRadius);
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


    public Vector3 CalcSurfaceNormal(Vector3 worldPos)
    {
        Vector3 normal_dir = (worldPos - transform.position).normalized;
        return normal_dir;
    }


    public Quaternion CalculateSurfaceTangentForward(Transform transform, Vector3 surfaceNormal)
    {
        // Parent heading is transform.up -- project onto tangent plane
        Vector3 tangent_up = Vector3.ProjectOnPlane(transform.up, surfaceNormal);

        // Fix instability near zero-vector
        if (tangent_up.sqrMagnitude < 0.001f)
            tangent_up = Vector3.ProjectOnPlane(transform.right, surfaceNormal);

        tangent_up.Normalize();

        // forward = radial inward, up = heading
        return Quaternion.LookRotation(surfaceNormal, tangent_up);
    }


/*
    public Quaternion CalculateSurfaceTangentForward_x(Transform transform, Vector3 surfaceNormal)
    {
        Vector3 tangent_forward = Vector3.ProjectOnPlane(transform.forward, surfaceNormal);

        //  Fix instability near zero-vector
        if (tangent_forward.sqrMagnitude < 0.001f)
        {
            tangent_forward = Vector3.ProjectOnPlane(transform.up, surfaceNormal);
        }
        tangent_forward.Normalize();

        Quaternion tangent_forward_quaternion = Quaternion.LookRotation(tangent_forward, surfaceNormal);
        //Quaternion tangent_forward_quaternion = Quaternion.LookRotation(-surfaceNormal, tangent_up);
        return tangent_forward_quaternion;
    }



    public Quaternion CalculateSurfaceTangentForward_z(Transform transform, Vector3 surfaceNormal)
    {
        // forward = toward sphere center (into screen in 2D view)
        Vector3 radial_inward = -surfaceNormal;

        // up = ship heading in tangent plane
        Vector3 tangent_up = Vector3.ProjectOnPlane(transform.up, surfaceNormal);

        // Fix instability near zero-vector
        if (tangent_up.sqrMagnitude < 0.001f)
            tangent_up = Vector3.ProjectOnPlane(transform.right, surfaceNormal);

        tangent_up.Normalize();
        return Quaternion.LookRotation(radial_inward, tangent_up);
    }
*/


    public Vector3 RandomSurfacePosition()
    {
        Vector3 direction = UnityEngine.Random.onUnitSphere;
        Vector3 surface_pos = transform.position + (direction * _radius);
        return surface_pos;
    }


}


