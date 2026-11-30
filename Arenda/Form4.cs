using System;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form4 : Form
    {
        public string CarID => textBox1.Text;       // ID автомобиля
        public string ClientID => textBox2.Text;    // ID клиента
        public string DateStart => textBox3.Text;   // Дата начала (ДД.ММ.ГГГГ)
        public string DateEnd => textBox4.Text;     // Дата окончания (ДД.ММ.ГГГГ)
        public string TotalCost => textBox5.Text;   // Итоговая стоимость

        public Form4()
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
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
