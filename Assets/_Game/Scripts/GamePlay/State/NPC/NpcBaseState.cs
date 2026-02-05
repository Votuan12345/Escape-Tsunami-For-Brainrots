using UnityEngine;

public abstract class NpcBaseState : IState
{
    protected NpcStateMachine sm;
    protected NpcController npc;
    protected Animator animator;

    protected static readonly int IsMove = Animator.StringToHash("IsMove");
    protected static readonly int IsHit = Animator.StringToHash("IsHit");
    protected static readonly int IsAttack = Animator.StringToHash("IsAttack");
    protected static readonly int IsJump = Animator.StringToHash("IsJump");

    protected NpcBaseState(NpcStateMachine sm)
    {
        this.sm = sm;
        npc = sm.npc;
        animator = sm.animator;
    }

    protected bool CanEnterAttackState()
    {
        if (npc.FSM.CurrentState is NpcHitState)
            return false;

        if (npc.CarryController.HasBrainrot)
            return false;

        if (npc.ActionController.CurrentAction != null)
            return false;

        if (!npc.AttackTrigger.HasTargets)
            return false;

        if (!npc.CanAttack)
            return false;

        return true;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnView() { }
}
