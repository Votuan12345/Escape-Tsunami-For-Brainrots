public class NpcIdleState : NpcBaseState
{
    public NpcIdleState(NpcStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        animator.SetBool(IsMove, false);
        animator.SetBool(IsHit, false);
    }

    public override void OnUpdate()
    {
        if (npc.Blackboard.CombatTarget != null && npc.Brain.CurrentGoal == NpcGoal.Wander)
        {
            sm.ChangeState(sm.ChaseCombatState);
            return;
        }

        if (npc.MoveTarget.HasValue)
        {
            sm.ChangeState(sm.MoveState);
            return;
        }
    }
}
