using System;
using UnityEngine;


[ExecuteAlways]
public class WorldSurfaceSphereController : MonoBehaviour
{
    public static WorldSurfaceSphereController Instance { get; private set; }

    [SerializeField] private float _gameplayRadius = 120f;
    [SerializeField] private float _graphicRadius_inner = 16f;
    [SerializeField] private float _graphicRadius_outer = 600f;
    public float GameplayRadius => _gameplayRadius;             // Sphere used for world gameplay surface.  !! not actually needs a sphere collider...
    public float GraphicRadiusInner => _graphicRadius_inner;    // Radius for mesh-render sphere SAMLLER than gameplay-surface-radius  >  planet, star, etc.
    public float GraphicRadiusOuter => _graphicRadius_outer;    //  Radius for mesh-render sphere LARGER than gameplay-surface-radius  >  background starfield, nebulae etc.

    public event Action<float> OnGameplayRadiusChanged;
    public event Action<float> OnGraphicRadiusChanged_inner;
    public event Action<float> OnGraphicRadiusChanged_outer;
    
    [SerializeField] private GameObject _gameplaySphereParent_go;
    [SerializeField] private GameObject _graphicSphereParent_inner_go;
    [SerializeField] private GameObject _graphicSphereParent_outer_go;
    //
    private GameObject _gameplaySphereChild_go;                         // Parent game-object for to  >  transform scale,
    private GameObject _graphicSphereChild_inner_go;                    // has child game-objects with mesh render spheres
    private GameObject _graphicSphereChild_outer_go;                    // for to enable/disable.
    //
    private string _gameplaySphereChild_defaultName = "uv_sphere";
    private string _graphicSphereChild_inner_defaultName = "uv_sphere";
    private string _graphicSphereChild_outer_defaultName = "uv_sphere";

    //
    #if UNITY_EDITOR
    //
        private float _previousGameplayRadius;
        private float _previousGraphicRadius_inner;
        private float _previousGraphicRadius_outer;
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
        
