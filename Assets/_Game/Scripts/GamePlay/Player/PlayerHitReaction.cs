using Game.Player;
using UnityEngine;

public class PlayerHitReaction : MonoBehaviour, IHitReceiver
{
    [SerializeField] private float damping = 10f;
    [SerializeField] private float hitGravity = -100f;
    [SerializeField] private float speedMultiplier = 0.5f;

    private PlayerController player;

    private Vector3 externalVelocity;
    private bool active;

    public Vector3 ExternalVelocity => externalVelocity;

    public Transform MyHouse { get => player.MyHouse; }

    public void Init(PlayerController player)
    {
        this.player = player;
    }

    public void ApplyHit(HitInfo hit)
    {
        if(player.PlayerFSM.CurrentState == player.PlayerFSM.HitState)
        {
            return;
        }
        
        Vector3 dir = hit.AttackDirection;
        dir.y = 0f;
        dir.Normalize();

        //externalVelocity = dir * hit.HorizontalForce;

        //if (player.Grounded)
        //    externalVelocity.y = hit.VerticalForce;

        externalVelocity = dir * hit.HorizontalForce * speedMultiplier;

        if (player.Grounded)
        {
            externalVelocity.y = hit.VerticalForce;
        }

        active = true;
        player.Events.OnHitTaken?.Invoke(hit);
    }

    public Vector3 ConsumeDisplacement()
    {
        if (!active) return Vector3.zero;

        externalVelocity.y += hitGravity * Time.deltaTime;

        //externalVelocity = Vector3.Lerp(
        //    externalVelocity,
        //    Vector3.zero,
        //    Time.deltaTime * damping
        //);

        //return externalVelocity * Time.deltaTime;

        float adjustedDamping = damping * speedMultiplier;

        externalVelocity = Vector3.Lerp(
            externalVelocity,
            Vector3.zero,
            Time.deltaTime * adjustedDamping
        );

        return externalVelocity * Time.deltaTime;
    }

    public void EndHit()
    {
        active = false;
    }
}
