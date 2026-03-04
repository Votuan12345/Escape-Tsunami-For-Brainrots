using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Test highlight effect nhẹ cho brainrot
/// Dùng MaterialPropertyBlock - không tạo material instance mới
/// </summary>
public class BrainrotHighlightTester : MonoBehaviour
{
    [Title("Target")]
    [SerializeField] private List<SkinnedMeshRenderer> targets = new();

    [Title("Highlight Settings")]
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField, Range(0f, 5f)] private float emissionIntensity = 2f;
    [SerializeField, Range(0f, 2f)] private float pulseSpeed = 1f;
    [SerializeField] private bool usePulse = true;

    [Title("Runtime Info")]
    [ShowInInspector, ReadOnly] private bool isHighlighting;
    [ShowInInspector, ReadOnly] private int materialPropertyBlockCount;

    private MaterialPropertyBlock mpb;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private float pulseTimer;

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (!isHighlighting || !usePulse) return;

        pulseTimer += Time.deltaTime * pulseSpeed;
        float pulse = (Mathf.Sin(pulseTimer * Mathf.PI * 2f) + 1f) / 2f; // 0 -> 1 -> 0
        float intensity = Mathf.Lerp(0.5f, emissionIntensity, pulse);

        ApplyEmission(intensity);
    }

    // =============================================
    // ODIN BUTTONS - Test runtime
    // =============================================

    [Title("Controls")]
    [Button("▶ Highlight ON", ButtonSizes.Large), GUIColor(0.3f, 1f, 0.3f)]
    public void HighlightOn()
    {
        isHighlighting = true;
        pulseTimer = 0f;

        if (!usePulse)
            ApplyEmission(emissionIntensity);
    }

    [Button("■ Highlight OFF", ButtonSizes.Large), GUIColor(1f, 0.3f, 0.3f)]
    public void HighlightOff()
    {
        isHighlighting = false;
        ClearEmission();
    }

    [Button("Auto Find Renderers")]
    public void AutoFindRenderers()
    {
        targets.Clear();
        targets.AddRange(GetComponentsInChildren<SkinnedMeshRenderer>(true));
        Debug.Log($"[HighlightTester] Found {targets.Count} SkinnedMeshRenderer");
    }

    // =============================================
    // ODIN BUTTONS - Benchmark
    // =============================================

    [Title("Benchmark")]
    [Button("🔥 Stress Test: Toggle 100 lần"), GUIColor(1f, 0.7f, 0f)]
    public void StressTest()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < 100; i++)
        {
            ApplyEmission(emissionIntensity);
            ClearEmission();
        }

        sw.Stop();
        Debug.Log($"[HighlightTester] 100 toggles = {sw.ElapsedMilliseconds}ms | {sw.ElapsedTicks} ticks");
    }

    [Button("📊 Log MaterialPropertyBlock Count")]
    public void LogMPBCount()
    {
        materialPropertyBlockCount = targets.Count;
        Debug.Log($"[HighlightTester] {targets.Count} renderers dùng chung 1 MPB → 0 material instance mới");
    }

    // =============================================
    // CORE
    // =============================================

    private void ApplyEmission(float intensity)
    {
        if (targets == null || targets.Count == 0) return;

        Color emission = highlightColor * intensity;

        foreach (var renderer in targets)
        {
            if (renderer == null) continue;

            renderer.GetPropertyBlock(mpb);
            mpb.SetColor(EmissionColorId, emission);
            renderer.SetPropertyBlock(mpb);
        }
    }

    private void ClearEmission()
    {
        if (targets == null || targets.Count == 0) return;

        foreach (var renderer in targets)
        {
            if (renderer == null) continue;

            renderer.GetPropertyBlock(mpb);
            mpb.SetColor(EmissionColorId, Color.black);
            renderer.SetPropertyBlock(mpb);
        }
    }

    // =============================================
    // EDITOR ONLY
    // =============================================

#if UNITY_EDITOR
    [Title("Editor Preview")]
    [Button("Preview Highlight (Editor)")]
    private void PreviewInEditor()
    {
        if (mpb == null) mpb = new MaterialPropertyBlock();
        ApplyEmission(emissionIntensity);
        Debug.Log("[HighlightTester] Preview applied - nhớ bấm OFF sau khi xem");
    }

    [Button("Clear Preview (Editor)")]
    private void ClearPreviewInEditor()
    {
        if (mpb == null) mpb = new MaterialPropertyBlock();
        ClearEmission();
    }
#endif
}
