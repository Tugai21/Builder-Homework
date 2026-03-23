public abstract class CharacterBuilder
{
    protected Character _character = new Character();
    public abstract void SetName(string name);
    public abstract void SetClass();
    public abstract void AssignStats();
    public Character GetCharacter()
    {
        return _character;
    }
}