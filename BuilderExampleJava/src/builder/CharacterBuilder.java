package builder;
import product.Character;

public abstract class CharacterBuilder {
    protected Character character = new Character();

    public abstract void setName(String name);
    public abstract void setClassType();
    public abstract void assignStats();

    public Character getCharacter() {
        return this.character;
    }
}
