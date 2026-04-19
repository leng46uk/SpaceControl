using UnityEngine;
using System.Collections.Generic;

public class HealthBarManager : MonoBehaviour
{
    public static HealthBarManager Instance { get; private set; }

    public CameraController _cameraController { get; private set; }

    private Canvas _canvas;
    public Canvas Canvas => _canvas;

    private readonly List<HealthBarController> _list = new();

    private const float MIN_PIXEL_HEIGHT    = 2f;   // hide bars below this screen pixel height

    

    private void Awake()
    {
        Instance = this;
  
        GameObject canvas_go = GameObject.Find("WorldCanvas");
        _canvas = canvas_go.GetComponent<Canvas>();
        if(_canvas == null) Debug.LogError("HealthBarManager Awake --_canvas == null !");

    }


    public void SetCamera(CameraController cc)
    {
        //Debug.Log("HealthBarManager SetCamera: " + cc);
        _cameraController = cc;
    }
    

    public void Register(HealthBarController hbc)
    {
        if (_list.Contains(hbc)) return;
        _list.Add(hbc);
    }
    //
    public void Unregister(HealthBarController hbc)
    {
        if (_list.Contains(hbc)) return;
        _list.Remove(hbc);
    }


    public bool CheckThicknessIsBelowThicknessMin(float scaledThickness)
    {
        return scaledThickness < MIN_PIXEL_HEIGHT;
    }


    private void LateUpdate()
    {
        if (_cameraController == null) return;

        // Cull destroyed
        for (int i = _list.Count - 1; i >= 0; i--)
        {
            if (_list[i] == null)
                _list.RemoveAt(i);
        }

        Camera cam = _cameraController.Camera;
        float cam_scale = _cameraController.CalcOrthoScale();
        //Debug.Log("hbm LateUpdate  cam: " + cam + ", cam_scale: " + cam_scale);

        foreach (HealthBarController hbc in _list)
        {
            hbc.UpdateDraw(cam, cam_scale);
        }
    }

}