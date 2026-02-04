public enum CharacterIntent
{
    None,
    Attack,
    Hold,
    Drop,
    Sell,
    ReturnToMap
}

public struct CharacterIntentData
{
    public CharacterIntent Intent;
}
