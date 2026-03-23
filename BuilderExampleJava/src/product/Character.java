package product;

public class Character {
    private String name;
    private String className;
    private int strength;
    private int intelligence;
    private int dexterity;

    public void setName(String name) { this.name = name; }
    public void setClassName(String className) { this.className = className; }
    public void setStrength(int strength) { this.strength = strength; }
    public void setIntelligence(int intelligence) { this.intelligence = intelligence; }
    public void setDexterity(int dexterity) { this.dexterity = dexterity; }

    public void printSheet() {
        System.out.println("--- " + name + " The " + className + " ---");
        System.out.println("STR: " + strength + " | INT: " + intelligence + " | DEX: " + dexterity + "\n");
    }
}