using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuilderExample.ConcreteBuilders;
using BuilderExample.Director;

namespace BuilderExample
{
    class Program
    {
        static void Main()
        {
            CharacterCreatorMenu menu = new CharacterCreatorMenu();

            CharacterBuilder warriorBuilder = new WarriorBuilder();
            menu.CreateCharacter(warriorBuilder, "Conan");
            Character myWarrior = warriorBuilder.GetCharacter();
            myWarrior.PrintSheet();

            CharacterBuilder mageBuilder = new MageBuilder();
            menu.CreateCharacter(mageBuilder, "Gandalf");
            Character myMage = mageBuilder.GetCharacter();
            myMage.PrintSheet();
        }
    }
}
