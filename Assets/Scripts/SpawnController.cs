using UnityEngine;


public class SpawnController : MonoBehaviour
{
    [SerializeField] DynamicObjectController _asteroidPrefab;
    [SerializeField] Transform _asteroidsContainer;    // For Instansiate spawn parent container.
    
    [SerializeField] private float linearSpeedMin = 0f;
    [SerializeField] private float linearSpeedMax = 2f;

    [SerializeField] private float angularSpeedMin = 0f;
    [SerializeField] private float angularSpeedMax = 20f;
    
    private int _spawnCount;


    private void Awake()
    {
        if(_asteroidPrefab == null) { Debug.LogError("SpawnController _asteroidPrefab not set !"); }
        if(_asteroidsContainer == null) { Debug.LogError("SpawnController _asteroidsContainer not set !"); }
        
    }


    public void SetSpawnCount(int val = 0)
    {
        _spawnCount = val;
    }
 

    public void SpawnAsteroids(int num = 5, string batchName = null){

        if(batchName == null)
        {
            batchName = "asteroids_" + _spawnCount;
        }
        //Debug.Log("> SpawnAsteroids " + batchName + ": " + num );

        for (int i = 0; i < num; i++)
        {
            string spawn_name = batchName + "_" + i;
            DynamicObjectController asteroid = SpawnAsteroid(spawn_name);
        }

        //Debug.Log("> Spawned " + num + " asteroids.");
    }


    public DynamicObjectController SpawnAsteroid(string spawnName = null)
    {    
        Vector3 pos = WorldSphereController.Instance.RandomSurfacePosition();
        //Debug.Log("SpawnAsteroids: " + spawnName + ", pos: " + pos);
        DynamicObjectController asteroid = SpawnAsteroid(pos, spawnName);
        return asteroid;
    }
    //
    public DynamicObjectController SpawnAsteroid(Vector3 pos, string spawnName = null, bool randomLinVel = true, bool randomAngVel = true)
    {    
        if(spawnName == null)
        {
            spawnName = "asteroid_" + _spawnCount;
        }
        //Debug.Log("> SpawnAsteroid: " + spawnName);

        if(pos == null)
        {
            pos = WorldSphereController.Instance.RandomSurfacePosition();
        }
        //Debug.Log("SpawnAsteroid: " + spawnName + ", pos: " + pos);


        Vector3 surface_normal = WorldSphereController.Instance.CalcSurfaceNormal(pos);
        Vector3 random_tangent = Vector3.Cross(Random.onUnitSphere, surface_normal).normalized;

        Quaternion rot = Quaternion.LookRotation(
            surface_normal,  // forward = normal
            random_tangent   // up = random tangent heading
        );

        DynamicObjectController asteroid_doc = Instantiate(_asteroidPrefab, pos, rot, _asteroidsContainer);
        asteroid_doc.name = spawnName;
        //asteroid_doc.Initialize(_worldSphereController);

        if(randomLinVel == true) SetRandomVelocityLinear(asteroid_doc);
        if(randomAngVel == true) SetRandomVelocityAngular(asteroid_doc);

        WorldSurfaceManager.Instance.Register(asteroid_doc);
        _spawnCount += 1;
        
        return asteroid_doc;
    }



    private void SetRandomVelocityLinear(DynamicObjectController doc)//, float linVelMin, float linVelMax, float angVelMin, float angVelMax)
    {
        Rigidbody rb = doc.Rigidbody;
        Vector3 pos = rb.position;
        Vector3 normal = pos.normalized;

        Vector3 tangent = UtilitiesRandom.Tangent(normal);
        float speed = Random.Range(linearSpeedMin, linearSpeedMax);
        Vector3 lin_vel = rb.linearVelocity = tangent * speed;
        rb.linearVelocity = lin_vel;
    }


    private void SetRandomVelocityAngular(DynamicObjectController doc)//, float linVelMin, float linVelMax, float angVelMin, float angVelMax)
    {
        Rigidbody rb = doc.Rigidbody;
        Vector3 pos = rb.position;
        Vector3 normal = pos.normalized;
        Vector3 axis = normal;

        float ang_speed_deg = Random.Range(angularSpeedMin, angularSpeedMax);
        float ang_speed_rad = ang_speed_deg * Mathf.Deg2Rad;
        Vector3 ang_vel = normal * ang_speed_rad;
        rb.angularVelocity = ang_vel;
    }







}
