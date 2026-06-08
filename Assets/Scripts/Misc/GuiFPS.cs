using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
    float deltaTime = 0f;

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        float fps = 1.0f / deltaTime;
        float fps_val = Mathf.Ceil(fps);
        //GUI.Label(new Rect(10,10,200,20), "FPS: " + Mathf.Ceil(fps));
        GuiLabelsController.SetValue("FPS: ", fps_val);
    }

    
}