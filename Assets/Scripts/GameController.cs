using UnityEngine;

[ExecuteAlways]
public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [SerializeField] private CameraController _cameraController;
    [SerializeField] private InputController _inputController;
    [SerializeField] private DynamicObjectController _playerShip;
    //[SerializeField] private SpawnController _spawnController;

    [SerializeField] private Vector3 _worldGravity;
    

    public int numAsteroids = 5;        // Temp dev test


     private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("GameController Awake --Instance != null && Instance != this !?");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if(_cameraController == null) { Debug.LogError("CameraController not set."); }
        if(_inputController == null) { Debug.LogError("InputController not set."); }
        if(_playerShip == null) { Debug.LogError("PlayerShip not set."); }
        //if(_spawnController == null) { Debug.LogError("SpawnController not set."); }

    }


    void Start()
    {
        if (!Application.isPlaying) return;
        // Runtime Only
    
            if (WorldSurfaceSphereController.Instance != null)
            {
                WorldSurfaceSphereController.Instance.OnGameplayRadiusChanged -= HandleGameplayRadiusChanged;
                WorldSurfaceSphereController.Instance.OnGameplayRadiusChanged += HandleGameplayRadiusChanged;

                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_inner -= HandleGraphicRadiusChanged_inner;
                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_inner += HandleGraphicRadiusChanged_inner;

                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_outer -= HandleGraphicRadiusChanged_outer;
                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_outer += HandleGraphicRadiusChanged_outer;

            }
            
        //
        // Initialise controllers and managers
        //

        _cameraController.SetLookTarget(WorldSurfaceSphereController.Instance.transform);
        _cameraController.SetFollowTarget(_playerShip.transform);
        _cameraController.SetWorldGameplayRadius(WorldSurfaceSphereController.Instance.GameplayRadius);
        _cameraController.SetWorldGraphicRadiusInner(WorldSurfaceSphereController.Instance.GraphicRadiusInner);
        _cameraController.SetWorldGraphicRadiusOuter(WorldSurfaceSphereController.Instance.GraphicRadiusOuter);

        BillboardManager.Instance.SetCamera(_cameraController.transform);
        //Debug.Log("GameController Start --_cameraController: " + _cameraController);

        if(HealthBarManager.Instance)
        {
            HealthBarManager.Instance.SetCameraController(_cameraController);
        }

        //
        // World Scene Setup
        //

        Physics.gravity = new Vector3(_worldGravity.x, _worldGravity.y, _worldGravity.z);

        //_spawnController.SpawnAsteroids(numAsteroids);
        SpawnController.Instance.SpawnAsteroids(numAsteroids);

        if (_playerShip)
        {
            ShipController sc = _playerShip.GetComponent<ShipController>();
            _inputController.SetShip(sc);
        }

    }


    void Update()
    { 
    }

/*
    // --temp hack for getting dev objects in editor scene
    private void AddDynamicObjectsInSceneToSurfaceList()
    {
        var found = FindObjectsByType<DynamicObjectController>(FindObjectsSortMode.None);
        Debug.Assert(found.Length > 0, "WorldSurfaceManager: No DynamicObjectController instances found.");
        if(found.Length > 0){
            //Debug.Log($"GameController: found {found.Length} dynamic objects.");
            //WorldSurfaceManager.RegisterDynamicObjects(found);
        }
    }
    //
*/

    
    void OnEnable()
    {
        //
        #if UNITY_EDITOR
        //
            if (WorldSurfaceSphereController.Instance)
            {
                WorldSurfaceSphereController.Instance.OnGameplayRadiusChanged += HandleGameplayRadiusChanged;
                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_inner += HandleGraphicRadiusChanged_inner;

            }
        //
        #endif
        //

    }
    //
    void OnDisable()
    {
        //
        #if UNITY_EDITOR
        //
            if (WorldSurfaceSphereController.Instance)
            {
                WorldSurfaceSphereController.Instance.OnGameplayRadiusChanged -= HandleGameplayRadiusChanged;
                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_inner -= HandleGraphicRadiusChanged_inner;
                WorldSurfaceSphereController.Instance.OnGraphicRadiusChanged_outer -= HandleGraphicRadiusChanged_outer;
            }
        //
        #endif
        //
    }
    

    private void HandleGameplayRadiusChanged(float newGameplayRadius)
    {
        //Debug.Log("GameController HandleRadiusChanged: " + newRadius);
        
        _cameraController.SetWorldGameplayRadius(newGameplayRadius);
        
        // !! temp hack - repositons ships container when world sphere radius change.
        //
        GameObject ships_container = GameObject.Find("Ships");
        Transform sct = ships_container.transform;
        Vector3 ships_container_normal = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(sct.position);

        float offset = 10;
        Vector3 new_pos = ships_container_normal * (newGameplayRadius + offset);

        //Debug.Log("> newRadius: " + newRadius + ", ships pos: " + sct.position + ", new pos: " + new_pos);

        sct.position = new_pos;
        //
        // !!
        
    }

    private void HandleGraphicRadiusChanged_inner(float val)
    {
        Debug.Log("GameController HandleGraphicRadiusChanged_inner: " + val);
    } 

    private void HandleGraphicRadiusChanged_outer(float val)
    {
        Debug.Log("GameController HandleGraphicRadiusChanged_outer: " + val);
    } 

}
