using UnityEngine;

public class PlayerAttackSource : IConeAttackSource
{
    private readonly Transform owner;
    private readonly PlayerWeaponAttackConfig data;

    public PlayerAttackSource(Transform owner, PlayerWeaponAttackConfig data)
    {
        this.owner = owner;
        this.data = data;
    }

    public float Range => data?.range ?? 0f;
    public float Angle => data?.angle ?? 0f;
    public LayerMask TargetMask => data?.targetMask ?? 1 << 0;

    public Vector3 GetAttackOrigin()
    {
        return owner.position + Vector3.up;
    }

    public Vector3 GetAttackForward()
    {
        return owner.forward;
    }
}
