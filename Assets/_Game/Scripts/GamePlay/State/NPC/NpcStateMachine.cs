using UnityEngine;

public class NpcStateMachine : StateMachine
{
    public readonly NpcIdleState IdleState;
    public readonly NpcMoveState MoveState;
    public readonly NpcHitState HitState;
    public readonly NpcAttackState AttackState;
    public readonly NpcChaseThiefState ChaseThiefState;
    public readonly NpcChaseCombatState ChaseCombatState;
    public readonly NpcOffMeshTraversalState OffMeshTraversalState;

    public readonly NpcController npc;
    public readonly Animator animator;

    public NpcStateMachine(NpcController npc, Animator animator)
    {
        this.npc = npc;
        this.animator = animator;

        IdleState = new NpcIdleState(this);
        MoveState = new NpcMoveState(this);
        HitState = new NpcHitState(this);
        AttackState = new NpcAttackState(this);
        ChaseThiefState = new NpcChaseThiefState(this);
        ChaseCombatState = new NpcChaseCombatState(this);
        OffMeshTraversalState = new NpcOffMeshTraversalState(this, npc.Movement.Agent);
    }
}
