using UnityEngine;

public class NpcBrain : INpcBrain
{
    public NpcGoal CurrentGoal { get; private set; } = NpcGoal.None;
    public NpcGoalStatus Status { get; private set; } = NpcGoalStatus.Idle;

    private readonly NpcController npc;

    private float decisionCooldown = 0.5f;
    private float decisionTimer;

    public NpcBrain(NpcController npc)
    {
        this.npc = npc;
    }

    public void Tick()
    {
        if (Status == NpcGoalStatus.InProgress)
            return;

        if (npc.CarryController.HasBrainrot)
            return;

        decisionTimer -= Time.deltaTime;
        if (decisionTimer > 0f)
            return;

        npc.Blackboard.Tick();
        DecideGoal();

        decisionTimer = decisionCooldown;
    }

    #region Goal lifecycle

    public void StartGoal(NpcGoal goal)
    {
        if (CurrentGoal == goal)
            return;

        CurrentGoal = goal;
        Status = NpcGoalStatus.InProgress;

        //GameLogger.Log($"{npc.name}: [NpcBrain] StartGoal: {goal}");
    }

    public void CompleteGoal()
    {
        //GameLogger.Log($"{npc.name}: [NpcBrain] CompleteGoal: {CurrentGoal}");

        npc.Blackboard.ClearTargets();
        CurrentGoal = NpcGoal.None;
        Status = NpcGoalStatus.Idle;

        decisionTimer = decisionCooldown;
    }

    #endregion

    private void DecideGoal()
    {
        // 1. Holding Brainrot → DO NOT change goal
        if (npc.CarryController.HasBrainrot)
            return;

        // 3.Sell
        if (npc.Blackboard.CanSell)
        {
            StartGoal(NpcGoal.SellSlot);
            return;
        }

        // 5. Pick outside the map
        if (npc.Blackboard.HasBrainrotOutside)
        {
            StartGoal(NpcGoal.PickOutsideAndBringHome);
            return;
        }

        // 6. Fallback
        StartGoal(NpcGoal.Wander);
    }

    public void ForceSetGoal(NpcGoal goal)
    {
        //GameLogger.Log($"{npc.name}: [NpcBrain] ForceGoal: {goal}");

        npc.Blackboard.ClearTargets();

        CurrentGoal = goal;
        Status = NpcGoalStatus.InProgress;
        decisionTimer = 0f;
    }
}