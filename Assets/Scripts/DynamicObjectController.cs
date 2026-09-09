using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[RequireComponent(typeof(Rigidbody))]
//[RequireComponent(typeof(DamageableController))]
public class DynamicObjectController : MonoBehaviour
{
 
    // --- Globals ---
    public const float PixelsPerUnit = 100f;  // PascalCase for constants
    public const float ColliderSize_z = 2f;

    private const float QuadScale_z = 1.0f;     // Only affects box colliders. Sphere and capsule get from radius. --just something reasonable for 3d-cum-2d collisions

    // --- Per object ---
    [SerializeField] private Vector2Int _sourceTextureDimensions; // Calculated in editor, used in build. Serialsised for to be visible inspector.
    [SerializeField] private float _imageScale = 1.0f;
    [SerializeField] private float _colliderScale_x = 0.8f;
    [SerializeField] private float _colliderScale_y = 0.8f;

    
    private BoxCollider _boxCollider;
    private SphereCollider _sphereCollider;
    private CapsuleCollider _capsuleCollider;
    private Collider _collider;
    public Collider Collider => _collider;
    
    private Rigidbody _rigidbody;
    public Rigidbody Rigidbody => _rigidbody;

    private Transform _quad;
    public Transform Quad => _quad;

    private MeshRenderer _meshRend2d;
    private Transform _cube;
    public Transform Cube => _cube;

    private MeshRenderer _meshRend3d;
    

    private Vector3 _surfaceNormal;
    public Vector3 SurfaceNormal => _surfaceNormal;

    private Transform _spawnContainer;      // For reference to SpawnController folders --for keep hierarchy tidy; for weapon shots and debris.
    public Transform SpawnContainer;
    public void SetSpawnContainer(Transform val)
    {
        _spawnContainer = val;
    }


    public Vector3 Position
    {
        get => _rigidbody.position;
        set => _rigidbody.position = value;
    }

    public void MoveToPosition(Vector3 pos) { _rigidbody.MovePosition(pos); }   // Slides collider through scene to new pos, rather than teleport.

    public Vector3 Velocity
    {
        get => _rigidbody.linearVelocity;
        set => _rigidbody.linearVelocity = value;
    }


    private Vector3 _editorLastPosition;


    //private DamageableController _damageableController;
    //private HealthBarController _healthBarController;



