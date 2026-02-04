using Game.Player;
using UnityEngine;

public class PlayerActionController : CharacterActionController
{
    public readonly PlayerAttackAction attackAction;
    public readonly PlayerHoldBrainrotAction holdBrainrotAction;
    public readonly PlayerDropBrainrotAction dropBrainrotAction;

    private PlayerController player;

    public PlayerActionController(PlayerController player, Animator animator)
        : base(player)
    {
        this.player = player;

        attackAction = new PlayerAttackAction(player, this, animator);
        holdBrainrotAction = new PlayerHoldBrainrotAction(player, this, animator);
        dropBrainrotAction = new PlayerDropBrainrotAction(player, this, animator);
    }

    public void HandleIntent(CharacterIntentData intent)
    {
        switch (intent.Intent)
        {
            case CharacterIntent.Attack:
                TryStart(attackAction);
                break;

            case CharacterIntent.Hold:
                TryStart(holdBrainrotAction);
                break;

            case CharacterIntent.Drop:
                EndCurrent();
                TryStart(dropBrainrotAction);
                break;

            case CharacterIntent.Sell:
                player.TrySell();
                break;
        }
    }
}
