using UnityEngine;

public class NpcHitState : NpcBaseState
{
    private const float StopThreshold = 0.05f;
    private bool _isEndHit;

    public NpcHitState(NpcStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        npc.Movement.PauseNavMesh();
        _isEndHit = false;


        animator.SetBool(IsAttack, false);
        animator.SetBool(IsMove, false);
        animator.SetBool(IsHit, true);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnUpdate()
    {
        npc.HitReaction.Tick();

        if (!npc.HitReaction.IsActive && !_isEndHit)
        {
            _isEndHit = true;
            npc.EndHit();
            return;
        }

        if (!npc.HitReaction.IsNearlyStopped(StopThreshold) || _isEndHit) return;
        _isEndHit = true;
        npc.EndHit();
    }

    public override void OnExit()
    {
        npc.Movement.ResumeNavMesh();
        animator.SetBool(IsHit, false);
    }
}
