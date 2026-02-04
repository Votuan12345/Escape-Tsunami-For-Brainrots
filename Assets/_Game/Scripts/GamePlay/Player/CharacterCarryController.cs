using UnityEngine;

public class CharacterCarryController : MonoBehaviour
{
    [SerializeField] protected Transform carryPoint;

    protected BrainrotController _currentBrainrot;
    public event System.Action<BrainrotController> OnPicked;
    public event System.Action<BrainrotController> OnDropped;

    protected ICharacterActor actor; 
    public bool HasBrainrot => _currentBrainrot != null;
    protected bool isPlayer;
    public BrainrotController CurrentBrainrot => _currentBrainrot;

    public virtual void Init(ICharacterActor actor)
    {
        this.actor = actor;

        isPlayer = actor.Transform.CompareTag(GameConst.PlayerTag);

        actor.Events.OnHoldBrainron += Pick;
        actor.Events.OnDropBrainron += Drop;
    }

    protected virtual void OnDestroy()
    {
        actor.Events.OnHoldBrainron -= Pick;
        actor.Events.OnDropBrainron -= Drop;
    }

    #region Pick, Drop

    public virtual bool CanPick(BrainrotController target)
    {
        return !HasBrainrot && target != null;
    }

    public virtual void Pick(BrainrotController target)
    {
        if (!CanPick(target)) return;
        if (!target.CanPick())
        {
            _currentBrainrot = null;
            actor.InteractDetector.ClearCurrentTarget();
            actor.ActionController.EndCurrent();
            return;
        }

        _currentBrainrot = target;
        target.Pick(actor.Transform, carryPoint, isPlayer);

        OnPicked?.Invoke(target);
    }

    public virtual void Drop()
    {
        if (!HasBrainrot) return;

        var dropped = _currentBrainrot;
        _currentBrainrot.Drop(actor);
        _currentBrainrot = null;

        OnDropped?.Invoke(dropped);
    }
    #endregion

    #region House
    public void DropToHome()
    {
        if (!HasBrainrot) return;

        _currentBrainrot = null;
    }

    public void CarryInHouse()
    {
        _currentBrainrot = null;
    }

    #endregion
}
