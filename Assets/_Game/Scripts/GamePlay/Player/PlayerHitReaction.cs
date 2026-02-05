using Game.Player;
using UnityEngine;

public class PlayerHitReaction : MonoBehaviour, IHitReceiver
{
    [SerializeField] private float damping = 10f;
    [SerializeField] private float hitGravity = -100f;
    [SerializeField] private float speedMultiplier = 0.5f;
    [SerializeField] private float stopThreshold = 0.05f;

    private PlayerController _player;

    private Vector3 _externalVelocity;
    private bool _active;

    public Vector3 ExternalVelocity => _externalVelocity;
    public bool Active => _active;
    
    public Transform MyHouse => _player.MyHouse;

    public void Init(PlayerController player)
    {
        this._player = player;
    }

    public void ApplyHit(HitInfo hit)
    {
        if (_player.PlayerFsm.CurrentState == _player.PlayerFsm.HitState)
        {
            return;
        }
        
        var dir = hit.AttackDirection;
        dir.y = 0f;
        dir.Normalize();

        //externalVelocity = dir * hit.HorizontalForce;

        //if (player.Grounded)
        //    externalVelocity.y = hit.VerticalForce;

        _externalVelocity = dir * hit.HorizontalForce * speedMultiplier;

        if (_player.Grounded)
        {
            _externalVelocity.y = hit.VerticalForce;
        }

        _active = true;
        _player.Events.OnHitTaken?.Invoke(hit);
    }

    public Vector3 ConsumeDisplacement()
    {
        if (!_active) return Vector3.zero;

        _externalVelocity.y += hitGravity * Time.deltaTime;

        var adjustedDamping = damping * speedMultiplier;

        _externalVelocity = Vector3.Lerp(
            _externalVelocity,
            Vector3.zero,
            Time.deltaTime * adjustedDamping
        );

        CheckEndHit();
        
        return _externalVelocity * Time.deltaTime;
    }

    private bool CheckEndHit()
    {
        if (!_active) return false;

        if (_externalVelocity.sqrMagnitude <= stopThreshold * stopThreshold)
        {
            EndHit();
            return true;
        }

        return false;
    }

    public bool IsNearlyStopped(float threshold)
    {
        return _externalVelocity.sqrMagnitude <= threshold * threshold;
    }

    public void EndHit()
    {
        _active = false;
    }
}