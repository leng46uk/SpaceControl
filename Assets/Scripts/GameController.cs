using UnityEngine;

[ExecuteAlways]
public class GameController : MonoBehaviour
{
    public static GameController Instance;
    
    [SerializeField] private WorldSurfaceManager _worldSurfaceManager;
    [SerializeField] private WorldSphereController _worldSphereController;
    [SerializeField] private SpawnController _spawnController;
    [SerializeField] private CameraController _cameraController;
    [SerializeField] private DynamicObjectController _playerShip;
    [SerializeField] private Vector3 _gravity;
    

    public int numAsteroids = 5;


     private void Awake()
    {
        Instance = this;
        
        if(_worldSurfaceManager == null) { Debug.LogError("WorldSurfaceManager not set."); }
        if(_worldSphereController == null) { Debug.LogError("WorldSphereController not set."); }
        if(_spawnController == null) { Debug.LogError("SpawnController not set."); }

    }


    void Start()
    {
        //
        // Initialise controllers and managers
        //
        _worldSurfaceManager.Initialize(_worldSphereController, _cameraController);
        //worldSphereController.Initialize();
        _spawnController.Initialize(_worldSurfaceManager, _worldSphereController);

        
        //Debug.Log("GameController Start _worldSphereController: " + _worldSphereController.name);

        _cameraController.SetLookTarget(_worldSphereController.transform);
        _cameraController.SetFollowTarget(_playerShip.transform);
        _cameraController.SetWorldSurfaceRadius(_worldSphereController.Radius);

        if (!Application.isPlaying)
        {
            return;
        }

        //
        // Settings
        //
        //float gravity_y = 2f;    //-10.0f;
        Physics.gravity = new Vector3(_gravity.x, _gravity.y, _gravity.z);

        //
        // Setup dynamic objects
        //

        // ! temp fudge
        AddDynamicObjectsInSceneToSurfaceList();       // Registers player with WorldSurfaceManager.
        // !

        _spawnController.SpawnAsteroids(numAsteroids);


    }


    void Update()
    {
        
    }


    public WorldSurfaceManager WorldSurfaceManager => _worldSurfaceManager;
    public WorldSphereController WorldSphereController => _worldSphereController;
    public SpawnController SpawnController => _spawnController;


    private void AddDynamicObjectsInSceneToSurfaceList()
    {
        var found = FindObjectsByType<DynamicObjectController>(FindObjectsSortMode.None);
        //
        Debug.Assert(found.Length > 0, "WorldSurfaceManager: No DynamicObjectController instances found.");
        //
        if(found.Length > 0){
            Debug.Log($"GameController: found {found.Length} dynamic objects.");
            //_dynamicObjectsList.AddRange(found);
            _worldSurfaceManager.RegisterDynamicObjects(found);
        }

    }


    #if UNITY_EDITOR
    void OnEnable()
    {
        //var sphere = FindObjectOfType<WorldSphereController>();
        if (_worldSphereController != null)
            _worldSphereController.OnRadiusChanged += HandleRadiusChanged;
    }

    void OnDisable()
    {
        //var sphere = FindObjectOfType<WorldSphereController>();
        if (_worldSphereController != null)
            _worldSphereController.OnRadiusChanged -= HandleRadiusChanged;
    }

    private void HandleRadiusChanged(float newRadius)
    {
        //Debug.Log("GameController HandleRadiusChanged: " + newRadius);
        _cameraController.SetWorldSurfaceRadius(newRadius);
    }
    #endif


}
