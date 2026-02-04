using UnityEngine;

public struct BrainrotPickNoise
{
    public bool IsPlayer;
    public Vector3 Position;
    public float Radius;
    public BrainrotController Source;

    public BrainrotPickNoise(bool isPlayer, Vector3 position, float radius, BrainrotController brainrotController)
    {
        this.IsPlayer = isPlayer;
        this.Position = position;
        this.Radius = radius;
        this.Source = brainrotController;
    }
}
