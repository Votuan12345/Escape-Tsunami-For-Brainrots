using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NpcMovementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Settings")]

    private float reachDistance;
    private float rotateSpeed;
    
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
    }

    public void Init(float baseSpeed, float reachDistance, float rotateSpeed)
    {
        this.reachDistance = reachDistance;
        this.rotateSpeed = rotateSpeed;

        if (!agent) return;

        agent.speed = baseSpeed;
        agent.stoppingDistance = reachDistance;
        agent.autoTraverseOffMeshLink = false;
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
}
