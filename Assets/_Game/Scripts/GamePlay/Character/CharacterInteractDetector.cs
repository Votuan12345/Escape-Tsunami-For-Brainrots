using Game.Player;
using UnityEngine;
using System;

public class CharacterInteractDetector : MonoBehaviour
{
    public event Action OnTargetChanged;

    private BrainrotController _currentTarget;
    private ICharacterActor actor;

    public BrainrotController CurrentTarget => _currentTarget;

    public void Init(ICharacterActor actor)
    {
        this.actor = actor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BrainrotController brainrot))
        {
            if (!actor.CarryController.HasBrainrot)
            {
                SetCurrentTarget(brainrot);
            }
        }

        if (other.CompareTag(GameConst.OutMapTag))
        {
            actor.CurrentActorZone = ActorZone.None;
        }
        else if (other.CompareTag(GameConst.SafeZoneTag))
        {
            actor.CurrentActorZone = ActorZone.RoomVip;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out BrainrotController brainrot))
        {
            if (_currentTarget == brainrot)
            {
                ClearCurrentTarget();
            }
        }
        
        if (other.CompareTag(GameConst.SafeZoneTag) || other.CompareTag(GameConst.OutMapTag))
        {
            actor.CurrentActorZone = ActorZone.BossMap;
        }
    }

    private void SetCurrentTarget(BrainrotController brainrot)
    {
        if (_currentTarget == brainrot)
            return;

        ClearCurrentTarget();

        _currentTarget = brainrot;

        if (actor.Transform.CompareTag(GameConst.PlayerTag))
        {
            _currentTarget.Pickup.ShowEffect(true);
        }

        OnTargetChanged?.Invoke();
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void ClearCurrentTarget()
    {
        if (!_currentTarget)
            return;

        if (actor.Transform.CompareTag(GameConst.PlayerTag))
        {
            _currentTarget.Pickup.ShowEffect(false);
        }

        _currentTarget = null;
        OnTargetChanged?.Invoke();
    }
}
