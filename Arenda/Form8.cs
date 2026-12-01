using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form8 : Form
    {
        private string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";

        public Form8()
        {
            InitializeComponent();
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 1; // По умолчанию выбираем роль "User"
        }

        // Кнопка "Сохранить" (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string role = comboBox1.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                string query = "INSERT INTO [Users] ([Login], [Password], [Role]) VALUES (?, ?, ?)";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", login);
                    cmd.Parameters.AddWithValue("@p2", password);
                    cmd.Parameters.AddWithValue("@p3", role);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Пользователь добавлен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Кнопка "Отмена" (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
