using UnityEngine;

public class BrainrotSlotBinder
{
    private readonly BrainrotController brainrot;
    private Transform originParent;

    public BrainrotSlotBinder(BrainrotController brainrot)
    {
        this.brainrot = brainrot;
    }

    public void Reset()
    {
        originParent = brainrot.transform.parent;
    }

    public void Attach(Transform slotPoint, bool isReverse, bool isPlayerHome)
    {
        brainrot.transform.SetParent(slotPoint);
        brainrot.transform.localPosition = Vector3.zero;
        brainrot.transform.localRotation = Quaternion.Euler(0f, isReverse ? 180f : 0f, 0f);

        brainrot.Carryable.Drop();
        brainrot.Ownership.IsPlayerHome = isPlayerHome;
        brainrot.FSM.ChangeState(brainrot.FSM.InHomeState);
    }

    public void Detach()
    {
        brainrot.transform.SetParent(originParent);
        brainrot.transform.localPosition = new Vector3(
            brainrot.transform.localPosition.x,
            0f,
            brainrot.transform.localPosition.z
        );

        brainrot.FSM.ChangeState(brainrot.FSM.WorldIdleState);
    }
}
