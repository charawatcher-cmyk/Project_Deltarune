using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_project.Entities
{
    public abstract class BaseEntity
    {
        [JsonProperty] public readonly int Id;
        private static int _nextId = 1;
        [JsonProperty] protected string _name;

        [JsonConstructor]
        protected BaseEntity()
        {

        }

        public BaseEntity(string name)
        {
            Id = _nextId;
            _nextId++;
            _name = name;
        }

        public string GetName() => _name;
    }
}

