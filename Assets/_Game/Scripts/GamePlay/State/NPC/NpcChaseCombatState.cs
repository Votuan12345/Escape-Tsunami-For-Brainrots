using UnityEngine;

public class NpcChaseCombatState : NpcChaseBaseState
{
    public NpcChaseCombatState(NpcStateMachine sm) : base(sm) { }

    protected override Transform GetTargetTransform()
        => npc.Blackboard.CombatTarget?.transform;

    protected override bool CanChase()
        => npc.Blackboard.CombatTarget != null;

    protected override bool CanAttack()
        => CanEnterAttackState();
}
