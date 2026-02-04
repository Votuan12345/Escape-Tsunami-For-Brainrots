using UnityEngine;

public class NoiseDebugListener : MonoBehaviour
{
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
        GameLogger.Log($"NOISE! Radius={noise.Radius} at {noise.Position}");
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, 8f);
    }
}
