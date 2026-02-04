using HighlightPlus;
using Sirenix.OdinInspector;
using UnityEngine;

public class BrainrotPickup : MonoBehaviour
{
    [Header("Noise")]
    [ShowInInspector, ReadOnly] private float wakeRadius;

    private Transform barinrotOriginParent;
    private HighlightEffect effect;
    private BrainrotController brainrot;

    private void Awake()
    {
        effect = GetComponent<HighlightEffect>();
    }

    public void Init(BrainrotController brainrot)
    {
        this.brainrot = brainrot;
        barinrotOriginParent = brainrot.transform.parent;

        wakeRadius = brainrot.BrainrotDataSO.NoiseRadius;
    }

    public void ResetPickup(bool isEnableCollider)
    {
        effect.highlighted = false;
        brainrot.Collider.enabled = isEnableCollider;
    }

    public void ShowEffect(bool show)
    {
        if (effect.highlighted != show)
        {
            effect.highlighted = show;
        }
    }

    public void AttachTo(Transform attachPoint, bool isPlayer, bool isNoise = true)
    {
        if(isNoise) EmitPickNoise(isPlayer);

        EnableCollider(false);
        brainrot.transform.SetParent(attachPoint);
        brainrot.transform.localPosition = Vector3.zero;
        brainrot.transform.localRotation = Quaternion.identity;
    }

    public void Detach()
    {
        brainrot.transform.SetParent(barinrotOriginParent);
        brainrot.transform.localPosition = new Vector3(
            brainrot.transform.localPosition.x,
            0f,
            brainrot.transform.localPosition.z
        );
        
        var pos = brainrot.transform.position;
        pos.y = barinrotOriginParent.position.y;
        brainrot.transform.position = pos;

        EnableCollider(true);
    }

    private void EmitPickNoise(bool isPlayer)
    {
        BrainrotNoiseSystem.Emit(new BrainrotPickNoise(isPlayer, transform.position, wakeRadius, brainrot));
    }

    public void EnableCollider(bool isEnable)
    {
        brainrot.Collider.enabled = isEnable;
    }
}
