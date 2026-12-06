using RPG_project.Entities;
using RPG_project.Entities.Events;
using RPG_project.Utils;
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

namespace RPG_project.Pages
{
    public partial class HomePage : UserControl
    {
        Player Kris;
        Form1 mainForm;

        List<Event> _events;

        public HomePage(Player player, Form1 form)
        {
            InitializeComponent();
            Kris = player;
            mainForm = form;
            _events = new List<Event>();
            UpdatePlayerInfo();
            AddLog("Події: ", Color.Black);

            _events.Add(new ChangeMoney("Вигідна пропозиція", "Ви знайшли чек: «ВІТАЮ, [Шановний Клієнт]! ВИ ВИГРАЛИ [Безкоштовні Гроші]!!». Отримано +150 темних доларів!", Color.Gold, true, 150));
            _events.Add(new ChangeMoney("Хаос: -70 темних долларів", "Повітря закрутилося з диким сміхом: «ХАОС, ХАОС! ТВОЇ МОНЕТИ ТЕПЕР МОЇ!». Ви втратили 70 темних доларів!,Вихор хаос!", Color.Gold, false, -700));
            _events.Add(new ChangeCharacteristics("Вигідна пропозиція", "Ви знайшли зім'яту інструкцію «Як бити сильніше за [3 Легкі Кроки]». Сила зросла на +2!", Color.DarkSalmon, true, ChangeType.Strength, 2));
            _events.Add(new ChangeCharacteristics("Темний кристал: +2 Інтелекту", "Ви підібрали уламок темного кристала, крізь який світ виглядає інакше. Інтелект зріс на +2!", Color.MidnightBlue, true, ChangeType.Intelligence, 2));
            _events.Add(new ChangeCharacteristics("Темні цукерки: +2 Спритності", "Ви знайшли заховану коробку зі свіжими темними цукерками у формі зірочок і з'їли одну. Спритність зросла на +2!", Color.DarkSalmon, true, ChangeType.Agility, 2));
            _events.Add(new ChangeCharacteristics("Зелений мох", "У кутку кімнати ви знайшли дивний зелений мох і з'їли його. Відновлено +100 HP!", Color.ForestGreen, true, ChangeType.HP, 100));
            _events.Add(new ChangeCharacteristics("Пиріг", "На п'єдесталі лежав теплий  пиріг. Схоже хтось піклується про вас. +50 MP та +1 до Витривалості!", Color.PeachPuff, true, ChangeType.MP, 50, ChangeType.Endurance, 1));
            _events.Add(new ChangeCharacteristics("Рішучість", "Ви торкнулися дивного жовтого сяйва посеред кімнати. Від думки про те, що колись ви таки розберетеся з усім цим хаосом, ви наповнилися рішучістю! Ви отримали +80 темних доларів та +100 досвіду!", Color.Gold, true, ChangeType.Gold, 80, ChangeType.Exp, 100));
            _events.Add(new ChangeCharacteristics("Пастка", "Ви наступили на розсипану кольорову крейду та послизнулися! -1 до Спритності та -100 HP!", Color.Crimson, false, ChangeType.Agility, -1, ChangeType.HP, -100));
            _events.Add(new ChangeCharacteristics("Вірус!", "На екран прийшло 999 вікон: «НАТИСНИ ТУТ, ЩОБ СТАТИ [Великим Босом]!!». У вас розболілася голова: -30 MP та -1 до Інтелекту!", Color.LimeGreen, false, ChangeType.Intelligence, -1, ChangeType.MP, -30));
        }
        public void UpdatePlayerInfo()
        {


            this.labelMana1.Text = "Мана: " + Kris.MP.GetCurrent() + "/" + Kris.MP.GetMax();
            this.labelExperience.Text = "Досвід: " + Kris.getExperience() + "/" + Kris.getLevelCup();
            this.labelGold.Text = "Темні доллари: " + Kris.getGold();
            this.labelStrength.Text = "Сила: " + Kris.getStrength();
            this.labelIntelligence.Text = "Інтелект: " + Kris.getIntelligence();
            this.labelArmor.Text = "Броня: " + (Kris.getArmor() == null ? "Немає" : Kris.getArmor().GetName());
            this.labelEndurance.Text = "Витривалість: " + Kris.getEndurance();
            this.labelAgility.Text = "Спритність: " + Kris.getAgility();
            this.labelWeapon.Text = "Зброя: " + (Kris.getWeapon() == null ? "Немає" : Kris.getWeapon().GetName());
            this.labelLVL.Text = "LVL: " + Kris.getLevel();
            this.progressBarHealth1.Maximum = Kris.HP.GetMax();
            this.progressBarHealth1.Value = Kris.HP.GetCurrent();
            this.labelHealth1.Text = "Здоров'я: " + Kris.HP.GetCurrent() + "/" + Kris.HP.GetMax();
            this.progressBarMana1.Maximum = Kris.MP.GetMax();
            this.progressBarMana1.Value = Kris.MP.GetCurrent();
            this.progressBarExperience1.Maximum = Kris.getLevelCup();
            this.progressBarExperience1.Value = Kris.getExperience();
            

        }
        private void AddLog(string text, Color textColor)
        {
            richTextBox1.SelectionColor = textColor;
            richTextBox1.AppendText(text + "\n");
            richTextBox1.ScrollToCaret();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int nextTurn = CustomRandom.GetRandomNumber(1, 100);
            if (nextTurn <= 15)
            {
                AddLog("І..нічого не сталося.",Color.DarkCyan);
                MessageBox.Show("Ви пройшлися темним коридором. Нічого не сталося...може спробуєте знову?", "І..нічого", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if (nextTurn <= 55)
            {
                RandomEvent();
            }
            else if (nextTurn <= 85)
            {
                AddLog("Бій!", Color.OrangeRed);
                MessageBox.Show("Dаш шлях перегородила якась тінь! Починається бій!", "Бій!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mainForm.OpenBattle();
            }
            else 
            {
                AddLog("Відвідування магазину.", Color.MediumVioletRed);
                MessageBox.Show("Ви натрапили на загадкову лавку! Час оновити спорядження.", "Магазин!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mainForm.OpenShop();
            }
            

            UpdatePlayerInfo();
        }
        private void RandomEvent()
        {
            Event selectedEvent = _events[CustomRandom.GetRandomNumber(0, _events.Count - 1)];
            selectedEvent.Execute(Kris);
            AddLog(selectedEvent.GetName(), selectedEvent.GetColor());
            MessageBox.Show(selectedEvent.GetDescription(), selectedEvent.GetName(), MessageBoxButtons.OK, selectedEvent.IsPositive() ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            //int eventNumber = CustomRandom.GetRandomNumber(1, 10);

            /*if (eventNumber == 1)
            {
                AddLog("Зелений мох", Color.ForestGreen);
                Kris.HP.Increase(100);
                MessageBox.Show("У кутку кімнати ви знайшли дивний зелений мох і з'їли його. Відновлено +100 HP!", "Зелений мох", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 2)
            {
                AddLog("Вигідна пропозиція", Color.Gold);
                Kris.ChangeGold(150);
                MessageBox.Show("Зі старого сміттєвого бака вилетів чек: «ВІТАЮ, [Шановний Клієнт]! ВИ ВИГРАЛИ [Безкоштовні Гроші]!!». Отримано +150 темних доларів!", "Вигідна пропозиція!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 3)
            {
                AddLog("Пиріг", Color.PeachPuff);
                Kris.MP.Increase(50);
                Kris.ChangeEndurance(1);
                MessageBox.Show("На п'єдесталі лежав теплий  пиріг. Схоже хтось піклується про вас. +50 MP та +1 до Витривалості!", "Пиріг", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 4)
            {
                AddLog("Вигідна пропозиція", Color.DarkSalmon);
                Kris.ChangeStrength(2);
                MessageBox.Show("Ви знайшли зім'яту інструкцію «Як бити сильніше за [3 Легкі Кроки]». Сила зросла на +2!", "Секретний прийом", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 5)
            {
                AddLog("Темний кристал: +2 Інтелекту", Color.MidnightBlue);
                Kris.ChangeIntelligence(2);
                MessageBox.Show("Ви підібрали уламок темного кристала, крізь який світ виглядає інакше. Інтелект зріс на +2!", "Темний кристал", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 6)
            {
                AddLog("Темні цукерки: +2 Спритності", Color.DarkMagenta);
                Kris.ChangeAgility(2);
                MessageBox.Show("Ви знайшли заховану коробку зі свіжими темними цукерками у формі зірочок і з'їли одну. Спритність зросла на +2!", "Темні цукерки", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 7)
            {
                AddLog("Рішучість: +80 темних доларів та +100 досвіду.", Color.Gold);
                Kris.AddReward(80, 100);
                MessageBox.Show("Ви торкнулися дивного жовтого сяйва посеред кімнати. Від думки про те, що колись ви таки розберетеся з усім цим хаосом, ви наповнилися рішучістю! Ви отримали +80 темних доларів та +100 досвіду!", "Рішучість", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (eventNumber == 8) 
            {
                AddLog("Хаос: -70 темних долларів", Color.DarkOrchid);
                Kris.ChangeGold(-70);
                MessageBox.Show("Повітря закрутилося з диким сміхом: «ХАОС, ХАОС! ТВОЇ МОНЕТИ ТЕПЕР МОЇ!». Ви втратили 70 темних доларів!", "Вихор хаос!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (eventNumber == 9) 
            {
                AddLog("Пастка: -1 Спритності.", Color.Crimson);
                Kris.ChangeAgility(-1);
                Kris.HP.Decrease(100);
                MessageBox.Show("Ви наступили на розсипану кольорову крейду та послизнулися! -1 до Спритності та -100 HP!", "Пастка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (eventNumber == 10) 
            {
                AddLog("Вірус: -30 МР і -1 Інтелект. ", Color.LimeGreen);
                Kris.ChangeIntelligence(-1);
                Kris.MP.Decrease(30);
                MessageBox.Show("На екран прийшло 999 вікон: «НАТИСНИ ТУТ, ЩОБ СТАТИ [Великим Босом]!!».У вас розболілася голова: -30 MP та -1 до Інтелекту!", "Вірус!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }*/

        }
    }
}
