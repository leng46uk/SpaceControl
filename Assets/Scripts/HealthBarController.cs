using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    private const float DRAW_SCALE     = 10f;
    private const float LENGTH_SCALE     = 02.02f;
    private const float THICKNESS_SCALE     = 02.02f;
    private const float THICKNESS_STEP      = 100f;
    private const float POS_OFFSET_BOUNDS_SCALE   = 1.0f;
    private Vector2 POS_ANCHOR = new Vector2(0.5f, 0.04f);
    private const float HIDE_DELAY          = 5f;

    private DamageController    _damageController;

    private RectTransform       _panel;
    private RectTransform       _hullBarFill;
    private RectTransform       _hullBarBg;
    //private RectTransform       _energyBarFill;
    //private RectTransform       _energyBarBg;

    private float   _hullBarThickness;
    private float   _hullBarLength;
    //private float   _energyBarThickness;
    //private float   _hullIntegrityMax;
    //private float   _energyIntegrityMax;
    //private float   _hideTimer;
    private bool    _isVisible = true;


    private void Awake()
    {
        //Debug.Log("hbc Awake ");

        _damageController = GetComponentInParent<DamageController>();
        if (_damageController == null)
        {
            Debug.LogError("HealthBarController " + name + " DamageController not found in parent.");
            return;
        }

        //float hull_integrity_max = _damageController.HullIntegrityMax;
        //_hullBarThickness = CalcBarThickness(hull_integrity_max);
        
        //Debug.Log("hbc Awake " + _damageController.name + " _hullBarThickness: " + _hullBarThickness + ", _hullBarLength: " + _hullBarLength);

        // Energy not yet implemented -- zero for now
        //_energyIntegrityMax = 0f;
        //_energyBarThickness    = 0f;

        if(!Application.isPlaying)
        {
            //
            // Editor Time
            //

            if(_damageController == null) 
            {
                _damageController = GetComponentInParent<DamageController>();
            }
            
            CreateRectTransforms();

            _hullBarThickness = CalcBarThickness(_damageController.HullIntegrityMax);
            _hullBarLength = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);
            Debug.Log("hbc " + _damageController.name + " Start  _hbt: " + _hullBarThickness + " _hbl: " + _hullBarLength);

            return;
        }

        //
        // RunTime Only
        //

        _damageController.OnDamaged   += TakeDamage;
        _damageController.OnDestroyed += HandleDestroyed;

    }


    private void OnDestroy()
    {
        if(!Application.isPlaying) return;

        if(_panel != null) 
        {
            Destroy(_panel.gameObject);
        }

        if (_damageController == null) return;
        _damageController.OnDamaged   -= TakeDamage;
        _damageController.OnDestroyed -= HandleDestroyed;
    }


    private void Start()
    {
        //Debug.Log("hbc  Start");
         //Debug.Log("hbc " + _damageController.name + " Start");

        //CreateRectTransforms();
        //UpdateValues();
        //UpdateDraw();
      

         //Debug.Log("HealthBarController " + _damageController.name + " OnValidate");

      if (HealthBarManager.Instance == null) return;

        HealthBarManager.Instance.Register(this);
        
        //Debug.Log("Start " + _damageController.name + "");
        _hullBarThickness = CalcBarThickness(_damageController.HullIntegrityMax);
        _hullBarLength = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);
        //Debug.Log("hbc Start " + _damageController.name + " _hbt: " + _hullBarThickness + ", _hbl: " + _hullBarLength);

        //SetVisible(true);
        _isVisible = true;

        
    }


    private float CalcBarThickness(float integrityMax)
    {
        float num_steps = 1f + Mathf.Floor(integrityMax / THICKNESS_STEP);
        return num_steps * THICKNESS_SCALE;
    }

    private float CalcBarLength(float integrity, float barThickness)
    {
        //if (barThickness <= 0f) return 0f;
        return integrity * LENGTH_SCALE / barThickness;
    }


     private void CreateRectTransforms()
    {
        //Debug.Log("HealthBarController " + _damageController.name + " CreateRectTransforms  hbm.i: " + HealthBarManager.Instance);

        Canvas canvas;

        if (HealthBarManager.Instance)
        {
            canvas = HealthBarManager.Instance.Canvas;
        }
        else
        {
            GameObject canvas_go = GameObject.Find("WorldCanvas");
            canvas = canvas_go.GetComponent<Canvas>();
        }

        //Debug.Log("HealthBarController " + _damageController.name + " CreateRectTransforms  canvas: " + canvas);


        // Panel to hold bars
        GameObject panel_go = new GameObject("HealthBarPanel_" + _damageController.name);
        panel_go.transform.SetParent(canvas.transform, false);
        _panel = panel_go.AddComponent<RectTransform>();

        //_hullBarBg      = CreateBar("HullBg",       Color.black,                _panel);
        _hullBarFill    = CreateBar("HullFill",      new Color(0.8f, 0f, 0f),   _panel);
        //_energyBarBg    = CreateBar("EnergyBg",      Color.black,                _panel);
        //_energyBarFill  = CreateBar("EnergyFill",    new Color(0f, 0.9f, 0.9f), _panel);

        //_energyBarBg.gameObject.SetActive(false);
        //_energyBarFill.gameObject.SetActive(false);
    }


    private RectTransform CreateBar(string barName, Color color, RectTransform parent)
    {
        GameObject go = new GameObject(barName);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = POS_ANCHOR;
        rt.pivot = new Vector2(0.5f, 0.5f);
        return rt;
    }


    public void UpdateDraw(Camera cam, float camScale)
    {
        if (_damageController == null) return;

        if (_isVisible == false) return;

        if(_panel == null)
        {
            CreateRectTransforms();
        }

        //Debug.Log("hbc " + _damageController.name + ", UpdateDraw  cam: " + cam + ", camScale: " + camScale + "_panel: " + _panel);

        _panel.gameObject.SetActive(_isVisible);

        // Update bar sizes
        //float bar_length = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);

        
        // Hide if too small to read

        //if (HealthBarManager.Instance.CheckThicknessIsBelowThicknessMin(scaled_thickness) == true)
        //{
            //_panel.gameObject.SetActive(false);
        //    return;
        //}

        float scaled_thickness  = _hullBarThickness * camScale * DRAW_SCALE;
        float scaled_length     = _hullBarLength * camScale * DRAW_SCALE;

        //if(_damageController.name == "cirrus")
        //Debug.Log(" " + name + " scaled_thickness: " + scaled_thickness + ", scaled_length: " + scaled_length);

        _hullBarFill.sizeDelta  = new Vector2(scaled_length, scaled_thickness);

                //float bg_padding = 2f;
        //_hullBarBg.sizeDelta    = new Vector2(scaled_length + bg_padding,   scaled_thickness + bg_padding);
        //_hullBarBg.anchoredPosition = new Vector2(-bg_padding * 0.5f,       0f);

        // Convert world pos to screen pos
        Vector3 screen_pos = cam.WorldToScreenPoint(_damageController.transform.position);

        // Hide if behind camera
        //if (screen_pos.z < 0f)
        //{
         //   _panel.gameObject.SetActive(false);
          //  return;
        //}

        _panel.position = screen_pos;

        
    }


