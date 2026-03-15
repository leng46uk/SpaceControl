using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class DynamicObjectController : MonoBehaviour
{
    // --- Global ---
    public const float PixelsPerUnit = 100f;  // PascalCase for constants
    public const float ColliderSize_z = 0.1f;

    private const float QuadScale_z = 1.0f;

    // --- Per object ---
    [SerializeField] private Vector2Int _sourceTextureDimensions; // set in editor, used in build
    [SerializeField] private float _imageScale = 1.0f;


    private static WorldSphereController _worldSphereController;
    private Rigidbody _rigidbody;
    private BoxCollider _boxCollider;
    private Transform _quad;
    private MeshRenderer _meshRend2d;
    private Transform _cube;
    private MeshRenderer _meshRend3d;
    

    private void Awake()
    {
        //Debug.Log("DynamicObjectController " + name + " Awake");

        _rigidbody = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
        //if (_boxCollider == null) Debug.LogError("DynamicObjectController " + name + " _boxCollider not found !");

        _quad = transform.Find("Quad");
        if (_quad == null) Debug.LogError("DynamicObjectController " + name + " _quad not found !");

        _meshRend2d = _quad.GetComponent<MeshRenderer>();
        if (_meshRend2d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend2d not found !");

        _cube = transform.Find("Cube");
        if (_cube == null) Debug.LogError("DynamicObjectController " + name + " _cube not found !");

        _meshRend3d = _cube.GetComponent<MeshRenderer>();
        if (_meshRend3d == null) Debug.LogError("DynamicObjectController " + name + " _meshRend3d not found !");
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
        if (_boxCollider == null) _boxCollider = GetComponent<BoxCollider>();
        if (_quad == null) _quad = transform.Find("Quad");
        if (_cube == null) _cube = transform.Find("Cube");
        if (_boxCollider == null || _quad == null || _cube == null) return;
            
        if (_sourceTextureDimensions == Vector2Int.zero)
        {
            //Debug.LogWarning("DynamicObjectController " + name + " : _sourceTextureDimensions not set !");
            return;
        }

        float x_unity_units  = (_sourceTextureDimensions.x / PixelsPerUnit) * _imageScale;
        float y_unity_units = (_sourceTextureDimensions.y / PixelsPerUnit) * _imageScale;

        _quad.localScale  = new Vector3(x_unity_units, y_unity_units, QuadScale_z);
        _boxCollider.size = new Vector3(x_unity_units, y_unity_units, ColliderSize_z);
        _cube.localScale  = new Vector3(x_unity_units, y_unity_units, ColliderSize_z);
    }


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


    public void ConstrainToWorldSurface()
    {
        Vector3 surface_normal = _worldSphereController.CalcSurfaceNormal(transform.position);
        Vector3 surface_pos = _worldSphereController.CalcPositionProjectedToSurface_surfaceNormal(surface_normal);
        _rigidbody.position = surface_pos;

        Vector3 vel_tangential = Vector3.ProjectOnPlane(_rigidbody.linearVelocity, surface_normal);
        _rigidbody.linearVelocity = vel_tangential;

        Quaternion surface_tangent_forward = _worldSphereController.CalculateSurfaceTangentForward(transform, surface_normal);
        _rigidbody.rotation = surface_tangent_forward;
    }


}


