using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class PixelStreaksController : MonoBehaviour
{
    [Header("Material Reference")]
    public Material material;

    [Header("Animation Speeds")]
    public float speed1 = 0.6f;
    public float speed2 = 1.0f;
    public float speed3 = 1.8f;

    [Header("Pixelation")]
    [Range(1, 128)] public int pixelSize = 8;

    [Header("Exposure")]
    [Range(0f, 5f)] public float exposure = 1.5f;

    private Renderer _renderer;

    private static readonly int PID_Speed1 = Shader.PropertyToID("_Speed1");
    private static readonly int PID_Speed2 = Shader.PropertyToID("_Speed2");
    private static readonly int PID_Speed3 = Shader.PropertyToID("_Speed3");

    private static readonly int PID_Offset1 = Shader.PropertyToID("_Offset1");
    private static readonly int PID_Offset2 = Shader.PropertyToID("_Offset2");
    private static readonly int PID_Offset3 = Shader.PropertyToID("_Offset3");

    private static readonly int PID_PixelSize = Shader.PropertyToID("_PixelSize");
    private static readonly int PID_Exposure = Shader.PropertyToID("_Exposure");

    void OnEnable()
    {
        _renderer = GetComponent<Renderer>();
        if (material == null && _renderer != null)
        {
            material = _renderer.sharedMaterial;
        }
    }

    void Update()
    {
        if (material == null) return;

        material.SetFloat(PID_Speed1, speed1);
        material.SetFloat(PID_Speed2, speed2);
        material.SetFloat(PID_Speed3, speed3);

        // Offsets can be externally animated; here we just wrap them to keep values small
        float t = Application.isPlaying ? Time.time : (float)UnityEditor.EditorApplication.timeSinceStartup;
        material.SetFloat(PID_Offset1, Mathf.Repeat(t * speed1, 1000f));
        material.SetFloat(PID_Offset2, Mathf.Repeat(t * speed2, 1000f));
        material.SetFloat(PID_Offset3, Mathf.Repeat(t * speed3, 1000f));

        material.SetFloat(PID_PixelSize, Mathf.Max(1, pixelSize));
        material.SetFloat(PID_Exposure, exposure);
    }
}
