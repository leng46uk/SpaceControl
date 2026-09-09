using UnityEngine;

[ExecuteAlways]
public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [SerializeField] private CameraController _cameraController;
    [SerializeField] private SphereCollider _worldSurfaceSphereCollider;

    [SerializeField] private InputController _inputController;
    [SerializeField] private DynamicObjectController _playerShip;

    [SerializeField] private Vector3 _worldGravity;
    

    public int _numAsteroids = 5;        // Temp dev 
    public int _numAsteroidFragments = 20;

    [SerializeField] private bool _worldGraphicSphereDrawFlag = true;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("GameController Awake --Instance != null && Instance != this !?");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if(_cameraController == null) { Debug.LogError("GC Awake --_cameraController not set."); }
        //if(_worldSurfaceSphereCollider == null) { Debug.LogError("GC Awake --_worldSurfaceSphereCollider not set."); }
        if(_inputController == null) { Debug.LogError("GC Awake --_inputController not set."); }
        if(_playerShip == null) { Debug.LogError("GC Awake --_playerShip not set."); }

    }


    void Start()
    {
        if (!Application.isPlaying) return;
        //
        // Runtime Only
        //
    
        if (WorldSurfaceSphereController.Instance == null)
        {
            Debug.Log("GC Start WorldSurfaceSphereController.Instance == null !");
        }
        else
        {
            WorldSurfaceSphereController.Instance.OnRadiusChanged -= HandleWorldSurfaceRadiusChanged;
            WorldSurfaceSphereController.Instance.OnRadiusChanged += HandleWorldSurfaceRadiusChanged;
        }
            
        //
        // Initialise controllers and managers
        //

        if(_cameraController.WorldCenter == null)
        {
            _cameraController.SetWorldCenter(WorldSurfaceSphereController.Instance.transform);
        }

        if(_cameraController.FollowTarget == null){
            _cameraController.SetFollowTarget(_playerShip.transform);
        }

        //if(BillboardManager.Instance)
        //{
            BillboardManager.Instance.SetCameraController(_cameraController);
        //}

        if(HealthBarManager.Instance)
        {
            HealthBarManager.Instance.SetCameraController(_cameraController);
        }

        //
        // World Scene Setup
        //

        Physics.gravity = new Vector3(_worldGravity.x, _worldGravity.y, _worldGravity.z);

        SpawnController.Instance.SpawnAsteroids(_numAsteroids);
        SpawnController.Instance.SpawnAsteroidFragments(_numAsteroidFragments);

        if (_playerShip)
        {
            ShipController sc = _playerShip.GetComponent<ShipController>();
            _inputController.SetShip(sc);
        }

        if(WorldGraphicSphereController.Instance){
            WorldGraphicSphereController.Instance.SetDrawFlag(_worldGraphicSphereDrawFlag);
        }

        if(StarfieldController.Instance){
            StarfieldController.Instance.GenerateStars();
        }

    }


    void Update()
    { 
    }

    
    void OnEnable()
    {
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
    void OnDisable()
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


    #if UNITY_EDITOR
    private bool _validateQueued;   // Guard so rapid inspector edits don't queue many delayCall lambdas.
    #endif

    private void OnValidate()
    {

        #if UNITY_EDITOR
        //
            if (_validateQueued) return;
            _validateQueued = true;

            UnityEditor.EditorApplication.delayCall += () =>
            {
                _validateQueued = false;
                if (this == null) return;   // object may have been destroyed before delayCall fires

                //Debug.Log("GC OnValidate  --start.");

                if(WorldGraphicSphereController.Instance)
                {
                    //Debug.Log("GC OnValidate  --WGSC Instance");
                    WorldGraphicSphereController.Instance.SetDrawFlag(_worldGraphicSphereDrawFlag);
                }
            };

        //
        #endif
        
    }
    

    private void HandleWorldSurfaceRadiusChanged(float newRad)
    {
        Debug.Log("GameController HandleWorldSurfaceRadiusChanged: " + newRad);
        
        _cameraController.SetWorldSurfaceRadius(newRad);
        
        // ============================================================================
        // TEMP DEV HACK - disposable. Repositions the "Ships" container when the world
        // sphere radius changes in the editor, using a hardcoded height offset and a
        // find-by-name lookup. Not for shipping - replace with proper surface-height
        // handling in WorldSurfaceManager / per-object constraint logic.
        // ============================================================================
        if(newRad > 20)
        {
            GameObject ships_container = GameObject.Find("Ships");
            if (ships_container != null)
            {
                Transform sct = ships_container.transform;
                Vector3 ships_container_normal = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(sct.position);

                float offset = 10;
                Vector3 new_pos = ships_container_normal * (newRad + offset);

                //Debug.Log("GC HandleWorldSurfaceRadiusChanged: " + newRad + ", ships pos: " + sct.position + ", new pos: " + new_pos);

                sct.position = new_pos;
            }
        }
        //
        // !!


        if (_worldSurfaceSphereCollider)
        {
            _worldSurfaceSphereCollider.transform.localScale = new Vector3(newRad, newRad, newRad);
        }
        
    }


}