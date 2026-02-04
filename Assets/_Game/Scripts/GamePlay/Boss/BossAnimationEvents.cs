using UnityEngine;

public class BossAnimationEvents : MonoBehaviour
{
    [SerializeField] private BossController boss;

    public void OnAttackHit()
    {
        if (boss.FSM.CurrentState is BossAttackState attack)
            attack.OnAttackHit();
    }

    public void OnAttackFinished()
    {
        if (boss.FSM.CurrentState is BossAttackState attack)
            attack.OnAttackFinished();
    }
}
