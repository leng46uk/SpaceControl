using UnityEngine;

[ExecuteAlways]
public class GameController : MonoBehaviour
{
    public static GameController Instance;
    
    [SerializeField] private WorldSurfaceManager _worldSurfaceManager;
    [SerializeField] private WorldSphereController _worldSphereController;
    [SerializeField] private SpawnController _spawnController;
    [SerializeField] private CameraController _cameraController;
    [SerializeField] private InputController _inputController;
    [SerializeField] private DynamicObjectController _playerShip;
    [SerializeField] private Vector3 _gravity;
    

    public int numAsteroids = 5;


    public WorldSurfaceManager WorldSurfaceManager => _worldSurfaceManager;
    public WorldSphereController WorldSphereController => _worldSphereController;
    public SpawnController SpawnController => _spawnController;



     private void Awake()
    {
        Instance = this;
        if(_worldSurfaceManager == null) { Debug.LogError("WorldSurfaceManager not set."); }
        if(_worldSphereController == null) { Debug.LogError("WorldSphereController not set."); }
        if(_inputController == null) { Debug.LogError("InputController not set."); }
        if(_playerShip == null) { Debug.LogError("PlayerShip not set."); }
        if(_spawnController == null) { Debug.LogError("SpawnController not set."); }

    }


    void Start()
    {
        //
        // Initialise controllers and managers
        //

        _worldSurfaceManager.Initialize(_worldSphereController, _cameraController);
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

        Physics.gravity = new Vector3(_gravity.x, _gravity.y, _gravity.z);

        //
        // Setup dynamic objects
        //

        // !> temp fudge
        AddDynamicObjectsInSceneToSurfaceList();       // Registers player with WorldSurfaceManager.
        // !>

        _spawnController.SpawnAsteroids(numAsteroids);


        if (_playerShip)
        {
            ShipController sc = _playerShip.GetComponent<ShipController>();
            if(sc == null)
            {
                Debug.LogError("GameController Start _playerShip  missing ShipController !");
            }
            else
            {
                _inputController.SetShip(sc);
            }


        }

    }


    void Update()
    { 
    }


    // --temp hack for getting dev objects in editor scene
    private void AddDynamicObjectsInSceneToSurfaceList()
    {
        var found = FindObjectsByType<DynamicObjectController>(FindObjectsSortMode.None);
        Debug.Assert(found.Length > 0, "WorldSurfaceManager: No DynamicObjectController instances found.");
        if(found.Length > 0){
            //Debug.Log($"GameController: found {found.Length} dynamic objects.");
            _worldSurfaceManager.RegisterDynamicObjects(found);
        }
    }
    //


    //
    #if UNITY_EDITOR
    void OnEnable()
    {
        if (_worldSphereController != null)
            _worldSphereController.OnRadiusChanged += HandleRadiusChanged;
    }
    //
    void OnDisable()
    {
        if (_worldSphereController != null)
            _worldSphereController.OnRadiusChanged -= HandleRadiusChanged;
    }
    //
    private void HandleRadiusChanged(float newRadius)
    {
        //Debug.Log("GameController HandleRadiusChanged: " + newRadius);
        

        // !! temp dev hack
        //
        Transform ships_container = GameObject.Find("Ships").transform;
        ships_container.position = new Vector3(ships_container.position.x, ships_container.position.y, -newRadius);
        
        //
        // !!

        _cameraController.SetWorldSurfaceRadius(newRadius);
    }
    #endif
    //

}