/*
    private void SetLocalPos_byColliderBounds()
    {
        // Offset above object proportional to collider bounds
        Collider col = _damageController.GetComponent<Collider>();
        if (col == null) return;

        Bounds col_bounds = col.bounds;
        float col_bounds_avg = (col_bounds.size.x + col_bounds.size.y) * 0.5f;
        
        float local_pos_y =  col_bounds_avg * POS_OFFSET_BOUNDS_SCALE;
        transform.localPosition = new Vector3(0f, local_pos_y, 0f);
    }
    */


/*
    private void UpdateBars()
    {
        float hull_length = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);

        _hullBarFill.sizeDelta  = new Vector2(hull_length,              _hullBarThickness);
        //_hullBarBg.sizeDelta    = new Vector2(hull_length + 0.05f,      _hullBarThickness + 0.05f);

        // Energy bar update goes here when energy system is re-enabled
    }
    */


    private void TakeDamage(float hullDamage)
    {
        //UpdateValues();
        _hullBarLength = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);
        //
        // Impliment here > list of bar segments showing changes in health, that fade over time.
        //

        //_hullBarBg.sizeDelta    = new Vector2(hull_length + 0.05f,      _hullBarThickness + 0.05f);

        // Energy bar update goes here when energy system is re-enabled

        //SetVisible(true);
        //_hideTimer = HIDE_DELAY;
    }

/*
    private void UpdateValues()
    {
        float hull_bar_length = CalcBarLength(_damageController.HullIntegrity, _hullBarThickness);
        _hullBarFill.sizeDelta  = new Vector2(hull_bar_length, _hullBarThickness);
    }
    */


    private void HandleDestroyed(float hullDamage)
    {
        //SetVisible(false);
        _isVisible = false;
    }

/*
    private void Update()
    {
        if (_isVisible == false) return;
        _hideTimer -= Time.deltaTime;
        if (_hideTimer <= 0f)
            SetVisible(false);
    }
*/

/*
    private void SetVisible(bool visible)
    {
        _isVisible = visible;

        //if(_panel != null){
         //   _panel.gameObject.SetActive(visible;
        //}
    }
    */

/*
    public void SetSelected(bool isSelected)
    {
        if (isSelected == true)
        {
            SetVisible(true);
            _hideTimer = float.MaxValue; // stay visible while selected
        }
        else
        {
            _hideTimer = HIDE_DELAY; // resume normal hide timer
        }

    }
*/

   

}