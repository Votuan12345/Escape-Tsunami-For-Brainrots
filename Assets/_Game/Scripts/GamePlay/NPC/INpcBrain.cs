public interface INpcBrain
{
    NpcGoal CurrentGoal { get; }
    void Tick();

    void ForceSetGoal(NpcGoal goal);
}

public enum NpcGoal
{
    None,
    PickOutsideAndBringHome,
    SellSlot,
    Wander,
}

public enum NpcGoalStatus
{
    Idle,
    InProgress
}

