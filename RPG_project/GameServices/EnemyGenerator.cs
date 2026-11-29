using RPG_project.Entities;
using RPG_project.Utils;
using System;
using System.Drawing;
using System.IO;

namespace RPG_project.GameServices
{
    public enum SpecialAbilities {
        None,
        StrongPunch,
        Healing
    }

    public class EnemyGenerator
    {
        static string[] specialAbilitiesNames = { "None", "Сильний удар", "Лікування" };
        string[] enemyNames = { "Lancer", "Tenna", "Roaring Knight", "K_K", "Gerson Boom", "Flowery", "Aqua", "Shadow Guy", "Miss Mizle", "Seth", "Leafling", "Jevil", "Yellow", "Cat Mike", "Berdly", "Queen" };
        Image[] enemyImages =
        {
              Properties.Resources.Lancer,Properties.Resources.Tenna,Properties.Resources.Roaring_Knight,Properties.Resources.K_K,
              Properties.Resources.Gerson_Boom,Properties.Resources.Flowery,Properties.Resources.Aqua,Properties.Resources.Shadowguy,
              Properties.Resources.Miss_Mizzle,Properties.Resources.Seth,Properties.Resources.Leafling,
              Properties.Resources.Jevil,Properties.Resources.Yellow,Properties.Resources.Cat_Mike,Properties.Resources.Berdly,
              Properties.Resources.Queen
        };
        UnmanagedMemoryStream[] enemyMusic = 
        { 
            Properties.Resources.Lancer_,Properties.Resources.It_s_TV_Time__,Properties.Resources.Black_Knife_,Properties.Resources.Cyber_Battle__Solo_,
            Properties.Resources.Hammer_of_Justice,Properties.Resources.Flower_Man,Properties.Resources.Petal_Dance,
            Properties.Resources.Toby_Fox_Rude_Baster,Properties.Resources.From__Now_On__Battle_2_,Properties.Resources.Petal_Dance,
            Properties.Resources.Rakuichi_Buster,Properties.Resources.THE_WORLD_REVOLVING,Properties.Resources.Petal_Dance,
            Properties.Resources.Catswing,Properties.Resources.Smart_Race_,Properties.Resources.Attack_of_the_Killer_Queen


        };

        public static string GetNameSpecialAbilities(SpecialAbilities specialAbilities)
        {
            return specialAbilitiesNames[(int)specialAbilities];
        }

        public Enemy Create(int playerLevel)
        {
            int randomIndex = CustomRandom.GetRandomNumber(0, enemyNames.Length - 1);

            return new Enemy
            (
                enemyNames[randomIndex], 
                CustomRandom.GetRandomNumber(playerLevel, playerLevel + 1), 
                enemyImages[randomIndex], 
                (SpecialAbilities)CustomRandom.GetRandomNumber(0, Convert.ToInt32(SpecialAbilities.Healing)),
                enemyMusic[randomIndex]
            );
        }
    }
}
