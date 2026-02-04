using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CircleFillController : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)]
    private float fillAmount = 1f;

    private Renderer _renderer;
    private MaterialPropertyBlock _mpb;

    private static readonly int FillAmountID = Shader.PropertyToID("_FillAmount");
    private static readonly int FillOriginID = Shader.PropertyToID("_FillOrigin");
    private static readonly int ClockwiseID = Shader.PropertyToID("_Clockwise");
    private static readonly int ColorID = Shader.PropertyToID("_Color");

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _mpb = new MaterialPropertyBlock();

        ApplyFill();
    }

    /* =========================
     * Core
     * ========================= */

    public void SetFill(float value)
    {
        fillAmount = Mathf.Clamp01(value);
        ApplyFill();
    }

    public float GetFill() => fillAmount;

    private void ApplyFill()
    {
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetFloat(FillAmountID, fillAmount);
        _renderer.SetPropertyBlock(_mpb);
    }

    /* =========================
     * Optional helpers
     * ========================= */

    public void SetFillOrigin(int origin)
    {
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetInt(FillOriginID, origin);
        _renderer.SetPropertyBlock(_mpb);
    }

    public void SetClockwise(bool clockwise)
    {
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetFloat(ClockwiseID, clockwise ? 1f : 0f);
        _renderer.SetPropertyBlock(_mpb);
    }

    public void SetColor(Color color)
    {
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(ColorID, color);
        _renderer.SetPropertyBlock(_mpb);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying && _renderer != null)
            ApplyFill();
    }
#endif
}
