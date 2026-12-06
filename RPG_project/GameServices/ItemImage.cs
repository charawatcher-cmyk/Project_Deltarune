using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;


namespace RPG_project.GameServices
{
    public static class ItemImage
    {
        static string[] itemNames = {
            "Twisted Sword", "Devilsknife", "Auto Axe", "Aqua Knife", "Winglade",
            "Freeze Ring", "Justice Axe", "Bounce Blade", "Mane Axe", "Mecha Saber",
            "Shadow Mantle", "TennaTie", "GoldWidow", "Seth Specs", "LodeStone",
            "Royal Pin", "Spike Band", "Blue Ribbon", "Chain Mail", "Amber Card", "Deal Maker"
        };

        static Image[] itemImages = {
            Properties.Resources.Twisted_Sword, Properties.Resources.Devilsknife, Properties.Resources.Auto_Axe,
            Properties.Resources.Aqua_Knife, Properties.Resources.Winglade, Properties.Resources.Freeze_Ring,
            Properties.Resources.Justice_Axe, Properties.Resources.Bounce_Blade, Properties.Resources.Mane_Axe,
            Properties.Resources.Mecha_Saber, Properties.Resources.Shadow_Mantle, Properties.Resources.TennaTie,
            Properties.Resources.GoldWidow, Properties.Resources.Seth_Specs, Properties.Resources.LodeStone,
            Properties.Resources.Royal_Pin, Properties.Resources.Spike_Band, Properties.Resources.Blue_Ribbon,
            Properties.Resources.Chain_Mail, Properties.Resources.Amber_Card, Properties.Resources.Deal_Maker
        };

        public static Image GetImage(string name)
        {
            for (int i = 0; i < itemNames.Length; i++)
            {
                if (itemNames[i] == name)
                {
                    return itemImages[i];
                }
            }
            return null;
        }
    }
}
