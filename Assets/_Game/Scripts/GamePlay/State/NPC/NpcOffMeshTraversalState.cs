using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;

public class NpcOffMeshTraversalState : NpcBaseState
{
    private NavMeshAgent agent;

    private CancellationTokenSource cts;

    // ===== CONFIG =====
    private const float jumpHeight = 2f;
    private const float traverseDuration = 1f;
    private const float dropGravity = 12f;

    public NpcOffMeshTraversalState(NpcStateMachine sm, NavMeshAgent agent) : base(sm)
    {
        this.agent = agent;
    }

    public override void OnEnter()
    {
        cts = new CancellationTokenSource();

        agent.updatePosition = false;
        agent.updateRotation = false;

        Traverse(npc.Movement.LinkData).Forget();
    }

    public override void OnExit()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;

        agent.updatePosition = true;
        agent.updateRotation = true;

        animator.SetBool(IsJump, false);
    }

    // ===================================================
    // ================= CORE LOGIC ======================
    // ===================================================

    private async UniTask Traverse(OffMeshLinkData link)
    {
        Vector3 start = npc.transform.position;
        Vector3 end = link.endPos;

        float heightDelta = end.y - start.y;

        try
        {
            if (heightDelta > 0.5f)
            {
                await JumpUp(start, end);
            }
            else if (heightDelta < -0.5f)
            {
                await DropDown(start, end);
            }
            else
            {
                await JumpAcross(start, end);
            }

            agent.CompleteOffMeshLink();
            agent.nextPosition = end;
            //agent.Warp(end);

            sm.ChangeState(sm.MoveState);
        }
        catch (OperationCanceledException)
        {
            // interrupted (hit / knockback)
        }
    }

    // ===================================================
    // ================= MOVE TYPES ======================
    // ===================================================

    private async UniTask JumpAcross(Vector3 start, Vector3 end)
    {
        animator.SetBool(IsJump, true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / traverseDuration;

            float easedT = Mathf.SmoothStep(0f, 1f, t);
            Vector3 pos = Vector3.Lerp(start, end, easedT);

            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;

            npc.transform.position = pos;

            await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);
        }
    }

    private async UniTask JumpUp(Vector3 start, Vector3 end)
    {
        animator.SetBool(IsJump, true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / traverseDuration;

            float easedT = Mathf.SmoothStep(0f, 1f, t);
            Vector3 pos = Vector3.Lerp(start, end, easedT);
            
            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight * 1.2f;

            npc.transform.position = pos;

            await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);
        }
    }

    private async UniTask DropDown(Vector3 start, Vector3 end)
    {
        animator.SetBool(IsJump, true);

        Vector3 velocity = Vector3.zero;
        Vector3 current = start;

        while (current.y > end.y)
        {
            velocity.y -= dropGravity * Time.deltaTime;
            current += velocity * Time.deltaTime;

            current.x = Mathf.Lerp(current.x, end.x, 10f * Time.deltaTime);
            current.z = Mathf.Lerp(current.z, end.z, 10f * Time.deltaTime);

            npc.transform.position = current;

            await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);
        }

        npc.transform.position = end;
    }
}
