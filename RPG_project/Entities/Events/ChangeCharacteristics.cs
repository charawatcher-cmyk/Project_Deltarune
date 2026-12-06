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
        None,
        Strength,
        Endurance,
        Agility,
        Intelligence,
        HP,
        MP,
        Gold, 
        Exp

    }

    public class ChangeCharacteristics : Event
    {
        ChangeType[] _changeType;
        int[] _values;

        public ChangeCharacteristics(string name, string description, Color color, bool isPositive, ChangeType changeType1, int value1, ChangeType changeType2 = ChangeType.None, int value2 = 0) : base(name, description, color, isPositive)
        {
            _changeType = new ChangeType[] { changeType1, changeType2 };
            _values = new int[] { value1, value2 };
        }

        public override void Execute(Player player)
        {
            for (int i = 0; i < 2; i++)
            {
                if (_changeType[i] == ChangeType.None) continue;
                else if (_changeType[i] == ChangeType.Strength)
                {
                    player.ChangeStrength(_values[i]);
                }
                else if (_changeType[i] == ChangeType.Endurance)
                {
                    player.ChangeEndurance(_values[i]);
                }
                else if (_changeType[i] == ChangeType.Agility)
                {
                    player.ChangeAgility(_values[i]);
                }
                else if (_changeType[i] == ChangeType.Intelligence)
                {
                    player.ChangeIntelligence(_values[i]);
                }
                else if (_changeType[i] == ChangeType.HP)
                {
                    if (_values[i] > 0) player.MP.ChangeMax(player.HP.GetMax() + _values[i]);
                    else player.HP.Decrease(-_values[i]);
                }
                else if (_changeType[i] == ChangeType.MP)
                {
                    if (_values[i] > 0) player.MP.ChangeMax(player.MP.GetMax() + _values[i]);
                    else player.MP.Decrease(-_values[i]);
                }
                else if (_changeType[i] == ChangeType.Gold)
                {
                    player.ChangeGold(_values[i]);
                }
                else if (_changeType[i] == ChangeType.Exp)
                {
                    player.AddReward(0, _values[i]);
                }
            }
        }
    }
}
