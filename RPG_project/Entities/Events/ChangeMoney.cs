using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace RPG_project.Entities.Events
{
    internal class ChangeMoney : Event
    {
        int _value;
        public ChangeMoney(string name, string description, Color color, bool isPositive, int value) : base(name, description, color)
        {
            _value = value;
        }
        public override void Execute(Player player)
        {
            player.ChangeGold(_value);
        }
    }
}
