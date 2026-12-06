using RPG_project.Entities;
using RPG_project.GameServices;
using RPG_project.Utils;
using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace RPG_project.Pages
{
    public partial class BattlePage : UserControl
    {
        Player Kris;
        Enemy enemy;
        Form1 mainForm;
        SoundPlayer battleMusicPlayer;
        int strongAttackCount = 0;
        public BattlePage(Player player, Form1 form)
        {
            InitializeComponent();
            Kris = player;
            mainForm = form;
            enemy = (new EnemyGenerator()).Create(Kris.getLevel());
            

            pictureBoxEnemy.Image = enemy.GetImage();
            labelNameBattle2.Text = enemy.GetName() + " (LVL " + enemy.getLevel() + ")";
            if (enemy.GetMusic() != null)
            {
                battleMusicPlayer = new SoundPlayer(enemy.GetMusic());
                battleMusicPlayer.PlayLooping();
            }
            UpdateBars();
            
            AddLog("Бій розпочато! Проти вас: " + enemy.GetName() + " (" + enemy.getLevel() + " рівень).", Color.Black);
            
            if (enemy.GetSpecialAbility() == SpecialAbilities.None)
            {
                AddLog("Особливих вмінь у ворога немає.",Color.Black);
            }
            else
            {
                AddLog("Особливе вміння ворога: " + EnemyGenerator.GetNameSpecialAbilities(enemy.GetSpecialAbility()) + "", Color.Black);
            }
        }
        private void UpdateBars()
        {

            progressBarHPKris.Maximum = Kris.HP.GetMax();
            progressBarHPKris.Value = Kris.HP.GetCurrent();
            labelHPKris.Text = "HP: " + Kris.HP.GetCurrent() + "/" + Kris.HP.GetMax();

            progressBarMPKris.Maximum = Kris.MP.GetMax();
            progressBarMPKris.Value = Kris.MP.GetCurrent();
            labelMPKris.Text = "MP: " + Kris.MP.GetCurrent() + "/" + Kris.MP.GetMax();


            progressBarHPEnemy.Maximum = enemy.HP.GetMax();
            progressBarHPEnemy.Value = enemy.HP.GetCurrent();
            labelHPEnemy.Text = "HP: " + enemy.HP.GetCurrent() + "/" + enemy.HP.GetMax();
        }
        private void AddLog(string text,Color textColor)
        {
            richTextBox1.SelectionColor = textColor;
            richTextBox1.AppendText(text + "\n");
            richTextBox1.ScrollToCaret();
        }
        private void CheckBattle()
        {
            UpdateBars();            
            if (enemy.HP.GetCurrent() <= 0)
            {
                pictureBoxKris.Image=Properties.Resources.Kris_win;

                int rewardGold = enemy.GetRewardGold();
                int rewardExp = enemy.GetRewardXp();

                Kris.AddReward(rewardGold, rewardExp);

                Kris.HP.Increase(Kris.HP.GetMax());
                Kris.MP.Increase(Kris.MP.GetMax());

                MessageBox.Show(" Ви отримали " + rewardGold + " темних доларів та " + rewardExp + " досвіду!", "Ви виграли!:)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (battleMusicPlayer != null) battleMusicPlayer.Stop();
                mainForm.EndBattle();
                return;
            }
            int abilityChance = CustomRandom.GetRandomNumber(1, 100);
            int chance = 30;
            if (enemy.HP.GetCurrent() < enemy.HP.GetMax() * 30 / 100)
            {
                chance = 60; 
            }
            if (enemy.GetSpecialAbility() != SpecialAbilities.None && abilityChance <= chance)
            {
                if (enemy.GetSpecialAbility() == SpecialAbilities.Healing)
                {
                    int healed = enemy.Heal();
                    AddLog(enemy.GetName() + " лікує себе і відновлює собі " + healed + " HP!", Color.LightSeaGreen);
                    int enemyDamage = Kris.TakeDamage(enemy.Attack());
                    AddLog(enemy.GetName() + " атакує  і наносить вам " + enemyDamage + " урону!", Color.LightSeaGreen);
                }
                else if (enemy.GetSpecialAbility() == SpecialAbilities.StrongPunch)
                {
                    int heavyDamage = Kris.TakeDamage(enemy.PowerStrike());
                    AddLog(enemy.GetName() + " використовує Сильний удар і наносить " + heavyDamage + " урону!", Color.LightSeaGreen);
                }
            }
            else
            {
               
                int enemyDamage = Kris.TakeDamage(enemy.Attack());
                AddLog(enemy.GetName() + " атакує  і наносить вам " + enemyDamage + " урону!", Color.LightSeaGreen);
            }

            
            UpdateBars();

            if (Kris.HP.GetCurrent() <= 0)
            {
                pictureBoxKris.Image = Properties.Resources.Kris_sitting;
                MessageBox.Show("Здається, ти дійшов до кінця", "Ви програли!:(", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kris.HP.Increase(Kris.HP.GetMax());
                Kris.MP.Increase(Kris.MP.GetMax());
                if (battleMusicPlayer != null) battleMusicPlayer.Stop();
                mainForm.EndBattle();
            }
        }
        private void buttonAttack_Click(object sender, EventArgs e)
        {
            if (Kris.MP.GetCurrent() < 15)
            {
                MessageBox.Show("Не вистачає MP! Може відпочинете?.", "Невистачає мани", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               
            }
            else
            {
                strongAttackCount = 0;
                buttonStrongAttack.Enabled = true;
                pictureBoxKris.Image = Properties.Resources.Kris_attack;
                Kris.MP.Decrease(15);
                int damage = enemy.TakeDamage(Kris.NormalAttack());
                AddLog("Ви атакували " + enemy.GetName() + " і нанесли " + damage + " урону!", Color.BlueViolet);
                CheckBattle();
            }


        }

        private void buttonStrongAttack_Click(object sender, EventArgs e)
        {
            if (Kris.MP.GetCurrent() < 50)
            {
                MessageBox.Show("Не вистачає MP для сильної атаки (потрібно 50 MP). Може відпочинете?!", " Невистачає мани", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
            else
            {
                pictureBoxKris.Image = Properties.Resources.Kris_attack;
                Kris.MP.Decrease(50);
                int damage = enemy.TakeDamage(Kris.HeavyAttack());
                AddLog("Ви використали СИЛЬНУ АТАКУ і нанесли " + damage + " урону!", Color.BlueViolet);

                
            }
            strongAttackCount++;
            if (strongAttackCount >= 3)
            {
                buttonStrongAttack.Enabled = false; 
                AddLog("Схоже ви втомилися! Зробіть інший хід, щоб знову застосувати сильну атаку.", Color.Gray);
            }
            CheckBattle();

        }

        private void buttonHeal_Click(object sender, EventArgs e)
        {
            if (Kris.MP.GetCurrent() < 40)
            {
                MessageBox.Show("Не вистачає MP для лікування (потрібно 40 MP)!", "Невистачає мани", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
            else
            {
                strongAttackCount = 0;
                buttonStrongAttack.Enabled = true;
                pictureBoxKris.Image = Properties.Resources.Kris_item;
                Kris.MP.Decrease(40);
                Kris.HP.Increase(150);
                AddLog("Ви вилікували себе на 150 HP!", Color.BlueViolet);
                CheckBattle();
            }
        }

        private void buttonRest_Click(object sender, EventArgs e)
        {
            strongAttackCount = 0;
            buttonStrongAttack.Enabled = true;
            pictureBoxKris.Image = Properties.Resources.Kris_guard;
            Kris.MP.Increase(80);
            AddLog("Ви відпочили і відновили 80 MP.", Color.BlueViolet);

            CheckBattle();
        }
    }
}
