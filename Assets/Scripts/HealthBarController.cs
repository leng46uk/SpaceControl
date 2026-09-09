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
    private Vector2 POS_ANCHOR = new Vector2(0.5f, 0.02f);

    //private const float HIDE_DELAY          = 5f;

    private DamageableController    _damageableController;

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
    private bool    _isActive = true;

    private static Canvas _canvas;

    private DynamicObjectController _doc;   // !! Currently only used for dev  >  healthBarController draw flag


    private void Awake()
    {
        //Debug.Log("hbc Awake ");

        _damageableController = GetComponentInParent<DamageableController>();
        if (_damageableController == null)
        {
            Debug.LogError("HealthBarController " + name + " DamageableController not found in parent.");
            return;
        }

        //float hull_integrity_max = _damageableController.HullIntegrityMax;
        //_hullBarThickness = CalcBarThickness(hull_integrity_max);
        
        //Debug.Log("hbc Awake " + _damageableController.name + " _hullBarThickness: " + _hullBarThickness + ", _hullBarLength: " + _hullBarLength);

        _doc = GetComponentInParent<DynamicObjectController>();
        if (_doc == null)
        {
            Debug.Log("HealthBarController " + name + " DynamicObjectController not found !");
            return;
        }

        if(!Application.isPlaying)
        {
            //
            // Editor Time
            //

        }

        if(Application.isPlaying)
        {
            //
            // RunTime
            //

            _damageableController.OnDamaged   += TakeDamage;
            _damageableController.OnDestroyed += HandleDestroyed;

        }



    }


    private void OnDestroy()
    {
        if(!Application.isPlaying) return;

        if(_panel != null) 
        {
            Destroy(_panel.gameObject);
        }

        if (_damageableController == null) return;
        _damageableController.OnDamaged   -= TakeDamage;
        _damageableController.OnDestroyed -= HandleDestroyed;
    }


    private void Start()
    {
        //Debug.Log("hbc  Start");
         //Debug.Log("hbc " + _damageableController.name + " Start");

        if(_damageableController == null) return;
        if (HealthBarManager.Instance == null) return;

        HealthBarManager.Instance.Register(this);
        
        _hullBarThickness = CalcBarThickness(_damageableController.HullIntegrityMax);
        _hullBarLength = CalcBarLength(_damageableController.HullIntegrity, _hullBarThickness);

        _isActive = false;
        
    }


    private float CalcBarThickness(float integrityMax)
    {
        float num_steps = 1f + Mathf.Floor(integrityMax / THICKNESS_STEP);
        return (num_steps * THICKNESS_SCALE) + 0f;
    }


    private float CalcBarLength(float integrity, float barThickness)
    {
        //if (barThickness <= 0f) return 0f;
        return (integrity * LENGTH_SCALE / barThickness) + 0f;
    }


     private void CreateRectTransforms()
    {
        //Debug.Log("HealthBarController " + _damageableController.name + " CreateRectTransforms  hbm.i: " + HealthBarManager.Instance);

        //Canvas canvas;

        if (HealthBarManager.Instance == null)
        {
            Debug.LogError("HealthBarController  >  HealthBarManager.Instance  REQUIRED." );
        }

        if(_canvas == null)
        {
            _canvas = HealthBarManager.Instance.Canvas;
        }

        //Debug.Log("HealthBarController " + _damageableController.name + " CreateRectTransforms  canvas: " + canvas);

        // Panel to hold bars
        GameObject panel_go = new GameObject("HealthBarPanel_" + _damageableController.name);
        panel_go.transform.SetParent(_canvas.transform, false);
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
        //Debug.Log("hbc " + _damageableController.name + ", UpdateDraw start");

        if (_damageableController == null) return;

        //if (_isActive == false) return;

        //bool is_visible = _doc.

        if (_isActive == true)
        {
            if(_panel == null)
            {
                CreateRectTransforms();
            }
        }
        
        if (_panel == null)
        {
            return;
        }

        //Debug.Log("hbc " + _damageableController.name + ", UpdateDraw  cam: " + cam + ", camScale: " + camScale + "_panel: " + _panel);
        
        _panel.gameObject.SetActive(_isActive);
        
        // Update bar sizes
        //float bar_length = CalcBarLength(_damageableController.HullIntegrity, _hullBarThickness);

        
        // Hide if too small to read

        //if (HealthBarManager.Instance.CheckThicknessIsBelowThicknessMin(scaled_thickness) == true)
        //{
            //_panel.gameObject.SetActive(false);
        //    return;
        //}

        float scaled_thickness  = _hullBarThickness * camScale * DRAW_SCALE;
        float scaled_length     = _hullBarLength * camScale * DRAW_SCALE;

        //if(_damageableController.name == "cirrus")
        //Debug.Log(" " + name + " scaled_thickness: " + scaled_thickness + ", scaled_length: " + scaled_length);

        _hullBarFill.sizeDelta  = new Vector2(scaled_length, scaled_thickness);

                //float bg_padding = 2f;
        //_hullBarBg.sizeDelta    = new Vector2(scaled_length + bg_padding,   scaled_thickness + bg_padding);
        //_hullBarBg.anchoredPosition = new Vector2(-bg_padding * 0.5f,       0f);

        // Convert world pos to screen pos
        Vector3 screen_pos = cam.WorldToScreenPoint(_damageableController.transform.position);

        // Hide if behind camera
        //if (screen_pos.z < 0f)
        //{
         //   _panel.gameObject.SetActive(false);
          //  return;
        //}

        _panel.position = screen_pos;

        //Debug.Log("hbc " + _damageableController.name + ", UpdateDraw start");
    }


    private void TakeDamage(float hullDamage)
    {
        //Debug.Log("HBC " + >> get parent go + " TakeDamage: " + hullDamage);

        //UpdateValues();
        _hullBarLength = CalcBarLength(_damageableController.HullIntegrity, _hullBarThickness);
        //
        // Impliment here > list of bar segments showing changes in health, that fade over time.
        //

        //_hullBarBg.sizeDelta    = new Vector2(hull_length + 0.05f,      _hullBarThickness + 0.05f);

        // Energy bar update goes here when energy system is re-enabled

        //SetVisible(true);
        _isActive = true;
        //_hideTimer = HIDE_DELAY;
    }


    private void HandleDestroyed(float hullDamage)
    {
        //SetVisible(false);
        _isActive = false;
    }
   

}