using UnityEngine;

public class NpcHitReaction : MonoBehaviour, IHitReceiver
{
    [SerializeField] private float damping = 10f;
    [SerializeField] private float stopThreshold = 0.05f;
    [SerializeField] private float maxHitSpeed = 6f;
    [SerializeField] private float speedMultiplier = 0.5f;

    private Rigidbody rb;
    private NpcController npc;
    private Vector3 velocity;
    private bool active;

    public bool IsActive => active;

    public Transform MyHouse => npc.House.transform;

    public void Init(NpcController npc, Rigidbody rb)
    {
        this.npc = npc;
        this.rb = rb;
    }

    public void ApplyHit(HitInfo hit)
    {
        if(npc.FSM.CurrentState == npc.FSM.HitState)
        {
            return;
        }
        
        if(hit.Attacker != null)
        {
            if (hit.Attacker.IsPlayer)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxHit);
            }
        }

        Vector3 dir = hit.AttackDirection;
        dir.y = 0f;
        dir.Normalize();

        //velocity = dir * hit.HorizontalForce;
        velocity = dir * hit.HorizontalForce * speedMultiplier;
        active = true;

        npc.Events.OnHitTaken?.Invoke(hit);
    }

    public void Tick()
    {
        if (!active) return;

        float adjustedDamping = damping * speedMultiplier;

        velocity = Vector3.Lerp(
            velocity,
            Vector3.zero,
            Time.deltaTime * adjustedDamping
        );

        Vector3 displacement = velocity * Time.deltaTime;

        rb.MovePosition(rb.position + displacement);

        if (velocity.sqrMagnitude <= stopThreshold * stopThreshold)
        {
            EndHit();
        }
    }

    public bool IsNearlyStopped(float threshold)
    {
        return velocity.sqrMagnitude <= threshold * threshold;
    }

    public void EndHit()
    {
        active = false;
        velocity = Vector3.zero;
    }
}
