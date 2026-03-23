using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderExample.Director
{
    public class CharacterCreatorMenu
    {
        public void CreateCharacter(CharacterBuilder builder, string name)
        {
            builder.SetName(name);
            builder.SetClass();
            builder.AssignStats();
        }
    }
}
