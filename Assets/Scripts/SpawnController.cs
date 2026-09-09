using UnityEngine;
using System.Collections.Generic;

public class SpawnController : MonoBehaviour
{
    public static SpawnController Instance { get; private set; }

    [SerializeField] private Transform _spawnableItemsContainer; // Container for hold individual containers of spawn categories.

    [SerializeField] private SpawnableData[] _spawnableDataArray; // ChatGPT suggested structure  >  public array + private dictionary
    private Dictionary<string, SpawnableData> _spawnableDataByName;
    private Dictionary<string, int> _spawnCounts;
    private Dictionary<string, Transform> _spawnContainers;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if(_spawnableItemsContainer == null)
        {
            Debug.LogError("SpawnableController Awake  --_spawnableItemsContainer not set !");
        }

        InitialiseSpawnableItems();

    }


    private void InitialiseSpawnableItems()
    {
        if(_spawnableDataArray == null) return;
        if(_spawnableDataArray.Length == 0) return;
        
        _spawnableDataByName = new Dictionary<string, SpawnableData>();
        _spawnContainers = new Dictionary<string, Transform>();
        _spawnCounts = new Dictionary<string, int>();

        int item_count = 0;

        //foreach (SpawnableCategory category in _spawnableItems)
        for(var i = 0; i < _spawnableDataArray.Length; i++)
        {
            SpawnableData spawnable_data = _spawnableDataArray[i];
            if(spawnable_data == null)
            {
                continue;
            }

            if (_spawnableDataByName.ContainsKey(spawnable_data.Name))
            {
                Debug.LogError($"BuildSpawnCaregories --Duplicate category: {spawnable_data.Name}");
                continue;
            }
            
            _spawnableDataByName.Add(spawnable_data.Name, spawnable_data);
            item_count += 1;

            Transform spawn_container = GetSpawnContainer_bySpawnableData(spawnable_data);

            if (_spawnCounts.ContainsKey(spawnable_data.Name) == false)
            {
                _spawnCounts.Add(spawnable_data.Name, 0);
            }

            //Debug.Log("BuildSpawnCaregories  built spawnable[" + item_count + "]: " + spawnable_data.ContainerName + " " + spawnable_data.Name);
        }

        if (item_count == 0)
        {
            //Debug.Log("BuildSpawnableCategories --spawnable_data empty!");
        }

    }

    public Transform GetSpawnContainer_bySpawnableData(SpawnableData spawnableData)
    {
        string container_name = GetSpawnableContainerName(spawnableData);
        Transform container = GetSpawnContainer_byName(container_name);
        return container;
    }


    public Transform GetSpawnContainer_byName(string containerName)
    {
        if (_spawnContainers.ContainsKey(containerName) == false)
        {
            GameObject container_go = new GameObject(containerName);// + "Container");
            container_go.transform.SetParent(_spawnableItemsContainer, false);
            _spawnContainers.Add(containerName, container_go.transform);
        }
        return _spawnContainers[containerName];
    }


    public string GetSpawnableContainerName(SpawnableData spawnableData)
    {
        string cat_name = spawnableData.ContainerName;
        if(cat_name == null || cat_name == "" || cat_name == " ")
        {
            cat_name = spawnableData.Name;
        }
        return cat_name;
    }


    public DynamicObjectController[] SpawnAsteroids(int num)//, bool randomLinVel = true, bool randomAngVel = true)
    {
        string cat_name = "Asteroid";
        SpawnPositionType spawn_pos_type = SpawnPositionType.RandomWorld;
        DynamicObjectController[] asteroids = SpawnObjects_byCategoryName(cat_name, num, spawn_pos_type);
        return asteroids;
    }


    public DynamicObjectController[] SpawnAsteroidFragments(int num)
    {
        string cat_name = "AsteroidFragment";
        SpawnPositionType spawn_pos_type = SpawnPositionType.RandomWorld;
        DynamicObjectController[] asteroids = SpawnObjects_byCategoryName(cat_name, num, spawn_pos_type);
        return asteroids;
    }


    public DynamicObjectController[] SpawnObjects_byCategoryName(string catName, int num, SpawnPositionType posType)
    {    
        //Debug.Log("SpawnAsteroides: " + spawnName + ", pos: " + pos);
        SpawnableData spawnableData;
        if ( _spawnableDataByName.TryGetValue(catName, out spawnableData) == false )
        {
            Debug.LogError("SC SpawnObjects_byCategoryName: " + catName + " --not found !");
            return null;
        }
        DynamicObjectController[] spawned_objects = SpawnObjects(num, spawnableData, posType);
        return spawned_objects;
    }


    public DynamicObjectController[] SpawnObjects(int num, SpawnableData spawnableData, SpawnPositionType posType, GameObject spawnParent = null)
    {
        //Debug.Log("SpawnController SpawnObjects_byCategory  --categoryName: " + categoryName + ", num: " + num);
        DynamicObjectController[] batch = new DynamicObjectController[num];
        for (int i = 0; i < num; i++)
        {
            DynamicObjectController spawned_doc_i = SpawnObject(spawnableData, posType, spawnParent);
            //Debug.Log("> i: " + i + ",  spawned_doc_i: " + spawned_doc_i.name);
            batch[i] = spawned_doc_i;
        }
        return batch;
    }

    
    public DynamicObjectController SpawnObject(SpawnableData spawnableData, SpawnPositionType posType, GameObject spawnParent = null)
    {
        //Debug.Log("SpawnObject_byCategoryName --_spawnCategoriesByName: " + catName + "  start");

        if(spawnableData == null)
        {
            Debug.LogError("SpawnObject_posType --spawnableData null !");
            return null;
        }

        DynamicObjectController prefab_doc = spawnableData.Prefab;
        if(prefab_doc == null)
        {
            Debug.LogError("SpawnObject_posType spawnableData: " + spawnableData + " --prefab not set !");
            return null;
        }

        string spawn_name = "" + prefab_doc.name + "_" + _spawnCounts[spawnableData.Name];

        Vector3 pos = GetNewSpawnPos(posType);
        Vector3 surface_normal = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(pos);
        Vector3 surface_tangent_dir = WorldSurfaceSphereController.Instance.RandomDirInTangentPlane(surface_normal);
        Quaternion rot = Quaternion.LookRotation(
            surface_normal,  // forward = normal
            surface_tangent_dir   // up = random tangent heading
        );

        float lin_speed = Random.Range(spawnableData.SpeedLinearMin, spawnableData.SpeedLinearMax);
        Vector3 lin_vel = surface_tangent_dir * lin_speed;
        Vector3 ang_vel_rad = CalcRandomAngularVelocity_rad(surface_normal, spawnableData.SpeedAngularMax, spawnableData.SpeedAngularMin, spawnableData.SpeedAngularDir);

        Transform container = GetSpawnContainer_bySpawnableData(spawnableData);
        //Debug.Log("SpawnObject_byCategory[" + catName + "]: " + catName + "  pre-Instantiate");

        // >>
        // >>
        DynamicObjectController spawned_doc = SpawnPrefab(prefab_doc, spawn_name, pos, rot, lin_vel, ang_vel_rad, container);
        // >>
        // >>

        DamageableController spawned_dc = spawned_doc.GetComponent<DamageableController>();
        if(spawned_dc == null)
        {
            Debug.LogError("SpawnObject_posType spawnableData: " + spawnableData + " --DamageableController not found !");
        } else {
            spawned_dc.SetHullIntegrityInitial(spawnableData.HullIntegrity);
            spawned_dc.SetHullIntegrity(spawnableData.HullIntegrity);
            spawned_dc.SetHullIntegrityMax(spawnableData.HullIntegrity);
            //
            spawned_dc.SetContactDamage(spawnableData.ContactDamage);
            spawned_dc.SetCollisionDamageScale(spawnableData.CollisionDamageScale);
            
        }

        _spawnCounts[spawnableData.Name] += 1;        
        //Debug.Log("SpawnObject_byCategory[" + cat_index + "]: " + categoryName + "  >  " + _categorySpawnCounts[cat_index]);
        return spawned_doc;
    }


    private DynamicObjectController SpawnPrefab(DynamicObjectController prefab_doc, string spawnName, Vector3 pos, Quaternion rot, 
     Vector3 linVel, Vector3 angVel_rad, Transform spawnContainer)
    {
        if(prefab_doc == null)
        {
            Debug.LogError("SpawnObject: " + spawnName + " --prefab_doc null !" );
            return null;
        }

        DynamicObjectController spawned_doc = Instantiate(prefab_doc, pos, rot, spawnContainer);

        if(spawnName == null)
        {
            spawnName = prefab_doc.name + "_spawned";
        }
        spawned_doc.name = spawnName;
        Rigidbody spawned_rb = spawned_doc.Rigidbody;
        spawned_rb.linearVelocity = linVel;
        spawned_rb.angularVelocity = angVel_rad;

        // Note: DynamicObjectController.OnEnable() already registered this with WorldSurfaceManager
        // synchronously during Instantiate() above -- do not re-register here (was double-constraining).
        return spawned_doc;
    }


    private Vector3 GetNewSpawnPos(SpawnPositionType spawnPosType)//, DynamicObjectController prefab)
    {
        switch (spawnPosType)
        {
            case SpawnPositionType.RandomWorld:
                return WorldSurfaceSphereController.Instance.RandomSurfacePosition();

            case SpawnPositionType.WorldTop:
                return WorldSurfaceSphereController.Instance.SurfacePositionTop();

            default:
                Debug.LogError(
                    $"Unhandled SpawnPositionType: {spawnPosType}"
                );
                //return Vector3.zero;
                return WorldSurfaceSphereController.Instance.SurfacePositionTop();
        }

    }


    private Vector3 CalcRigidbodyLinearVelocity(float speed, Vector3 dir)
    {
        //Vector3 pos = rb.position;
        //Vector3 normal = pos.normalized;
        Vector3 lin_vel = dir * speed;
        //rb.linearVelocity = lin_vel;
        return lin_vel;
    }


    private Vector3 CalcRandomAngularVelocity_rad(Vector3 surfaceNormal, float randMax, float randMin = 0f, float dirSign = 0f)//, float linVelMin, float linVelMax, float angVelMin, float angVelMax)
    {
        if(dirSign == 0f)
        {
            dirSign = UtilitiesMathRandom.Sign_float();
        }

        float ang_speed_deg = Random.Range(randMin, randMax);
        float ang_speed_rad = ang_speed_deg * Mathf.Deg2Rad;
        return ang_speed_rad * dirSign * surfaceNormal;
    }


}
