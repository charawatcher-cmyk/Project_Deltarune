using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_project.Entities
{
    public abstract class BaseItem : BaseEntity
    {
        [JsonProperty] protected int _price;
        [JsonProperty] protected int _value;

        [JsonConstructor]
        private BaseItem() : base()
        {

        }

        public BaseItem(string name, int price, int value) : base(name)
        {
            _price = price;
            _value = value;
        }

        public int GetPrice() => _price;
        public int GetValue() => _value;

    }
}
