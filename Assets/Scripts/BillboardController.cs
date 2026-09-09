using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class BillboardController : MonoBehaviour
{
    private MeshRenderer _quad;
    public MeshRenderer Quad => _quad;

    private Transform _parent;
    public Transform Parent => _parent;

    private DynamicObjectController _parentDoc;
    public DynamicObjectController DynamicObjectController => _parentDoc;

/*
    private bool _renderFlag;
    public bool RenderFlag()
    {
        return _renderFlag;
    }
    public void SetRenderFlag(bool val)
    {
        _renderFlag = val;
        _quad.enabled = val;
    }
    */



    private bool _isCameraSideFlag;
    public bool IsCameraSide()
    {
        return _isCameraSideFlag;
    }
    public void SetIsCameraSideFlag(bool val)
    {
        _isCameraSideFlag = val;
    }


    private void Awake()
    {
        _quad = GetComponent<MeshRenderer>();
        
        _parent = transform.parent;
        if (_parent == null)
        {
            Debug.LogError("BillboardController parent not found !", this);
        }

        _parentDoc = _parent.GetComponent<DynamicObjectController>();
        if (_parentDoc == null)
        {
            Debug.LogError("BillboardController parent DynamicObjectController not found !", this);
        }
        
    }


    private void OnEnable()
    {
        if (!Application.isPlaying) return;
        if (BillboardManager.Instance == null) return;

        BillboardManager.Instance.Register(this);
        
    }
    //
    private void OnDisable()
    {
        if (!Application.isPlaying) return;
        if (BillboardManager.Instance == null) return;
        
        BillboardManager.Instance.Unregister(this);
    }


    public Vector3 ParentSurfaceNormal()
    {
        return _parentDoc.SurfaceNormal;
    }


}