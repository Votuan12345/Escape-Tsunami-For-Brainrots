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

    public float Range => data.range;
    public float Angle => data.angle;
    public LayerMask TargetMask => data.targetMask;

    public Vector3 GetAttackOrigin()
    {
        return owner.position + Vector3.up;
    }

    public Vector3 GetAttackForward()
    {
        return owner.forward;
    }
}
