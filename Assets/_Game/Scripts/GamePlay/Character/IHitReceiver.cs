using UnityEngine;

public interface IHitReceiver
{
    Transform MyHouse { get;}
    void ApplyHit(HitInfo hit);
}
public struct HitInfo
{
    public Vector3 AttackDirection;
    public float HorizontalForce;
    public float VerticalForce;
    public ICharacterActor Attacker;

    public HitInfo(Vector3 AttackDirection, float HorizontalForce, float VerticalForce, ICharacterActor Attacker)
    {
        this.AttackDirection = AttackDirection;
        this.HorizontalForce = HorizontalForce;
        this.VerticalForce = VerticalForce;
        this.Attacker = Attacker;
    }
}
