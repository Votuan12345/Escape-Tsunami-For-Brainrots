using UnityEngine;

public class NpcDropBrainrotAction : NpcAction
{
    public NpcDropBrainrotAction(
        NpcController npc,
        CharacterActionController actionController,
        Animator animator)
        : base(npc, actionController, animator)
    {
    }

    public override void OnEnter()
    {
        npc.AbortCurrentGoal();

        npc.Events.OnDropBrainron?.Invoke();

        npc.ActionController.EndCurrent();
    }
}
