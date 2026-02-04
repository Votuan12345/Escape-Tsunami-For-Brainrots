using UnityEngine;

public class NpcHoldBrainrotAction : NpcAction
{
    public NpcHoldBrainrotAction(
        NpcController npc,
        CharacterActionController actionController,
        Animator animator)
        : base(npc, actionController, animator)
    {
    }

    public override bool CanInterrupt => false;

    public override void OnEnter()
    {
        var brainrot = npc.Blackboard.TargetOutsideBrainrot;

        if (brainrot == null)
        {
            npc.AbortCurrentGoal();
            npc.ActionController.EndCurrent();
            return;
        }

        if (!brainrot.CanPick())
        {
            npc.AbortCurrentGoal();
            npc.ActionController.EndCurrent();
            return;
        }

        npc.Events.OnHoldBrainron?.Invoke(brainrot);

        animator.SetBool(IsHold, true);
    }

    public override void OnExit()
    {
        animator.SetBool(IsHold, false);
    }
}
