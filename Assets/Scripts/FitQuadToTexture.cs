using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class FitQuadToTexture : MonoBehaviour
{
    // Universal pixels per unit
    public static float pixelsPerUnit = 100f;  // adjust once for your scene
    public float imageScale = 1f;  // dev temp scale 

    #if UNITY_EDITOR

    private void OnEnable()
    {
        UpdateImageTexture();
    }

    private void OnValidate()
    {
        UpdateImageTexture();
    }

    private void UpdateImageTexture()
    {
        //Debug.Log("FitQuadToTexture " + name + " OnEnable");

        Transform q = transform.Find("Quad");
        if (q == null){
            Debug.LogError("FitQuadToTexture " + name + ": child Quad not found !");
            return;
        }

        Renderer rend = q.GetComponent<Renderer>();
        if (rend == null){
            Debug.LogError("FitQuadToTexture " + name + ": Quad Renderer not found !");
            return;
        }

        Texture tex = rend.sharedMaterial.mainTexture;
        if (tex == null){
            Debug.LogError("FitQuadToTexture " + name + ": Quad Texture not found !");
            return;
        }

        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null){
            Debug.LogError("FitQuadToTexture " + name + ": BoxCollider not found !");
            return;
        }

        string path = AssetDatabase.GetAssetPath(tex);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        
        if (importer == null)
        {
            Debug.LogError("FitQuadToTexture " + name + ": TextureImporter not found !");
            return;
        }
            //w = importer.sourceTextureWidth;
            //h = importer.sourceTextureHeight;
        int w;
        int h;
        importer.GetSourceTextureWidthAndHeight(out w, out h);
        
        float widthInUnits  = (w / pixelsPerUnit) * imageScale;
        float heightInUnits = (h / pixelsPerUnit) * imageScale;
        //Debug.Log("FitQuadToTexture " + name + "  [" + w + ", " + h + "], imageScale: " + imageScale + "  >>  (" + widthInUnits + ", " + heightInUnits + ")" );
        q.localScale = new Vector3(widthInUnits, heightInUnits, 1f);
        box.size = new Vector3(widthInUnits, heightInUnits, 1f);

    }

    #endif

}