import builder.CharacterBuilder;
import concreteBuilders.MageBuilder;
import concreteBuilders.WarriorBuilder;
import director.CharacterCreatorMenu;
import product.Character;

public class Main {
    public static void main(String[] args) {
        CharacterCreatorMenu menu = new CharacterCreatorMenu();

        CharacterBuilder warriorBuilder = new WarriorBuilder();
        menu.createCharacter(warriorBuilder, "Conan");
        Character myWarrior = warriorBuilder.getCharacter();
        myWarrior.printSheet();
        
        CharacterBuilder mageBuilder = new MageBuilder();
        menu.createCharacter(mageBuilder, "Gandalf");
        Character myMage = mageBuilder.getCharacter();
        myMage.printSheet();
    }
}