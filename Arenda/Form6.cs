using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form6 : Form
    {
        // Указываем единый путь к основной базе данных в корне проекта (как в Form5 и Form7)
        private string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
        }

        // ==================== ВКЛАДКА «ВХОД» (button1) ====================
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT [Role] FROM [Users] WHERE [Login] = ? AND [Password] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", login);
                        cmd.Parameters.AddWithValue("@p2", password);

                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string role = result.ToString().Trim();
                        this.Hide();

                        // Сравниваем без учета регистра (сработает и для "admin", и для "Admin")
                        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            Form1 adminForm = new Form1();
                            adminForm.FormClosed += (s, args) => this.Close();
                            adminForm.Show();
                        }
                        else
                        {
                            Form5 userForm = new Form5();
                            userForm.FormClosed += (s, args) => this.Close();
                            userForm.Show();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ВКЛАДКА «РЕГИСТРАЦИЯ» (button2) ====================
        private void button2_Click(object sender, EventArgs e)
        {
            string login = textBox3.Text.Trim();
            string password = textBox4.Text.Trim();
            string confirmPassword = textBox5.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Заполните все поля регистрации!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();

                    // 1. Проверяем, нет ли уже такого логина
                    string checkQuery = "SELECT COUNT(*) FROM [Users] WHERE [Login] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@p1", login);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2. Добавляем нового пользователя с ролью User
                    string insertQuery = "INSERT INTO [Users] ([Login], [Password], [Role]) VALUES (?, ?, ?)";
                    using (OleDbCommand insertCmd = new OleDbCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@p1", login);
                        insertCmd.Parameters.AddWithValue("@p2", password);
                        insertCmd.Parameters.AddWithValue("@p3", "User");
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                tabControl1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при регистрации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