    private void Awake()
    {
        //Debug.Log("DynamicObjectController " + name + " Awake");

        SetSelfCollider();

        _rigidbody = GetComponent<Rigidbody>();
        //Debug.Log("DOC " + name + " Awake  _rigidbody: " + _rigidbody);

        _quad = transform.Find("Quad");
        if (_quad == null) Debug.LogError("DynamicObjectController " + name + " _quad not found !");

        _meshRend2d = _quad.GetComponent<MeshRenderer>();
        if (_meshRend2d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend2d not found !");

        _cube = transform.Find("Cube");
        if (_cube == null) Debug.LogError("DynamicObjectController " + name + " _cube not found !");

        _meshRend3d = _cube.GetComponent<MeshRenderer>();
        if (_meshRend3d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend3d not found !");
        
    }


    private void SetSelfCollider()
    {
        _boxCollider = GetComponent<BoxCollider>();
        _sphereCollider = GetComponent<SphereCollider>();
        _capsuleCollider = GetComponent<CapsuleCollider>();

        if(_boxCollider != null)
        {
            _collider = _boxCollider;
            if(_sphereCollider != null || _capsuleCollider != null) Debug.LogError("DynamicObjectController " + name + " SetSelfCollider --more than one collider found !");
            return;
        }

        if(_sphereCollider != null)
        {
            _collider = _sphereCollider;
            if(_capsuleCollider != null) Debug.LogError("DynamicObjectController " + name + " SetSelfCollider --more than one collider found !");
            return;
        }

        if(_capsuleCollider != null)
        {
            _collider = _capsuleCollider;
            return;
        }

        Debug.LogError("DynamicObjectController " + name + " SetSelfCollider --no colliders found !");
    }


    
    private void OnEnable()
    {
        if (!Application.isPlaying)
        {
            #if UNITY_EDITOR
            //
            //
            #endif

            return;
        }

        //
        // Runtime Only
        //

        if (WorldSurfaceManager.Instance == null)
        {
            Debug.LogError("DOC OnEnable WorldSurfaceManager.Instance null !  cannot register DOC: " + transform.name);
            return;
        }

        WorldSurfaceManager.Instance.Register(this);
        
    }
    //
    private void OnDisable()
    {
        if (!Application.isPlaying) return;
        //
        // Run Time Only
        //

        if (WorldSurfaceManager.Instance == null)
        {
            //Debug.Log("DOC OnDisable: " + name + "  --WorldSurfaceManager.Instance null !");
            return;
        } 
       
        WorldSurfaceManager.Instance.Unregister(this);
    }


    void LateUpdate()
    {
        if (!Application.isPlaying)
        {
            //
            // Editor Time Only
            //

            ConstrainToWorldSurface_editor();
            return;
        }
        
    }

    
    #if UNITY_EDITOR
    private bool _validateQueued;   // Guard so rapid inspector edits don't queue many delayCall lambdas.

    private void OnValidate()
    {
        // Delay to avoid Unity warning about SendMessage during OnValidate.
        if (_validateQueued) return;
        _validateQueued = true;

        UnityEditor.EditorApplication.delayCall += () =>
        {
            _validateQueued = false;
            if (this == null) return;
            CacheSourceTextureDimensions();
            ApplyFitToTexture();
        };
    }

    private void CacheSourceTextureDimensions()
    {
        if (_quad == null) _quad = transform.Find("Quad");
        if (_quad == null) return;

        if (_cube == null) _quad = transform.Find("Cube");
        if (_cube == null) return;

        MeshRenderer rend = _quad.GetComponent<MeshRenderer>();
        if (rend == null || rend.sharedMaterial == null) return;

        Texture tex = rend.sharedMaterial.mainTexture;
        if (tex == null) return;

        string path = AssetDatabase.GetAssetPath(tex);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        int w, h;
        importer.GetSourceTextureWidthAndHeight(out w, out h);
        _sourceTextureDimensions = new Vector2Int(w, h);
    }
     

    public void ApplyFitToTexture()
    {
        //
        // EDITOR TIME  use for making prefabs.
        //

        // Defensive cache for editor timing
        if (_collider == null) SetSelfCollider();
        if (_quad == null) _quad = transform.Find("Quad");
        if (_cube == null) _cube = transform.Find("Cube");
        if (_collider == null || _quad == null || _cube == null) return;
            
        if (_sourceTextureDimensions == Vector2Int.zero || _sourceTextureDimensions == null)
        {
            return;
        }

        float x_unity_units  = (_sourceTextureDimensions.x / PixelsPerUnit) * _imageScale;
        float y_unity_units = (_sourceTextureDimensions.y / PixelsPerUnit) * _imageScale;

        _quad.localScale  = new Vector3(x_unity_units, y_unity_units, QuadScale_z);
        _cube.localScale  = new Vector3(x_unity_units, y_unity_units, ColliderSize_z);

        Vector3 collider_size = new Vector3( (x_unity_units * _colliderScale_x), (y_unity_units * _colliderScale_y), ColliderSize_z);
        SetColliderSize(collider_size);

    }
    #endif


    private void SetColliderSize(Vector3 val)
    {
        if (_collider is BoxCollider)
        {
            //Debug.Log("SetColliderSize Box: " + val);
            _boxCollider.size = val;
        }

        if (_collider is SphereCollider)
        {
            //Debug.Log("SetColliderSize Sphere rad: " + val.x);
            _sphereCollider.radius = val.x / 2f;
        }

        if (_collider is CapsuleCollider)
        {
            //Debug.Log("SetColliderSize Capsule rad: " + val.x + ", height: " + val.y);
            _capsuleCollider.radius = val.x / 2f;
            _capsuleCollider.height = val.y;
        }

    }


   public void ConstrainToWorldSurface()
    {
        //Debug.Log("ConstrainToWorldSurface " + name + " start");

        Vector3 pos = transform.position;
        Rigidbody rb = _rigidbody;
        
        _surfaceNormal = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(pos);
        
        Vector3 surface_pos = WorldSurfaceSphereController.Instance.CalcPositionProjectedToSurface_surfaceNormal(_surfaceNormal);
        rb.position = surface_pos;

        // Re-align linear-vel onto surface tangent plane, for to preserve energy
        Vector3 vel_tangential = Vector3.ProjectOnPlane(rb.linearVelocity, _surfaceNormal);
        rb.linearVelocity = vel_tangential;

        // Rotation -- re-align to surface but PRESERVE current heading
        Vector3 current_up = rb.rotation * Vector3.up;
        Vector3 tangent_up = Vector3.ProjectOnPlane(current_up, _surfaceNormal).normalized;
        // Fix for zero-vector
        if (tangent_up.sqrMagnitude < 0.001f)
        {
            tangent_up = Vector3.ProjectOnPlane(rb.rotation * Vector3.right, _surfaceNormal).normalized;
        }

        rb.rotation = Quaternion.LookRotation(-_surfaceNormal, tangent_up);

        //Debug.Log("ConstrainToWorldSurface " + name + " end");
    }


    private void ConstrainToWorldSurface_editor()
    {
        //Debug.Log("ConstrainToWorldSurface_editor " + name);

        if (WorldSurfaceSphereController.Instance == null) return;

//Debug.Log("ConstrainToWorldSurface_editor " + name);

        if (transform.position == _editorLastPosition ) return;
        
        Vector3 pos_delta = transform.position - _editorLastPosition;
        //Debug.Log("ConstrainToWorldSurface_editor " + name + " pos_delta: " + pos_delta);

        _editorLastPosition = transform.position;

        /*
        if(CameraController.PosRadius == 0f)
        {
            CameraController.SetWorldSurfaceRadius(WorldSurfaceSphereController.Instance.Radius);
        }
        */

        Vector3 pos = transform.position;
        _surfaceNormal = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(pos);
        transform.position = WorldSurfaceSphereController.Instance.CalcPositionProjectedToSurface_surfaceNormal(_surfaceNormal);

        Vector3 current_up = transform.rotation * Vector3.up;
        Vector3 tangent_up = Vector3.ProjectOnPlane(current_up, _surfaceNormal).normalized;
        if (tangent_up.sqrMagnitude < 0.001f)
            tangent_up = Vector3.ProjectOnPlane(transform.rotation * Vector3.right, _surfaceNormal).normalized;

        transform.rotation = Quaternion.LookRotation(-_surfaceNormal, tangent_up);
//Debug.Log("ConstrainToWorldSurface_editor " + name + " end");
    }


    


}


