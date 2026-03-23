using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderExample.ConcreteBuilders
{
    public class WarriorBuilder : CharacterBuilder
    {
        public override void SetName(string name) => _character.Name = name;
        public override void SetClass() => _character.ClassName = "Warrior";
        public override void AssignStats()
        {
            _character.Strength = 18;
            _character.Intelligence = 8;
            _character.Dexterity = 12;
        }
    }
}
