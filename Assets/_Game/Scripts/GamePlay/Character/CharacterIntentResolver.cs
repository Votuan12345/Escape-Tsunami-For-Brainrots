public abstract class CharacterIntentResolver : ICharacterIntentResolver
{
    protected readonly ICharacterActor actor;

    protected CharacterIntentResolver(ICharacterActor actor)
    {
        this.actor = actor;
    }

    public abstract CharacterIntentData Resolve();
}
