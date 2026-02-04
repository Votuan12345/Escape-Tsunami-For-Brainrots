using UnityEngine;

public class NpcChaseThiefState : NpcChaseBaseState
{
    public NpcChaseThiefState(NpcStateMachine sm) : base(sm) { }

    protected override Transform GetTargetTransform()
        => npc.Blackboard.Thief?.Transform;

    protected override bool CanChase()
        => npc.Blackboard.Thief != null;

    protected override bool CanAttack()
        => CanEnterAttackState();
}
