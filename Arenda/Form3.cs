using System;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form3 : Form
    {
        public string FullName => textBox1.Text;       // ФИО
        public string Passport => textBox2.Text;       // Паспорт
        public string DriverLicense => textBox3.Text;  // Водительское удостоверение
        public string Phone => textBox4.Text;          // Телефон

        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}