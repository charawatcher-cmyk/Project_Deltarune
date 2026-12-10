using RPG_project.Entities;
using RPG_project.GameServices;
using RPG_project.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace RPG_project
{
    public partial class Form1 : Form
    {
        [DllImport("winmm.dll")]
        public static extern int waveOutSetVolume(IntPtr hwo, uint dwVolume);
        Player Kris = new Player("Kris Dreemur");
        HomePage homePage;
        BattlePage battlePage;
        ShopPage shopPage;
        InventoryPage inventoryPage;
        SoundPlayer bgMusicPlayer = new SoundPlayer(Properties.Resources.A_CYBER_WORLD);

        public Form1()
        {
            InitializeComponent();
            
            SetVolume(5);
            bgMusicPlayer.PlayLooping();
            this.buttonBattle.Enabled = false;
        }

        public void SetVolume(int percent)
        {
            int newVolume = ((ushort.MaxValue / 100) * percent);
            uint volumeAll = (((uint)newVolume & 0x0000ffff) | ((uint)newVolume << 16));
            waveOutSetVolume(IntPtr.Zero, volumeAll);
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Ви точно хочете вийти з гри?","Вихід", MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        
        private void buttonCharectar_Click(object sender, EventArgs e)
        {
            homePage.UpdatePlayerInfo();
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(homePage);
        }

        private void buttonBattle_Click_1(object sender, EventArgs e)
        {
            bgMusicPlayer.Stop();
            panel1.Visible = false;
            battlePage = new BattlePage(Kris, this);
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(battlePage);
        }
        public void EndBattle()
        {
            panel1.Visible = true; 
            homePage.UpdatePlayerInfo(); 

            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(homePage);
            bgMusicPlayer.PlayLooping();
        }

        private void buttonShop_Click_1(object sender, EventArgs e)
        {
            shopPage = new ShopPage(Kris);
            this.panelContent.Controls.Clear();
            shopPage.Dock = DockStyle.Fill;
            this.panelContent.Controls.Add(shopPage);
            
        }
        public void OpenShop()
        {
            shopPage = new ShopPage(Kris);
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(shopPage);
        }
        public void OpenBattle()
        {
            bgMusicPlayer.Stop();
            panel1.Visible = false;
            battlePage = new BattlePage(Kris, this);
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(battlePage);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            SaveLoadService.Save(Kris);
            MessageBox.Show("Прогрес успішно збережено!", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Inventory_Click(object sender, EventArgs e)
        {
            inventoryPage = new InventoryPage(Kris);
            this.panelContent.Controls.Clear();
            inventoryPage.Dock = DockStyle.Fill;
            this.panelContent.Controls.Add(inventoryPage);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            if (SaveLoadService.CheckSave())
            {
                DialogResult result = MessageBox.Show(" Бажаєте завантажити свій попередній прогрес? Як що ні ви почнете спочатку.", "Завантаження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Kris = SaveLoadService.Load();
                }
                else
                {
                    Kris = new Player("Kris Dreemur");
                }
            }

            homePage = new HomePage(Kris, this);
            shopPage = new ShopPage(Kris);

            this.buttonBattle.Enabled = true;
        }
    }
}
