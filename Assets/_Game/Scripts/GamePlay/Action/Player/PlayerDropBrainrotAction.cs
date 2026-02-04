using Game.Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDropBrainrotAction : PlayerAction
{
    public PlayerDropBrainrotAction(PlayerController player, PlayerActionController actionController, Animator animator) : base(player, actionController, animator)
    {
    }

    public override bool CanInterrupt => true;

    public override void OnEnter()
    {
        base.OnEnter();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);

        player.Events.OnDropBrainron?.Invoke();

        player.ActionController.EndCurrent();
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
