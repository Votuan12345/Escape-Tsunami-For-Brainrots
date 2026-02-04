using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using System;
using UnityEngine;
using UnityEngine.AI;

public class BossController : MonoBehaviour
{
    [Header("Refs")]
    public NavMeshAgent Agent;
    public Animator Animator;
    public ParticleSystem VFXSleep;
    public ParticleSystem VFXWarning;
    public AttackTrigger AttackTrigger;
    public GameObject Weapon;

    [Header("Patrol")]
    public Transform[] PatrolPoints;

    [Header("Runtime")]
    public Transform CurrentTarget; // player

    [Header("Move")]
    public float moveSpeed = 13f;

    [Header("Attack")]
    public float HorizontalForce = 400f;
    public float VerticalForce = 30f;
    public float AttackDelay = 1f;

    [Header("Sleep")]
    public float SleepDuration = 30f;

    public bool CanAttack { get; set; } = true;
    public BossStateMachine FSM { get; private set; }
    public float WidthCollider { get; private set; }
    public bool CanAggro => FSM.CurrentState != FSM.SleepState;

    public event Action<BossController> OnWakeUp;

    private void Awake()
    {
        FSM = new BossStateMachine(this, Animator);

        Agent.speed = moveSpeed;

        Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;

        WidthCollider = GetComponent<Collider>().bounds.size.x / 2f;
    }

    public void SetPatrolPoints(Transform[] patrolPoints)
    {
        this.PatrolPoints = patrolPoints;
        FSM.ChangeState(FSM.PatrolState);
    }

    private void Update()
    {
        FSM.OnUpdate();
    }

    public void SetTarget(Transform target)
    {
        CurrentTarget = target;
    }

    public void ClearTarget()
    {
        CurrentTarget = null;
    }

    public async UniTask StartAttackCooldown()
    {
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            CanAttack = false;
            await UniTask.Delay(TimeSpan.FromSeconds(AttackDelay), cancellationToken: token);
            CanAttack = true;
        }
        catch (OperationCanceledException) { }
    }

    public void WakeUp(Vector3 noisePos)
    {
        FSM.OnNoiseHeard(noisePos);
        OnWakeUp?.Invoke(this);
    }

    [Button("GetState")]
    public void GetState()
    {
        Debug.Log(FSM.CurrentState.ToString());
    }
}
