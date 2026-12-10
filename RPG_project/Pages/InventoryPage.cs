using RPG_project.Entities;
using RPG_project.GameServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPG_project.Pages
{
    public partial class InventoryPage : UserControl
    {
        Player Kris;
        public InventoryPage(Player player)
        {
            InitializeComponent();
            Kris = player;
            LoadInventory();
        }
        public void LoadInventory()
        {
            

            flowLayoutPanelWeapons.Controls.Clear();
            flowLayoutPanelArmors.Controls.Clear();
            List<Weapon> weapons = Kris.GetWeaponsInventory();
            for (int i = 0; i < weapons.Count; i++)
            {
                Weapon weapon = weapons[i];
                bool isEquipped = (Kris.getWeapon().Id == weapon.Id);

                Panel card = CreateItemCard(
                    weapon.GetName(),
                    "Атака: +" + weapon.GetDamage(),
                    ItemImage.GetImage(weapon.GetName()),
                    isEquipped,
                    () =>
                    {
                        if (isEquipped) Kris.UnequipWeapon();
                        else Kris.EquipWeapon(weapon);

                        LoadInventory();
                    }
                );
                flowLayoutPanelWeapons.Controls.Add(card);
            }

            
            List<Armor> armors = Kris.GetArmorsInventory();
            for (int i = 0; i < armors.Count; i++)
            {
                Armor armor = armors[i];
                bool isEquipped = (Kris.getArmor().Id == armor.Id);

                Panel card = CreateItemCard(
                    armor.GetName(),
                    "Захист: +" + armor.GetDefence(),
                     ItemImage.GetImage(armor.GetName()),
                    isEquipped,
                    () =>
                    {
                        if (isEquipped) Kris.UnequipArmor();
                        else Kris.EquipArmor(armor);

                        LoadInventory();
                    }
                );
                flowLayoutPanelArmors.Controls.Add(card);
            }
            
        }
        private Panel CreateItemCard(string name, string statText, Image itemImage, bool isEquipped, Action onEquipClick)
        {
            Panel panel = new Panel();
            panel.Size = new Size(340, 75);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.Black;
            panel.Margin = new Padding(5);

           
            PictureBox pic = new PictureBox();
            pic.Size = new Size(55, 55);
            pic.Location = new Point(10, 10);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Image = itemImage;
            panel.Controls.Add(pic);

      
            Label lblName = new Label();
            lblName.Text = name;
            lblName.ForeColor = Color.White;
            lblName.Font = new Font("Ink Free", 11, FontStyle.Bold);
            lblName.Location = new Point(75, 12);
            lblName.AutoSize = true;
            panel.Controls.Add(lblName);

            Label lblStat = new Label();
            lblStat.Text = statText;
            lblStat.ForeColor = Color.LightGray;
            lblStat.Font = new Font("Ink Free", 10, FontStyle.Regular);
            lblStat.Location = new Point(75, 38);
            lblStat.AutoSize = true;
            panel.Controls.Add(lblStat);

            Button btnEquip = new Button();
            btnEquip.Size = new Size(95, 35);
            btnEquip.Location = new Point(230, 20);
            btnEquip.FlatStyle = FlatStyle.Flat;
            btnEquip.FlatAppearance.BorderSize = 2;
            btnEquip.ForeColor = Color.Black;
            btnEquip.Font = new Font("Ink Free", 10, FontStyle.Bold);

            if (isEquipped)
            {
                btnEquip.Text = "Зняти";
                btnEquip.BackColor = Color.LightCoral;
                btnEquip.ForeColor = Color.DarkRed;
                btnEquip.FlatAppearance.BorderColor = Color.White;
            }
            else
            {
                btnEquip.Text = "Одягнути";
                btnEquip.BackColor = Color.Gold;
                btnEquip.BackColor = Color.White;
                btnEquip.FlatAppearance.BorderColor = Color.White;
            }

            btnEquip.Click += (s, e) => onEquipClick();
            panel.Controls.Add(btnEquip);

            return panel;
        }


    }
    
}

