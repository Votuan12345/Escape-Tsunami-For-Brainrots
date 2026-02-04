using Game.Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBaseState : IState
{
    protected BossStateMachine sm;
    protected BossController boss;
    protected Animator animator;

    protected static readonly int Move = Animator.StringToHash("move");
    protected static readonly int Sleep = Animator.StringToHash("sleep");
    protected static readonly int Attack = Animator.StringToHash("attack");

    protected BossBaseState(BossStateMachine sm)
    {
        this.sm = sm;
        boss = sm.boss;
        animator = sm.animator;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnView() { }
}
