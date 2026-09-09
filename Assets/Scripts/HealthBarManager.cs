using UnityEngine;
using System.Collections.Generic;

public class HealthBarManager : MonoBehaviour
{
    public static HealthBarManager Instance { get; private set; }

    private CameraController _cameraController;
    private Camera _cam;
    public void SetCameraController(CameraController cc)
    {
        //Debug.Log("HealthBarManager SetCamera: " + cc);
        _cameraController = cc;
        if(_cameraController != null)
        {
            _cam = _cameraController.Camera;
            if(_cam == null) Debug.LogError("hbm SetCameraController  --_cam null !");
        }
        
    }

    //[SerializeField] private GameObject _screenCanvas_go;
    [SerializeField] private Canvas _screenSpaceCanvas;
    public Canvas Canvas => _screenSpaceCanvas;

    private readonly List<HealthBarController> _list = new();

    //private const float PIXEL_HEIGHT_MIN    = 2f;   // hide bars below this screen pixel height
    //private const float PIXEL_HEIGHT_MAX    = 40f;

    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        //
  
        //GameObject canvas_go = GameObject.Find("WorldCanvas");

        if (_screenSpaceCanvas == null)
        {
            Debug.LogError($"{name}:  Screen Space Canvas REQUIRED  --is not set.", this);
            //enabled = false;
            //return;
        }

        //_screenCanvas = canvas_go.GetComponent<Canvas>();
        //if(_canvas == null) Debug.LogError("HealthBarManager Awake --_canvas == null !");

        //Debug.Log("HealthBarManager Awake  --end");
    }


    
    

    public void Register(HealthBarController hbc)
    {
        if (_list.Contains(hbc)) return;
        _list.Add(hbc);
        //Debug.Log("HealthBarManager Register: " + hbc.transform.parent.name);
    }
    //
    public void Unregister(HealthBarController hbc)
    {
        if (_list.Contains(hbc)) return;
        _list.Remove(hbc);
        Debug.Log("HealthBarManager UnRegister: " + hbc.transform.parent.name);
    }

/*
    public bool CheckThicknessIsBelowThicknessMin(float scaledThickness)
    {
        return scaledThickness < PIXEL_HEIGHT_MIN;
    }


    public bool CheckThicknessIsAboveThicknessMax(float scaledThickness)
    {
        return scaledThickness >= PIXEL_HEIGHT_MAX;
    }
*/


    private void LateUpdate()
    {
        UpdateHealthBars();
    }


    private void UpdateHealthBars()
    {
        //Debug.Log("HealthBarManager UpdateHealthBars  --start");
        if (_cameraController == null) return;

        //
        // Cull destroyed
        //
        for (int i = _list.Count - 1; i >= 0; i--)
        {
            if (_list[i] == null)
                _list.RemoveAt(i);
        }

        //Camera cam = _cameraController.Camera;
        float cam_scale = _cameraController.CalcOrthoScale();           // Can be optimize chache value >>
        
        //Debug.Log("hbm UpdateHealthBars  _cameraController: " + _cameraController + ", cam_scale: " + cam_scale);

        foreach (HealthBarController hbc in _list)
        {
            if(hbc == null)
            {
                Debug.LogError("HBM LateUpdate --hbc == null !");
                continue;
            }

            hbc.UpdateDraw(_cam, cam_scale);
        }

        //Debug.Log("HealthBarManager UpdateHealthBars  --end");
    }


    
}