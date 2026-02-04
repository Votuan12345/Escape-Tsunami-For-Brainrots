using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnBrainrotToMapAction : NpcAction
{
    public ReturnBrainrotToMapAction(NpcController npc, CharacterActionController actionController, Animator animator) : base(npc, actionController, animator)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();

        if (!npc.CarryController.HasBrainrot)
        {
            npc.ActionController.EndCurrent();
            npc.AbortCurrentGoal();
            return;
        }

        npc.CarryController.ReturnToMap(npc.Blackboard.TargetDumpPoint);
        npc.ActionController.EndCurrent();
        npc.AbortCurrentGoal();
    }
}
