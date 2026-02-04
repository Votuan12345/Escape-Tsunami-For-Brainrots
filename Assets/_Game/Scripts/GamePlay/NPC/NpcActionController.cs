using UnityEngine;

public class NpcActionController : CharacterActionController
{
    public readonly NpcHoldBrainrotAction holdBrainrotAction;
    public readonly NpcDropBrainrotAction dropBrainrotAction;

    private readonly NpcController npc;

    public NpcActionController(NpcController npc, Animator animator)
        : base(npc)
    {
        this.npc = npc;

        holdBrainrotAction = new NpcHoldBrainrotAction(npc, this, animator);
        dropBrainrotAction = new NpcDropBrainrotAction(npc, this, animator);
    }

    public void HandleIntent(CharacterIntentData intent)
    {
        switch (intent.Intent)
        {
            case CharacterIntent.Hold:
                TryStart(holdBrainrotAction);
                break;

            case CharacterIntent.Drop:
                EndCurrent();
                TryStart(dropBrainrotAction);
                break;
        }
    }
}
