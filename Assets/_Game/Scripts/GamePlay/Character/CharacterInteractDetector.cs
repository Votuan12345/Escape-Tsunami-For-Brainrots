using Game.Player;
using UnityEngine;

public class CharacterInteractDetector : MonoBehaviour
{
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

        if (other.CompareTag(GameConst.MapZoneTag))
        {
            actor.CurrentActorZone = ActorZone.BossMap;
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

        if(other.CompareTag(GameConst.MapZoneTag))
        {
            actor.CurrentActorZone = ActorZone.None;
        }
    }

    private void SetCurrentTarget(BrainrotController brainrot)
    {
        if (_currentTarget == brainrot)
            return;

        ClearCurrentTarget();

        _currentTarget = brainrot;

        if (actor.transform.CompareTag(GameConst.PlayerTag))
        {
            _currentTarget.Pickup.ShowEffect(true);
        }
    }

    public void ClearCurrentTarget()
    {
        if (_currentTarget == null)
            return;

        if (actor.transform.CompareTag(GameConst.PlayerTag))
        {
            _currentTarget.Pickup.ShowEffect(false);
        }

        _currentTarget = null;
    }
}
