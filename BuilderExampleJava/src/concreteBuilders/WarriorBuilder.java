package concreteBuilders;
import builder.CharacterBuilder;

public class WarriorBuilder extends CharacterBuilder {

    @Override
    public void setName(String name) {
        character.setName(name);
    }

    @Override
    public void setClassType() {
        character.setClassName("Warrior");
    }

    @Override
    public void assignStats() {
        character.setStrength(18);
        character.setIntelligence(8);
        character.setDexterity(12);
    }
}
