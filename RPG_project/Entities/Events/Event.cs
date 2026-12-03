using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_project.Entities.Events
{
    public abstract class Event : BaseEntity
    {
        protected string _description;
        protected Color _color;
        protected bool _isPositive;

        public Event(string name, string description, Color color, bool isPositive = true) : base(name)
        {
            _description = description;
            _color = color;
            _isPositive = isPositive;
        }

        public string GetDescription() => _description;
        public Color GetColor() => _color;
        public bool IsPositive() => _isPositive;

        public abstract void Execute(Player player);
    }
}
