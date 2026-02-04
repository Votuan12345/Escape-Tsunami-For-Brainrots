using UnityEngine;

public abstract class NpcAction : CharacterAction
{
    protected NpcController npc;

    protected NpcAction(
        NpcController npc,
        CharacterActionController actionController,
        Animator animator)
        : base(npc, actionController, animator)
    {
        this.npc = npc;
    }
}
