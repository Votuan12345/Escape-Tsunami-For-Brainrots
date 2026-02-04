public static class BrainrotNoiseSystem
{
    public static event System.Action<BrainrotPickNoise> OnBrainrotPicked;

    public static void Emit(BrainrotPickNoise noise)
    {
        OnBrainrotPicked?.Invoke(noise);
    }
}
