using System;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form2 : Form
    {
        public string Brand => textBox1.Text;    // Марка
        public string Model => textBox2.Text;    // Модель
        public string Number => textBox3.Text;   // Госномер
        public string Price => textBox4.Text;    // Цена
        public string Status => textBox5.Text;   // Статус

        public Form2()
        {
            InitializeComponent();
        }

        // Кнопка "Добавить" (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Заполните все 5 полей!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Кнопка "Закрыть" (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
