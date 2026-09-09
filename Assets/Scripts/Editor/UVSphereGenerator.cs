using UnityEngine;
using UnityEditor;
using System.IO;

public class UVSphereGenerator : ScriptableWizard
{
    [Header("Sphere Settings")]
    public int longitudeSegments = 32;//64;
    public int latitudeSegments = 24;//48;
    public float radius = 0.5f;
    public bool renderOutsideSurface = true;

    [Header("Output")]
    public string meshName_prefix = "UVSphere";
    public bool assignToSelected = true;

    //[MenuItem("SpaceControl/Generate UV Sphere")]
    [MenuItem("Component/Mesh/Generate UV Sphere")]
    static void CreateWizard()
    {
        DisplayWizard<UVSphereGenerator>("Generate UV Sphere", "Generate");
    }

    void OnWizardCreate()
    {
        Mesh mesh = GenerateUVSphere(longitudeSegments, latitudeSegments, radius, renderOutsideSurface);

        string render_outside_inside_text = "renderOutsideSurface";
        if(renderOutsideSurface == false)
        {
            render_outside_inside_text = "renderInsideSurface";
        }
        //
        string mesh_name = "" + meshName_prefix + "_" + longitudeSegments + "x" + latitudeSegments + "_" + render_outside_inside_text;
        mesh.name = mesh_name;

        // Ensure output folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Meshes"))
        {
            AssetDatabase.CreateFolder("Assets", "Meshes");
        }

        string assetPath = $"Assets/Meshes/{mesh_name}.asset";

        // Overwrite if exists
        AssetDatabase.DeleteAsset(assetPath);
        AssetDatabase.CreateAsset(mesh, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[UVSphereGenerator] Saved mesh to {assetPath} " +
                  $"({mesh.vertexCount} verts, {mesh.triangles.Length / 3} tris)");

        // Optionally assign to selected GameObject
        if (assignToSelected && Selection.activeGameObject != null)
        {
            MeshFilter mf = Selection.activeGameObject.GetComponent<MeshFilter>();
            if (mf != null)
            {
                Mesh loadedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
                Undo.RecordObject(mf, "Assign UV Sphere Mesh");
                mf.sharedMesh = loadedMesh;
                Debug.Log($"[UVSphereGenerator] Assigned mesh to {Selection.activeGameObject.name}");
            }
            else
            {
                Debug.LogWarning("[UVSphereGenerator] Selected GameObject has no MeshFilter — mesh saved but not assigned.");
            }
        }
    }

    void OnWizardUpdate()
    {
        helpString = $"Generates a UV sphere with {longitudeSegments} longitude x {latitudeSegments} latitude segments.\n" +
                     $"Estimated verts: {(longitudeSegments + 1) * (latitudeSegments + 1)}  " +
                     $"Tris: {longitudeSegments * latitudeSegments * 2}";

        errorString = "";
        isValid = true;

        if (longitudeSegments < 3)  { errorString = "Longitude segments must be at least 3."; isValid = false; }
        if (latitudeSegments < 2)   { errorString = "Latitude segments must be at least 2.";  isValid = false; }
        if (radius <= 0f)           { errorString = "Radius must be greater than 0.";          isValid = false; }
        if (string.IsNullOrWhiteSpace(meshName_prefix)) { errorString = "Mesh name cannot be empty."; isValid = false; }
    }

    static Mesh GenerateUVSphere(int lonSegs, int latSegs, float radius, bool normalsOnOutsideSurface)
    {
        // Vertex count: (lonSegs+1) * (latSegs+1)
        // Duplicate vertices at seam (lon=0 and lon=2pi) so UVs are correct

        //normals[idx] = insideSurface ? -normal : normal;

        int vertCount = (lonSegs + 1) * (latSegs + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector3[] normals  = new Vector3[vertCount];
        Vector2[] uvs      = new Vector2[vertCount];

        for (int lat = 0; lat <= latSegs; lat++)
        {
            float v       = (float)lat / latSegs;                  // 0 (south pole) .. 1 (north pole)
            float phi     = Mathf.PI * v;                          // 0 .. PI  (top to bottom)

            for (int lon = 0; lon <= lonSegs; lon++)
            {
                float u       = (float)lon / lonSegs;              // 0 .. 1
                float theta   = 2f * Mathf.PI * u;                 // 0 .. 2PI

                float sinPhi  = Mathf.Sin(phi);
                float cosPhi  = Mathf.Cos(phi);
                float sinTheta = Mathf.Sin(theta);
                float cosTheta = Mathf.Cos(theta);

                // Standard spherical coordinates: Y up
                Vector3 normal = new Vector3(sinPhi * cosTheta, cosPhi, sinPhi * sinTheta);

                int idx = lat * (lonSegs + 1) + lon;
                vertices[idx] = normal * radius;
                //normals[idx]  = normal;
                normals[idx] = normalsOnOutsideSurface ? -normal : normal;
                uvs[idx]      = new Vector2(u, 1f - v);            // flip V so north pole = top of texture
            }
        }

        // Triangles
        int triCount = lonSegs * latSegs * 2;
        int[] tris = new int[triCount * 3];
        int t = 0;

        for (int lat = 0; lat < latSegs; lat++)
        {
            for (int lon = 0; lon < lonSegs; lon++)
            {
                int bl = lat       * (lonSegs + 1) + lon;      // bottom-left
                int br = lat       * (lonSegs + 1) + lon + 1;  // bottom-right
                int tl = (lat + 1) * (lonSegs + 1) + lon;      // top-left
                int tr = (lat + 1) * (lonSegs + 1) + lon + 1;  // top-right

/*
                // Triangle 1
                tris[t++] = bl;
                tris[t++] = tl;
                tris[t++] = br;

                // Triangle 2
                tris[t++] = br;
                tris[t++] = tl;
                tris[t++] = tr;
                */

                if (normalsOnOutsideSurface)
                {
                    // Triangle 1
                    tris[t++] = bl;
                    tris[t++] = br;
                    tris[t++] = tl;

                    // Triangle 2
                    tris[t++] = br;
                    tris[t++] = tr;
                    tris[t++] = tl;
                }
                else
                {
                    // Triangle 1
                    tris[t++] = bl;
                    tris[t++] = tl;
                    tris[t++] = br;

                    // Triangle 2
                    tris[t++] = br;
                    tris[t++] = tl;
                    tris[t++] = tr;
                }

            }
        }

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // supports > 65k verts
        mesh.vertices  = vertices;
        mesh.normals   = normals;
        mesh.uv        = uvs;
        mesh.triangles = tris;
        mesh.RecalculateBounds();

        return mesh;
    }

}
