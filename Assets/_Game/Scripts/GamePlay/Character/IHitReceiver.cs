using UnityEngine;

public interface IHitReceiver
{
    Transform MyHouse { get;}
    void ApplyHit(HitInfo hit);
    bool IsTsunamiHit { get; set; }
}
public struct HitInfo
{
    public Vector3 AttackDirection;
    public float HorizontalForce;
    public float VerticalForce;
    public ICharacterActor Attacker;
    public bool IsTsunamicHit;
    
    public HitInfo(Vector3 AttackDirection, float HorizontalForce, float VerticalForce, ICharacterActor Attacker, bool IsTsunamicHit = false)
    {
        this.AttackDirection = AttackDirection;
        this.HorizontalForce = HorizontalForce;
        this.VerticalForce = VerticalForce;
        this.Attacker = Attacker;
        this.IsTsunamicHit = IsTsunamicHit;
    }
}
