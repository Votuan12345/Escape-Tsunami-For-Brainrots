using Game.Input;
using Game.Player;

public class PlayerIntentResolver : CharacterIntentResolver
{
    private readonly PlayerController player;
    private readonly PlayerInputHandler input;

    public PlayerIntentResolver(PlayerController player, PlayerInputHandler input)
        : base(player)
    {
        this.player = player;
        this.input = input;
    }

    public override CharacterIntentData Resolve()
    {
        if (player.PlayerFsm.CurrentState == player.PlayerFsm.HitState)
            return default;
        
        if(player.PlayerFsm.CurrentState == player.PlayerFsm.ClimbState)
            return default;
        
        if (input.Attack && player.CanAttack)
            return new CharacterIntentData { Intent = CharacterIntent.Attack };

        if (input.HoldBrainrot && player.CanHold())
            return new CharacterIntentData { Intent = CharacterIntent.Hold };

        if (input.DropBrainrot && player.CanDrop())
            return new CharacterIntentData { Intent = CharacterIntent.Drop };
        
        if (input.Sell && player.CanSell())
            return new CharacterIntentData { Intent = CharacterIntent.Sell };

        return default;
    }
}
