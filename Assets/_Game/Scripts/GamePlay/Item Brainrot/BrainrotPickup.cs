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

    public void AttachTo(Transform attachPoint)
    {
        EnableCollider(false);
        brainrot.transform.SetParent(attachPoint);
        brainrot.transform.localPosition = Vector3.zero;
        brainrot.transform.localRotation = Quaternion.identity;
    }

    public void Detach(ICharacterActor actor)
    {
        brainrot.transform.SetParent(barinrotOriginParent);
        
        Vector3 pos = brainrot.transform.position;
        
        float posY = actor.Transform.position.y;
        if(posY > barinrotOriginParent.position.y) posY = barinrotOriginParent.position.y;
        
        brainrot.transform.position = new Vector3(pos.x, posY, pos.z);

        EnableCollider(true);
    }

    public void EnableCollider(bool isEnable)
    {
        brainrot.Collider.enabled = isEnable;
    }
}
