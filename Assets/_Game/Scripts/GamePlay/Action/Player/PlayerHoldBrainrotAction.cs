using Game.Player;
using UnityEngine;

public class PlayerHoldBrainrotAction : PlayerAction
{
    public PlayerHoldBrainrotAction(PlayerController player, PlayerActionController actionController, Animator animator) : base(player, actionController, animator)
    {
    }

    public override bool CanInterrupt => false;

    public override void OnEnter()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);

        animator.SetBool(IsHold, true);

        player.Events.OnHoldBrainron?.Invoke(player.InteractDetector.CurrentTarget);
    }

    public override void OnExit()
    {
        animator.SetBool(IsHold, false);
    }
}
