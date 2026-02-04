using UnityEngine;

public class NpcHitState : NpcBaseState
{
    private const float stopThreshold = 0.05f;
    private bool isEndHit;

    public NpcHitState(NpcStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        npc.Movement.PauseNavMesh();
        isEndHit = false;


        animator.SetBool(IsAttack, false);
        animator.SetBool(IsMove, false);
        animator.SetBool(IsHit, true);
    }

    public override void OnUpdate()
    {
        npc.HitReaction.Tick();

        if (!npc.HitReaction.IsActive && !isEndHit)
        {
            isEndHit = true;
            npc.EndHit();
            return;
        }

        if (npc.HitReaction.IsNearlyStopped(stopThreshold) && !isEndHit)
        {
            isEndHit = true;
            npc.EndHit();
        }
    }

    public override void OnExit()
    {
        npc.Movement.ResumeNavMesh();
        animator.SetBool(IsHit, false);
    }
}
