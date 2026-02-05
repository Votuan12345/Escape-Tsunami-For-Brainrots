using UnityEngine;

public interface ICharacterActor
{
    bool IsPlayer { get; set; }
    Transform Transform { get; }
    bool CanAttack { get; set; }
    ActorZone CurrentActorZone { get; set; }
    CharacterCarryController CarryController { get; }
    StateMachine Fsm { get; }
    CharacterInteractDetector InteractDetector { get; }
    void ResetAttack();
    CharacterActionController ActionController { get; }

    CharacterEvents Events { get; }

    void HandleCarryPicked(BrainrotController brainrot);

    void HandleCarryDropped(BrainrotController brainrot);

    void TakeDamage();
}

public enum ActorZone
{
    None,
    HouseInterior,
    BossMap,
    RoomVip
}
