using UnityEngine;
using System.Collections.Generic;
//using System.Linq;  // For IEnumerable Count


public class WorldSurfaceManager : MonoBehaviour
{
    public static WorldSurfaceManager Instance { get; private set; }

    //[SerializeField] private CameraController _cameraController;
    //[SerializeField] private WorldSphereController _worldSphereController;
    [SerializeField] private List<DynamicObjectController> _dynamicObjectsList;


    private void Awake()
    {
        //Debug.Log("> WorldSurfaceManager Awake");
        Instance = this;

    }


    private void Start()
    { 
    }


    
    public void Register(IEnumerable<DynamicObjectController> docs)
    {
        foreach (var doc in docs)
        {
            Register(doc);
        }
        //Debug.Log("WorldSurfaceManager RegisteredDynamicObjects: " + docs.Count() );
    }
    //
    public void Register(DynamicObjectController doc)
    {
        _dynamicObjectsList.Add(doc);

        //if (doc.TryGetComponent<ShipController>(out var ship))
        //{
         //   ship.SetSurfaceController(_worldSphereController);
        //}

        //Debug.Log("WorldSurfaceManager RegisteredDynamicObject: " + doc.name);
    }



    public void Unregister(IEnumerable<DynamicObjectController> docs)
    {
        foreach (var doc in docs)
        {
            //if (doc != null) _dynamicObjectsList.Remove(doc);
            Unregister(doc);
            //Debug.Log("WorldSurfaceManager UnregisteredDynamicObject: " + doc.name);
        }
    }
    //
    public void Unregister(DynamicObjectController doc)
    {
        _dynamicObjectsList.Remove(doc);
        //Debug.Log("WorldSurfaceManager UnregisteredDynamicObject: " + doc.name);
    }


    private void FixedUpdate()
    {
        ConstrainDynamicObjectsToWorldSurface();
    }
    //
    public void ConstrainDynamicObjectsToWorldSurface()
    {
        //
        // Cull destroyed
        //
        for (int i = _dynamicObjectsList.Count - 1; i >= 0; i--)
        {
            var bc = _dynamicObjectsList[i];
            if (bc == null)
            {
                _dynamicObjectsList.RemoveAt(i);
                continue;
            }
        }
        

        foreach (DynamicObjectController doc in _dynamicObjectsList)
        {
            doc.ConstrainToWorldSurface();      // This calculates the cached public doc.SurfaceNormal
            //ConstrainToWorldSurface(doc);
        }
    }



}



