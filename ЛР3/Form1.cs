using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace ЛР3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<DataGridView> Base = new List<DataGridView>(); 
        List<Tank> Tanks = new List<Tank>();
        List<Type_of_Tank> Types_of_tanks = new List<Type_of_Tank>();
        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            // Добавляем БД 1
            string[] Names = new string[25] { "T95", "Т-34-85", "Tiger I", "КВ-1", "СУ-152", "Pershing", 
                "Chaffee", "VK 30.02 M", "Stug III G", "ИС-2", "СУ-14", "Churchill GC", "Matilda", "СУ-122",
                "Churchill I", "СУ-100", "ИС-3", "M18 Hellcat", "БТ-7", "Marder II", "Maus", "M4 Sherman", "Т-28", "Ferdinand",
            "Luchs"};
            int[] Calibers = new int[25] { 155, 85, 88, 76, 152, 90, 75, 75, 75, 122, 203, 94, 
                37, 122, 75, 100, 122, 90, 45, 75, 128, 105, 85, 128, 30 };
            int[] Speeds = new int[25] { 20, 50, 40, 34, 43, 48, 62, 55, 40, 34, 30, 26, 24, 34,
                34, 50, 40, 72, 73, 40, 20, 44, 45, 35, 60 };
            string[] Types = new string[25] { "ПТ-САУ", "Средний танк", "Тяжёлый танк", "Тяжёлый танк", "ПТ-САУ", "Средний танк", 
                "Лёгкий танк", "Средний танк", "ПТ-САУ", "Тяжёлый танк", "САУ", "ПТ-САУ", "Средний танк", "САУ", "Тяжёлый танк", 
                "ПТ-САУ", "Тяжёлый танк", "ПТ-САУ", "Лёгкий танк", "ПТ-САУ", "Тяжёлый танк", "Средний танк", "Средний танк", "ПТ-САУ",
            "Лёгкий танк"};
            string[] Countries = new string[25] { "США", "СССР", "Германия", "СССР", "СССР", "США", "США", "Германия", "Германия", 
                "СССР", "СССР", "Великобритания", "Великобритания", "СССР", "Великобритания", "СССР", "СССР", "США", "СССР", 
                "Германия", "Германия", "США", "СССР", "Германия", "Германия" };

            for (int i = 0; i < Names.Length; i++)
            {
                Tank tank = new Tank();
                tank.name = Names[i]; tank.type = Types[i]; tank.country = Countries[i]; tank.max_speed = Speeds[i]; tank.caliber = Calibers[i];
                Tanks.Add(tank);
            }

            // Добавляем БД 2

            string[] Types_2 = new string[5] { "Лёгкий танк", "Средний танк", "Тяжёлый танк", "ПТ-САУ", "САУ"};
            string[] Advantages = new string[5] { "Манёвренность, разведка, малые размеры", "Манёвренность, вооружение", "Броня, живучесть, вооружение", "Вооружение, разведка (пассивная)", "Вооружение, поддержка"};
            string[] Drawbacks = new string[5] { "Живучесть, броня, вооружение", "Броня", "Большие размеры, манёвренность, разведка", "Манёвренность, живучесть, наличие башни", "Ближний бой, живучесть, броня, манёвренность"};

            for (int i = 0; i < Types_2.Length; i++)
            {
                Type_of_Tank T = new Type_of_Tank();
                T.type = Types_2[i]; T.advantages = Advantages[i]; T.drawbacks = Drawbacks[i];
                Types_of_tanks.Add(T);
            }
        }

        private void ClearData()
        {
            if (Base.Count != 0)
            {
                foreach (var b in Base)
                {
                    this.Controls.Remove(b);
                }

                Base.Clear();
            }
        }

        private void OpenBase_Click(object sender, EventArgs e)
        {
            ClearData();

            string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

            var Data = new DataGridView
            {
                ColumnCount = 5,
                RowCount = Tanks.Count,
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(900, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                column.Width = 180;
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 70;

            }

            for (int i = 0; i < Tanks.Count; i++)
            {
                Data[0, i].Value = Tanks[i].name;
                Data[1, i].Value = Tanks[i].type;
                Data[2, i].Value = Tanks[i].country;
                Data[3, i].Value = Tanks[i].max_speed;
                Data[4, i].Value = Tanks[i].caliber;
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void OpenBase2_Click_Click(object sender, EventArgs e)
        {
            ClearData();

            string[] Heads = new string[3] { "Тип", "Достоинства", "Недостатки" };

            var Data = new DataGridView
            {
                ColumnCount = 3,
                RowCount = Types_of_tanks.Count,
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(1200, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                if (j == 0)
                {
                    column.Width = 200;
                }
                else
                {
                    column.Width = 500;
                }
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 100;

            }

            for (int i = 0; i < Types_of_tanks.Count; i++)
            {
                Data[0, i].Value = Types_of_tanks[i].type;
                Data[1, i].Value = Types_of_tanks[i].advantages;
                Data[2, i].Value = Types_of_tanks[i].drawbacks;
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void MaxCaliber_Click(object sender, EventArgs e)
        {
            var MaxCaliber = Tanks.Max(n => n.caliber);

            int count = 0;

            for (int i = 0; i < Tanks.Count; i++)
            {
                if (Tanks[i].caliber == MaxCaliber)
                {
                    count++;
                }
            }

            ClearData();

            string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

            var Data = new DataGridView
            {
                ColumnCount = 5,
                RowCount = count,
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(900, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                column.Width = 180;
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 70;

            }

            int k = 0;

            for (int i = 0; i < Tanks.Count; i++)
            {
                if (Tanks[i].caliber == MaxCaliber)
                {
                    Data[0, k].Value = Tanks[i].name;
                    Data[1, k].Value = Tanks[i].type;
                    Data[2, k].Value = Tanks[i].country;
                    Data[3, k].Value = Tanks[i].max_speed;
                    Data[4, k].Value = Tanks[i].caliber;

                    k++;
                }
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void EnterType_Click(object sender, EventArgs e)
        {
            string tip = comboBox1.Text;

            var T = from t in Tanks
                      where t.type == tip
                      select t;
            ClearData();

            if (T.Count() == 0)
            {
                return;
            }

            string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

            var Data = new DataGridView
            {
                ColumnCount = 5,
                RowCount = T.Count(),
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(900, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                column.Width = 180;
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 70;

            }

            int k = 0;

            foreach (var t in T)
            {
                Data[0, k].Value = t.name;
                Data[1, k].Value = t.type;
                Data[2, k].Value = t.country;
                Data[3, k].Value = t.max_speed;
                Data[4, k].Value = t.caliber;

                k++;
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void EnterCountry_Click(object sender, EventArgs e)
        {
            string cont = comboBox2.Text;

            var T = from t in Tanks
                    where t.country == cont
                    select t;
            ClearData();

            if (T.Count() == 0)
            {
                return;
            }

            string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

            var Data = new DataGridView
            {
                ColumnCount = 5,
                RowCount = T.Count(),
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(900, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                column.Width = 180;
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 70;

            }

            int k = 0;

            foreach (var t in T)
            {
                Data[0, k].Value = t.name;
                Data[1, k].Value = t.type;
                Data[2, k].Value = t.country;
                Data[3, k].Value = t.max_speed;
                Data[4, k].Value = t.caliber;

                k++;
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void SpeedRange_Click(object sender, EventArgs e)
        {
            int Min_speed = Convert.ToInt32(textBox1.Text);
            int Max_speed = Convert.ToInt32(textBox2.Text);

            var T = from t in Tanks
                    where t.max_speed <= Max_speed && t.max_speed >= Min_speed
                    select t;

            ClearData();

            if (T.Count() == 0)
            {
                if (Max_speed < Min_speed)
                {
                    MessageBox.Show("Выбран неверный диалазон. Вторая скорость должна быть не меньше первой!");
                    return;
                }
                else
                {
                    MessageBox.Show("Не найдено машины с такими характеристиками.");
                    return;
                }
            }

            string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

            var Data = new DataGridView
            {
                ColumnCount = 5,
                RowCount = T.Count(),
                Font = new Font("Comic Sans MS", 16),
                Size = new Size(900, 500),
                Location = new Point(200, 100)
            };

            Data.ColumnHeadersHeight = 70;

            int j = 0;

            foreach (DataGridViewColumn column in Data.Columns)
            {
                column.Width = 180;
                column.HeaderText = Heads[j];
                j++;
            }

            foreach (DataGridViewRow row in Data.Rows)
            {
                row.Height = 70;

            }

            int k = 0;

            foreach (var t in T)
            {
                Data[0, k].Value = t.name;
                Data[1, k].Value = t.type;
                Data[2, k].Value = t.country;
                Data[3, k].Value = t.max_speed;
                Data[4, k].Value = t.caliber;

                k++;
            }

            Base.Add(Data);
            this.Controls.Add(Data);
        }

        private void MaxSpeedButton_Click_Click(object sender, EventArgs e)
        {
            try
            {
                var maxSpeed = Tanks.Max(n => n.max_speed);
                var maxSpeedTanks = Tanks.Where(t => t.max_speed == maxSpeed).ToList();

                ClearData();

                if (maxSpeedTanks.Count == 0)
                {
                    MessageBox.Show("Не найдено танков в базе данных", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] Heads = new string[5] { "Название", "Тип", "Производитель", "Макс. скорость, км/ч", "Калибр орудия, мм" };

                var Data = new DataGridView
                {
                    ColumnCount = 5,
                    RowCount = maxSpeedTanks.Count,
                    Font = new Font("Comic Sans MS", 16),
                    Size = new Size(900, 500),
                    Location = new Point(200, 100)
                };

                Data.ColumnHeadersHeight = 70;

                // Настройка колонок
                for (int j = 0; j < Data.Columns.Count; j++)
                {
                    Data.Columns[j].Width = 180;
                    Data.Columns[j].HeaderText = Heads[j];
                }

                // Настройка строк
                foreach (DataGridViewRow row in Data.Rows)
                {
                    row.Height = 70;
                }

                // Заполнение данными
                for (int i = 0; i < maxSpeedTanks.Count; i++)
                {
                    Data[0, i].Value = maxSpeedTanks[i].name;
                    Data[1, i].Value = maxSpeedTanks[i].type;
                    Data[2, i].Value = maxSpeedTanks[i].country;
                    Data[3, i].Value = maxSpeedTanks[i].max_speed;
                    Data[4, i].Value = maxSpeedTanks[i].caliber;

                    // Подсветка строки с максимальной скоростью
                    Data.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                }

                Base.Add(Data);
                this.Controls.Add(Data);

                // Формирование информационного сообщения
                string tankNames = string.Join(", ", maxSpeedTanks.Select(t => t.name));
                string message = $"Максимальная скорость: {maxSpeed} км/ч\n\n" +
                                $"Танки с максимальной скоростью:\n{tankNames}\n\n" +
                                $"Количество: {maxSpeedTanks.Count}";

                //MessageBox.Show(message, "Самые скоростные танки",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске танков: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    class Tank
    {
        public string name { get; set; }
        public string type { get; set; }
        public string country { get; set; }
        public int max_speed { get; set; }
        public int caliber { get; set; }
    }

    class Type_of_Tank
    {
        public string type { get; set; }
        public string advantages { get; set; }
        public string drawbacks { get; set; }
    }
}
