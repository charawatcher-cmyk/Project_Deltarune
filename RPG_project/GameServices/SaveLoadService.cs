using Newtonsoft.Json;
using RPG_project.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_project.GameServices
{
    internal class SaveLoadService
    {
        private static readonly string saveFilePath = "player_save.json";
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Formatting.Indented
        };
        public static bool CheckSave()
        {
            return File.Exists(saveFilePath);
        }

        public static void Save(Player player)
        {
            string json = JsonConvert.SerializeObject(player, settings);
            File.WriteAllText(saveFilePath, json);
        }

        public static Player Load()
        {
            if (!File.Exists(saveFilePath))
            {
                throw new FileNotFoundException("Save file not found.");
            }

            string json = File.ReadAllText(saveFilePath);
            return JsonConvert.DeserializeObject<Player>(json, settings);
        }
    }
}
