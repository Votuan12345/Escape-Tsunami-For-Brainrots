using UnityEngine;

public class BossNoiseListener : MonoBehaviour
{
    [SerializeField] private BossController boss;

    private void OnEnable()
    {
        BrainrotNoiseSystem.OnBrainrotPicked += OnNoise;
    }

    private void OnDisable()
    {
        BrainrotNoiseSystem.OnBrainrotPicked -= OnNoise;
    }

    private void OnNoise(BrainrotPickNoise noise)
    {
        float maxRadius = noise.Radius + boss.WidthCollider;
        float sqrDist = (boss.transform.position - noise.Position).sqrMagnitude;

        if (sqrDist > maxRadius * maxRadius)
            return;

        boss.WakeUp(noise.Position);
    }
}