        GetSpheresObjects();
        
    }


    private void GetSpheresObjects()
    {
        if(_gameplaySphereChild_go == null)
        {
            Transform gampeplay_sphere_child_transform = _gameplaySphereParent_go.transform.Find(_gameplaySphereChild_defaultName);
            _gameplaySphereChild_go = gampeplay_sphere_child_transform.gameObject;
            if(_gameplaySphereChild_go == null)
            {
                Debug.LogError("WorldSphereController GetChildSpheres _gameplaySphereChild_go: " + _gameplaySphereChild_go + " --not found !");
            }
        }

        if(_graphicSphereParent_inner_go == null)
        {
            //return;  > skip
        }
        else
        {
            if(_graphicSphereChild_inner_go == null)
            {
                Transform graphicSphereChild_inner_transform = _graphicSphereParent_inner_go.transform.Find(_graphicSphereChild_inner_defaultName);
                _graphicSphereChild_inner_go = graphicSphereChild_inner_transform.gameObject;
                if(_graphicSphereChild_inner_go == null)
                {
                    Debug.LogError("WorldSphereController GetChildSpheres _graphicSphereChild_inner_go --not found !");
                }
            }
        }

        if(_graphicSphereParent_outer_go == null)
        {
            //return;  > skip
        }
        else
        {
            if(_graphicSphereChild_outer_go == null)
            {
                Transform graphicSphereChild_outer_transform = _graphicSphereParent_outer_go.transform.Find(_graphicSphereChild_outer_defaultName);
                _graphicSphereChild_outer_go = graphicSphereChild_outer_transform.gameObject;
                if(_graphicSphereChild_outer_go == null)
                {
                    Debug.LogError("WorldSphereController GetChildSpheres _graphicSphereChild_outer_go --not found !");
                }
            }
        }

    }

    private void Start()
    {
        if(Application.isPlaying == true) return;

        //
        // Editor Time
        //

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
            _previousGameplayRadius = _gameplayRadius;
            OnGameplayRadiusChanged?.Invoke(_gameplayRadius);
            //
            _previousGraphicRadius_inner = _graphicRadius_inner;
            OnGraphicRadiusChanged_inner?.Invoke(_graphicRadius_inner);
            //
            _previousGraphicRadius_outer = _graphicRadius_outer;
            OnGraphicRadiusChanged_outer?.Invoke(_graphicRadius_outer);
        }

        //
        #endif
        //
    }

    
    private void OnValidate()
    {

        if(Application.isPlaying) return;

        //
        #if UNITY_EDITOR
        //

        if (Mathf.Approximately(_previousGameplayRadius, _gameplayRadius) == false)
        {
            _previousGameplayRadius = _gameplayRadius;
            UpdateGameplayRadiusScale();
            OnGameplayRadiusChanged?.Invoke(_gameplayRadius);
        }

        if (Mathf.Approximately(_previousGraphicRadius_inner, _graphicRadius_inner) == false)
        {
            _previousGraphicRadius_inner = _graphicRadius_inner;
            UpdateGraphicRadiusScale_inner();
            OnGraphicRadiusChanged_inner?.Invoke(_graphicRadius_inner);
        }

        if (Mathf.Approximately(_previousGraphicRadius_outer, _graphicRadius_outer) == false)
        {
            _previousGraphicRadius_outer = _graphicRadius_outer;
            UpdateGraphicRadiusScale_outer();
            OnGraphicRadiusChanged_outer?.Invoke(_graphicRadius_outer);
        }

        //
        #endif
        //
    }
   

    private void UpdateGameplayRadiusScale()
    {
        float diam = _gameplayRadius * 2f;
        _gameplaySphereParent_go.transform.localScale = new Vector3(diam, diam, diam);
    }

  
    private void UpdateGraphicRadiusScale_inner()
    {
        if (_graphicSphereParent_inner_go == null) return;

        float diam = _graphicRadius_inner * 2f;
        _graphicSphereParent_inner_go.transform.localScale = new Vector3(diam, diam, diam);
    }


    private void UpdateGraphicRadiusScale_outer()
    {
        if (_graphicSphereParent_outer_go == null) return;

        float diam = _graphicRadius_outer * 2f;
        _graphicSphereParent_outer_go.transform.localScale = new Vector3(diam, diam, diam);
    }


    //public float Radius => _radius;
    //
    public void SetGameplayRadius(float newGameplayRadius)
    {
        if (Mathf.Approximately(newGameplayRadius, _gameplayRadius)) return;

        _gameplayRadius = newGameplayRadius;
        UpdateGameplayRadiusScale();
        OnGameplayRadiusChanged?.Invoke(newGameplayRadius);
    }


    public void SetGraphicRadiusInner(float newGraphicRadius_inner)
    {
        if (_graphicSphereParent_outer_go == null) return;

        if (Mathf.Approximately(newGraphicRadius_inner, _graphicRadius_inner)) return;

        _graphicRadius_inner = newGraphicRadius_inner;
        UpdateGraphicRadiusScale_inner();
        OnGraphicRadiusChanged_inner?.Invoke(newGraphicRadius_inner);
    }


    public void SetGraphicRadiusOuter(float newGraphicRadius_outer)
    {
        if (_graphicSphereParent_outer_go == null) return;
        
        if (Mathf.Approximately(newGraphicRadius_outer, _graphicRadius_outer)) return;

        _graphicRadius_outer = newGraphicRadius_outer;
        UpdateGraphicRadiusScale_outer();
        OnGraphicRadiusChanged_outer?.Invoke(newGraphicRadius_outer);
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
        Vector3 projected_pos = transform.position + (surfaceNormal * _gameplayRadius);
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
        Vector3 surface_pos = transform.position + (direction * _gameplayRadius);
        return surface_pos;
    }


    public Vector3 SurfacePositionTop()
    {
        return transform.position + (transform.up * _gameplayRadius);
    }


    public Vector3 RandomDirInTangentPlane(Vector3 surfaceNormal)
    {
        Vector3 tangent_dir = Vector3.Cross(UnityEngine.Random.onUnitSphere, surfaceNormal).normalized;
        return tangent_dir;
    }
    

}


