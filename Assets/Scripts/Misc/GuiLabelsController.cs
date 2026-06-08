using System.Collections.Generic;
using UnityEngine;

public class GuiLabelsController : MonoBehaviour
{
    public static GuiLabelsController Instance { get; private set; }

    private Dictionary<string, string> labels = new();

    [SerializeField] private int startX = 10;
    [SerializeField] private int startY = 10;
    [SerializeField] private int lineHeight = 20;
    [SerializeField] private int labelWidth = 500;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }


    /// <summary>
    /// Set or update a displayed value.
    /// </summary>
    public static void SetValue(string label, object value)
    {
        if (Instance == null)
        {
            Debug.LogWarning("GuiLabelsController instance not found.");
            return;
        }

        Instance.labels[label] = value?.ToString() ?? "null";
    }

    private void OnGUI()
    {
        int line = 0;

        foreach (var item in labels)
        {
            GUI.Label(
                new Rect(
                    startX,
                    startY + line * lineHeight,
                    labelWidth,
                    lineHeight),
                $"{item.Key}: {item.Value}");

            line++;
        }
    }
    
}
