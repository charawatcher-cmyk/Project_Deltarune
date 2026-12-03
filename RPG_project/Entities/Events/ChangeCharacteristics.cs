using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace RPG_project.Entities.Events
{
    public enum ChangeType
    {
        Strength,
        Endurance,
        Agility,
        Intelligence
    }

    public class ChangeCharacteristics : Event
    {
        int _value;
        ChangeType _changeType;

        public ChangeCharacteristics(string name, string description, Color color, bool isPositive, ChangeType changeType, int value) : base(name, description, color)
        {
            _changeType = changeType;
            _value = value;
        }

        public override void Execute(Player player)
        {
            if (_changeType == ChangeType.Strength)
            {
                player.ChangeStrength(_value);
            }
            else if (_changeType == ChangeType.Endurance)
            {
                player.ChangeEndurance(_value);
            }
            else if (_changeType == ChangeType.Agility)
            {
                player.ChangeAgility(_value);
            }
            else if (_changeType == ChangeType.Intelligence)
            {
                player.ChangeIntelligence(_value);
            }
        }
    }
}
