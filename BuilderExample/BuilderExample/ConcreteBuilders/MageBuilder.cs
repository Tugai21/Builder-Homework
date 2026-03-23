using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderExample.ConcreteBuilders
{
    public class MageBuilder : CharacterBuilder
    {
        public override void SetName(string name) => _character.Name = name;
        public override void SetClass() => _character.ClassName = "Mage";
        public override void AssignStats()
        {
            _character.Strength = 8;
            _character.Intelligence = 18;
            _character.Dexterity = 10;
        }
    }
}
