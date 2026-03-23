package director;

import builder.CharacterBuilder;

public class CharacterCreatorMenu {
    public void createCharacter(CharacterBuilder builder, String name) {
        builder.setName(name);
        builder.setClassType();
        builder.assignStats();
    }
}