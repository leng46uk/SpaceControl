using UnityEngine;
using System.Collections.Generic;


public class WorldSurfaceManager : MonoBehaviour
{
    public static WorldSurfaceManager Instance { get; private set; }

    private List<DynamicObjectController> _dynamicObjectsList;


    private void Awake()
    {
        //Debug.Log("WorldSurfaceManager Awake");
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //
        Instance = this;

        _dynamicObjectsList = new List<DynamicObjectController>();

    }


    private void Start()
    {
    }


    
    public void Register(IEnumerable<DynamicObjectController> docs)
    {
        Debug.Log("WorldSurfaceManager Register --start");

        foreach (var doc in docs)
        {
            Register(doc);
        }
        //Debug.Log("WorldSurfaceManager RegisteredDynamicObjects: " + docs.Count() );
    }
    //
    public void Register(DynamicObjectController doc)
    {
        //Debug.Log("WorldSurfaceManager Register --_dynamicObjectsList: " + _dynamicObjectsList);

        _dynamicObjectsList.Add(doc);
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
    
    
    private void ConstrainDynamicObjectsToWorldSurface()
    {
        // Cull destroyed objects.  
        for (int i = _dynamicObjectsList.Count - 1; i >= 0; i--)
        {
            var bc = _dynamicObjectsList[i];
            if (bc == null)
            {
                _dynamicObjectsList.RemoveAt(i);
                continue;
            }
        }
        
        //Debug.Log("wsm ConstrainDynamicObjectsToWorldSurface");

        foreach (DynamicObjectController doc in _dynamicObjectsList)
        {
            doc.ConstrainToWorldSurface();      // This calculates the cached public doc.SurfaceNormal
        }

    }


    


}



