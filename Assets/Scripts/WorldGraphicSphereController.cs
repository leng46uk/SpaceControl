using UnityEngine;

[ExecuteAlways]
public class WorldGraphicSphereController : MonoBehaviour
{
    public static WorldGraphicSphereController Instance { get; private set; }

    //[SerializeField] private Transform _spheresContainer;     // Maybe use for select between several spheres.

    [SerializeField] private GameObject _sphere;
    private MeshRenderer _meshRenderer;


    private void Awake()
    {
        //Debug.Log("WorldGraphicSphereController Awake  --start");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //
        Instance = this;

        //

        if(_sphere == null)
        {
            Debug.LogError("WorldGraphicSphereController Awake  --_sphere  null !");
            //return;
        }
        //
        _meshRenderer = _sphere.GetComponent<MeshRenderer>();
        if(_meshRenderer == null)
        {
            Debug.LogError("WorldGraphicSphereController Awake  --_meshRenderer  null !");
            //return;
        }



    }


    private void Start()
    {
        //Debug.Log("WorldGraphicSphereController Start  --start.");

        SetRadius(WorldSurfaceSphereController.Instance.Radius);

        if (!Application.isPlaying) return;
        //
        // Runtime Time Only
        //

        //SetRadius(WorldSurfaceSphereController.Instance.Radius);

        WorldSurfaceSphereController.Instance.OnRadiusChanged -= HandleWorldSurfaceRadiusChanged;
        WorldSurfaceSphereController.Instance.OnRadiusChanged += HandleWorldSurfaceRadiusChanged;

    }


    public void SetRadius(float newRad)
    {
        float diam = newRad * 2f;
        _sphere.transform.localScale = new Vector3(diam, diam, diam);
    }


    public void SetDrawFlag(bool val)
    {
        _meshRenderer.enabled = val;
    }


    void OnEnable()
    {
        //Debug.Log("WGSC OnEnable  --start.");

        //
        #if UNITY_EDITOR

            if (WorldSurfaceSphereController.Instance)
            {
                WorldSurfaceSphereController.Instance.OnRadiusChanged += HandleWorldSurfaceRadiusChanged;
            }
        
        #endif
        //

    }
    //
    private void OnDisable()
    {
        //
        #if UNITY_EDITOR
        
            if (WorldSurfaceSphereController.Instance)
            {
                WorldSurfaceSphereController.Instance.OnRadiusChanged -= HandleWorldSurfaceRadiusChanged;
            }

        #endif
        //
    }


    private void HandleWorldSurfaceRadiusChanged(float newRad)
    {
        //Debug.Log("WorldGraphicSphereController HandleWorldSurfaceRadiusChanged: " + newRad);
        
        //
        // Basic  >  just follow world-surface-rad.
        //

        SetRadius(newRad);

    }




}
