package concreteBuilders;
import builder.CharacterBuilder;

public class MageBuilder extends CharacterBuilder {

    @Override public void setName(String name) { character.setName(name); }
    @Override public void setClassType() { character.setClassName("Mage"); }

    @Override public void assignStats() {
        character.setStrength(8);
        character.setIntelligence(18);
        character.setDexterity(10);
    }
}
