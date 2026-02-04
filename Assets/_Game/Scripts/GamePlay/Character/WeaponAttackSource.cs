using UnityEngine;

public class WeaponAttackSource : MonoBehaviour, IAttackSource
{
    [SerializeField] private AttackTrigger attackTrigger;

    public AttackTrigger AttackTrigger => attackTrigger;

    private void OnEnable()
    {
        attackTrigger?.Clear();
    }
}
