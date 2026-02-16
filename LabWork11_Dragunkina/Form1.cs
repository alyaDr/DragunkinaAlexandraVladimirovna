using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabWork11_Dragunkina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, result;

            // Проверяем ввод X
            if (!double.TryParse(textBox1.Text, out x))
            {
                MessageBox.Show("Ошибка в значении X. Введите число!", "Ошибка");
                return;
            }

            // Проверяем ввод Y
            if (!double.TryParse(textBox2.Text, out y))
            {
                MessageBox.Show("Ошибка в значении Y. Введите число!", "Ошибка");
                return;
            }

            // Вычисление по формуле (3*x + 2*y)/7
            result = (3 * x + 2 * y) / 7;

            // Вывод результата в labelResult (форматирование до 3 знаков)
            labelResult.Text = result.ToString("F3");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
