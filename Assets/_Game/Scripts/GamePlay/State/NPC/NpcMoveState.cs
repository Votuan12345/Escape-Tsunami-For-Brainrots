using UnityEngine;

public class NpcMoveState : NpcBaseState
{
    public NpcMoveState(NpcStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        animator.SetBool(IsMove, true);

        if (npc.MoveTarget.HasValue)
        {
            npc.MoveTo(npc.MoveTarget.Value);
        }
    }

    public override void OnUpdate()
    {
        if (npc.Blackboard.CombatTarget != null && npc.Brain.CurrentGoal == NpcGoal.Wander)
        {
            sm.ChangeState(sm.ChaseCombatState);
            return;
        }

        if (!npc.MoveTarget.HasValue)
        {
            sm.ChangeState(sm.IdleState);
            return;
        }

        if (npc.HasReachedTarget())
        {
            sm.ChangeState(sm.IdleState);
            return;
        }

        if (npc.Movement.Agent.isOnOffMeshLink)
        {
            npc.Movement.UpdateLinkData();
            sm.ChangeState(sm.OffMeshTraversalState);
            return;
        }
    }

    public override void OnExit()
    {
        animator.SetBool(IsMove, false);
        npc.StopMove();
    }
}
