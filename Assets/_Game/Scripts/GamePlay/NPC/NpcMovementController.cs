using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NavMeshAgent))]
public class NpcMovementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Config Areas")] 
    [ShowInInspector, ReadOnly] private int Walkable;
    [ShowInInspector, ReadOnly] private int JumpArea;
    [ShowInInspector, ReadOnly] private int DropArea;
    [ShowInInspector, ReadOnly] private int JumpUpArea;
    
    private float reachDistance;
    private float rotateSpeed;
    private bool canChangeAreaMask;
    private CancellationTokenSource cts;
    
    public OffMeshLinkData LinkData {  get; private set; }
    public NavMeshAgent Agent => agent;

    private void Reset()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Awake()
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = true;

        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        
        Walkable = NavMesh.GetAreaFromName("Walkable");
        JumpArea = NavMesh.GetAreaFromName("JumpArea");
        DropArea = NavMesh.GetAreaFromName("DropArea");
        JumpUpArea = NavMesh.GetAreaFromName("JumpUpArea");

        cts = new CancellationTokenSource();
    }

    public void Init(float baseSpeed, float reachDistance, float rotateSpeed)
    {
        this.reachDistance = reachDistance;
        this.rotateSpeed = rotateSpeed;

        if (!agent) return;

        agent.speed = baseSpeed;
        agent.stoppingDistance = reachDistance;
        agent.autoTraverseOffMeshLink = false;
        canChangeAreaMask = true;
    }

    private void Update()
    {
        UpdateRotation();
    }

    // ===============================
    // PUBLIC API (FSM call)
    // ===============================

    public void MoveTo(Vector3 target)
    {
        if (!agent.enabled)
            return;
        
        // random jump strategy
        if (canChangeAreaMask)
        {
            //var strategy = RandomStrategy();
            //ApplyJumpStrategy(strategy);
        }
        
        agent.isStopped = false;
        agent.SetDestination(target);
    }

    public void Stop()
    {
        if (!agent.enabled)
            return;

        if (agent.isStopped)
            return;

        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    public bool HasReached()
    {
        if (!agent.enabled)
            return true;

        if (!agent.hasPath || agent.pathPending)
            return false;

        return agent.remainingDistance <= reachDistance;
    }

    public void PauseNavMesh()
    {
        agent.isStopped = true;
        agent.updatePosition = false;
        agent.updateRotation = false;
    }

    public void ResumeNavMesh()
    {
        agent.Warp(transform.position);
        agent.updatePosition = true;
        agent.updateRotation = false;
        agent.isStopped = false;
    }

    public bool IsMoving => agent.hasPath && !agent.isStopped;

    // ===============================
    // INTERNAL
    // ===============================

    private void UpdateRotation()
    {
        if (agent.velocity.sqrMagnitude < 0.01f)
            return;

        Vector3 dir = agent.velocity.normalized;
        Quaternion targetRot = Quaternion.LookRotation(dir);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotateSpeed * Time.deltaTime
        );
    }

    public void SetMoveSpeed(float speed)
    {
        agent.speed = speed;
    }

    public void UpdateLinkData()
    {
        this.LinkData = agent.currentOffMeshLinkData;
    }
    
    private NpcJumpStrategy RandomStrategy()
    {
        return Random.value < 0.5f
            ? NpcJumpStrategy.JumpAcross
            : NpcJumpStrategy.DropThenClimb;
    }

    private void ApplyJumpStrategy(
        NpcJumpStrategy strategy)
    {
        if(!canChangeAreaMask) return;
        canChangeAreaMask = false;
        
        int mask = 0;
        
        mask |= 1 << Walkable;

        switch (strategy)
        {
            case NpcJumpStrategy.JumpAcross:
                mask |= 1 << JumpArea;
                break;

            case NpcJumpStrategy.DropThenClimb:
                mask |= 1 << DropArea;
                mask |= 1 << JumpUpArea;
                break;
        }

        agent.areaMask = mask;
        DelayNextAreaMaskChange().Forget();
    }
    
    private async UniTask DelayNextAreaMaskChange()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(10f), false, PlayerLoopTiming.Update, cts.Token);
        canChangeAreaMask = true;
    }

    private void OnDestroy()
    {
        cts?.Cancel();
        cts?.Dispose();
    }
}

public enum NpcJumpStrategy
{
    JumpAcross,
    DropThenClimb
}

