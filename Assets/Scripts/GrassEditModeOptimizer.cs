using UnityEngine;

[ExecuteAlways]
public class GrassEditModeOptimizer : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material playModeGrassMaterial;
    [SerializeField] private Material editModeSimpleMaterial; // Plain/unlit or lightweight mat

    private void OnEnable()
    {
        ApplyMaterial();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying)
        {
            ApplyMaterial();
        }
    }
#endif

    private void ApplyMaterial()
    {
        if (targetRenderer == null) return;

#if UNITY_EDITOR
        Material desired = Application.isPlaying ? playModeGrassMaterial : editModeSimpleMaterial;
#else
        Material desired = playModeGrassMaterial;
#endif

        if (desired != null && targetRenderer.sharedMaterial != desired)
        {
            targetRenderer.sharedMaterial = desired;
        }
    }
}