using UnityEngine;

public class PlayerAttackController : CharacterAttackController
{
    private PlayerAttackExecutor playerAttack;
    public IConeAttackSource CurrentConeSource => playerAttack?.CurrentSource;

    public override void Init(IHouseOwnerActor actor, Transform actorTransform)
    {
        base.Init(actor, actorTransform);
        playerAttack = new PlayerAttackExecutor(actorTransform);
    }

    public void SetPlayerWeapon(PlayerWeaponAttackConfig config)
    {
        playerAttack.SetAttackSource(new PlayerAttackSource(actorTransform, config));
    }

    public void ClearWeapon()
    {
        playerAttack.SetAttackSource(null);
    }

    public override void Anim_OnAttack()
    {
        playerAttack.PerformAttack(CreateHitInfo());
    }
}
