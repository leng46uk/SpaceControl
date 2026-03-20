using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[RequireComponent(typeof(Rigidbody))]
//[RequireComponent(typeof(BoxCollider))]
public class DynamicObjectController : MonoBehaviour
{
    private static WorldSphereController _worldSphereController;

    // --- Globals ---
    public const float PixelsPerUnit = 100f;  // PascalCase for constants
    public const float ColliderSize_z = 4f;

    private const float QuadScale_z = 1.0f;     // Only affects box colliders. Spehre and capsule get from radius.

    // --- Per object ---
    [SerializeField] private Vector2Int _sourceTextureDimensions; // set in editor, used in build
    [SerializeField] private float _imageScale = 1.0f;
    [SerializeField] private float _colliderScale_x = 0.8f;
    [SerializeField] private float _colliderScale_y = 0.8f;

    
    private BoxCollider _boxCollider;
    private SphereCollider _sphereCollider;
    private CapsuleCollider _capsuleCollider;
    private Collider _collider;
    
    private Rigidbody _rigidbody;

    private Transform _quad;
    private MeshRenderer _meshRend2d;
    private Transform _cube;
    private MeshRenderer _meshRend3d;
    
    public Rigidbody Rigidbody => _rigidbody;
    public Transform Quad => _quad;
    public Transform Cube => _cube;


    public Vector3 Position
    {
        get => _rigidbody.position;
        set => _rigidbody.position = value;
    }

    public void MoveToPosition(Vector3 pos) { _rigidbody.MovePosition(pos); }

    public Vector3 Velocity
    {
        get => _rigidbody.linearVelocity;
        set => _rigidbody.linearVelocity = value;
    }



    private void Awake()
    {
        //Debug.Log("DynamicObjectController " + name + " Awake");

        SetSelfCollider();
        //_collider = GetComponent<Collider>();
        _rigidbody = GetComponent<Rigidbody>();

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

        //_collider = GetComponent<Collider>();
        Debug.LogError("DynamicObjectController " + name + " SetSelfCollider --no colliders found !");
    }


    //
    #if UNITY_EDITOR
    //
    private void OnEnable(){
        if (_worldSphereController == null) 
        { 
            _worldSphereController = FindFirstObjectByType<WorldSphereController>();
        }
    }
    //
    private void OnValidate()
    {
        // Delay to avoid Unity warning about SendMessage during OnValidate.
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            CacheSourceTextureDimensions();
            ApplyFitToTexture();
        };
    }
    //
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
    #endif
    //


    public void Initialize(WorldSphereController wsc)
    {
        if (_worldSphereController == null) { _worldSphereController = wsc; }
        ApplyFitToTexture();
    }


    public void ApplyFitToTexture()
    {
        // Defensive cache for editor timing
        if (_collider == null) SetSelfCollider();
        //if (_collider == null) GetComponent<Collider>();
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

        //_boxCollider.size = new Vector3( (x_unity_units * _colliderScale_x), (y_unity_units * _colliderScale_y), ColliderSize_z);
        Vector3 collider_size = new Vector3( (x_unity_units * _colliderScale_x), (y_unity_units * _colliderScale_y), ColliderSize_z);
        SetColliderSize(collider_size);

    }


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


    public void ConstrainToWorldSurface_x()
    {
        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);
        Vector3 surface_pos = _worldSphereController.CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        _rigidbody.position = surface_pos;

        Vector3 vel_tangential = Vector3.ProjectOnPlane(_rigidbody.linearVelocity, surface_normal);
        _rigidbody.linearVelocity = vel_tangential;

        Quaternion surface_tangent_forward = _worldSphereController.CalculateSurfaceTangentForward(transform, surface_normal);
        _rigidbody.rotation = surface_tangent_forward;
    }


    public void ConstrainToWorldSurface()
    {
        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);
        
        // Position
        Vector3 surface_pos = _worldSphereController.CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        _rigidbody.position = surface_pos;

        // Velocity
        Vector3 vel_tangential = Vector3.ProjectOnPlane(_rigidbody.linearVelocity, surface_normal);
        _rigidbody.linearVelocity = vel_tangential;

        // Angular velocity -- kill it, rotation is driven manually
        _rigidbody.angularVelocity = Vector3.zero;

        // Rotation -- re-align to surface but PRESERVE current heading
        Vector3 current_up = _rigidbody.rotation * Vector3.up;
        Vector3 tangent_up = Vector3.ProjectOnPlane(current_up, surface_normal).normalized;
        if (tangent_up.sqrMagnitude < 0.001f)
            tangent_up = Vector3.ProjectOnPlane(_rigidbody.rotation * Vector3.right, surface_normal).normalized;
        _rigidbody.rotation = Quaternion.LookRotation(surface_normal, tangent_up);
    }


}


