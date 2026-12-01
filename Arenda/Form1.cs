using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bDDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.bDDataSet.Users);
            // Загружаем данные из базы во все 3 таблицы
            this.rentalsTableAdapter.Fill(this.bDDataSet.Rentals);
            this.clientsTableAdapter.Fill(this.bDDataSet.Clients);
            this.carsTableAdapter.Fill(this.bDDataSet.Cars);
        }
            private void LoadUsers()
        {
            string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                OleDbDataAdapter adapter = new OleDbDataAdapter("SELECT UserID, Login, Password, Role FROM [Users]", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView4.DataSource = dt;
            }
        }
        

        // ==================== АВТОМОБИЛИ (Cars) ====================

        // 1. КНОПКА «НАЙТИ» (Поиск по марке, модели или госномеру)
        private void button1_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                carsBindingSource.RemoveFilter();
            }
            else
            {
                carsBindingSource.Filter = $"Brand LIKE '%{search}%' OR Model LIKE '%{search}%' OR LicensePlate LIKE '%{search}%'";
            }
        }

        // 2. КНОПКА «ДОБАВИТЬ» (Открывает Form2)
        private void button2_Click(object sender, EventArgs e)
        {
            using (Form2 f2 = new Form2())
            {
                if (f2.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataRowView newRow = (DataRowView)carsBindingSource.AddNew();

                        // Индекс [0] — это ID (счетчик в Access), база поставит сама
                        newRow[1] = f2.Brand;               // Brand (Марка)
                        newRow[2] = f2.Model;               // Model (Модель)
                        newRow[3] = f2.Number;              // LicensePlate (Госномер)
                        newRow[4] = decimal.Parse(f2.Price); // PricePerDay (Цена)
                        newRow[5] = f2.Status;              // Status (Статус)

                        carsBindingSource.EndEdit();
                        this.carsTableAdapter.Update(this.bDDataSet.Cars);
                        this.carsTableAdapter.Fill(this.bDDataSet.Cars);

                        MessageBox.Show("Автомобиль успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (FormatException)
                    {
                        carsBindingSource.CancelEdit();
                        MessageBox.Show("Ошибка: в поле «Цена» нужно ввести только число (например: 2000)!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        this.bDDataSet.Cars.RejectChanges();
                        MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 3. КНОПКА «УДАЛИТЬ» (Удаляет выделенную строку из таблицы и из БД Access)
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выделите всю строку (кликните по серому квадратику слева от строки)!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Вы уверены, что хотите удалить этот автомобиль?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    carsBindingSource.RemoveCurrent();
                    this.carsTableAdapter.Update(this.bDDataSet.Cars);
                    MessageBox.Show("Автомобиль успешно удален!");
                }
                catch (Exception)
                {
                    this.bDDataSet.Cars.RejectChanges();
                    MessageBox.Show("Нельзя удалить автомобиль, так как он есть в таблице «Аренда»!");
                }
            }
        }

        // ==================== КЛИЕНТЫ (Clients) ====================

        // 4. КНОПКА «НАЙТИ» (Поиск по ФИО, паспорту, правам или телефону)
        private void button4_Click(object sender, EventArgs e)
        {
            // Если поле поиска для клиентов называется не textBox2, замените имя здесь
            string search = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                clientsBindingSource.RemoveFilter();
            }
            else
            {
                clientsBindingSource.Filter = $"FullName LIKE '%{search}%' OR Passport LIKE '%{search}%' OR DriverLicense LIKE '%{search}%' OR Phone LIKE '%{search}%'";
            }
        }

        // 5. КНОПКА «ДОБАВИТЬ» (Открывает Form3)
        private void button5_Click(object sender, EventArgs e)
        {
            using (Form3 f3 = new Form3())
            {
                if (f3.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataRowView newRow = (DataRowView)clientsBindingSource.AddNew();

                        // Индекс [0] — это ClientID (счетчик в Access), база поставит сама
                        newRow[1] = f3.FullName;       // FullName (ФИО)
                        newRow[2] = f3.Passport;       // Passport (Паспорт)
                        newRow[3] = f3.DriverLicense;  // DriverLicense (Водительское удостоверение)
                        newRow[4] = f3.Phone;          // Phone (Телефон)

                        clientsBindingSource.EndEdit();
                        this.clientsTableAdapter.Update(this.bDDataSet.Clients);
                        this.clientsTableAdapter.Fill(this.bDDataSet.Clients);

                        MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        this.bDDataSet.Clients.RejectChanges();
                        MessageBox.Show("Ошибка при сохранении клиента в базу данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 6. КНОПКА «УДАЛИТЬ» (Удаляет выделенного клиента из таблицы и из БД Access)
        private void button6_Click(object sender, EventArgs e)
        {
            // Если таблица клиентов называется не dataGridView2, замените имя здесь
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выделите всю строку (кликните по серому квадратику слева от строки)!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Вы уверены, что хотите удалить этого клиента?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    clientsBindingSource.RemoveCurrent();
                    this.clientsTableAdapter.Update(this.bDDataSet.Clients);
                    MessageBox.Show("Клиент успешно удален!");
                }
                catch (Exception)
                {
                    this.bDDataSet.Clients.RejectChanges();
                    MessageBox.Show("Нельзя удалить клиента, так как он есть в таблице «Аренда»!");
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Если поле поиска для аренды называется не textBox3, замените имя здесь
            string search = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                rentalsBindingSource.RemoveFilter();
            }
            else
            {
                // CONVERT(..., 'System.String') позволяет искать по числовым колонкам
                rentalsBindingSource.Filter = $"CONVERT(CarID, 'System.String') LIKE '%{search}%' OR CONVERT(ClientID, 'System.String') LIKE '%{search}%' OR CONVERT(TotalCost, 'System.String') LIKE '%{search}%'";
            }
        }

        // 8. КНОПКА «ДОБАВИТЬ» (Открывает Form4)
        private void button8_Click(object sender, EventArgs e)
        {
            using (Form4 f4 = new Form4())
            {
                if (f4.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataRowView newRow = (DataRowView)rentalsBindingSource.AddNew();

                        // Обращаемся к столбцам по их точным именам в БД Access
                        newRow["CarID"] = int.Parse(f4.CarID);
                        newRow["ClientID"] = int.Parse(f4.ClientID);
                        newRow["DateStart"] = DateTime.Parse(f4.DateStart);
                        newRow["DateEnd"] = DateTime.Parse(f4.DateEnd);
                        newRow["TotalCost"] = decimal.Parse(f4.TotalCost);

                        rentalsBindingSource.EndEdit();
                        this.rentalsTableAdapter.Update(this.bDDataSet.Rentals);
                        this.rentalsTableAdapter.Fill(this.bDDataSet.Rentals);

                        MessageBox.Show("Запись об аренде успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (FormatException)
                    {
                        rentalsBindingSource.CancelEdit();
                        MessageBox.Show("Ошибка формата:\n- ID авто и клиента должны быть целыми числами\n- Даты в формате ДД.ММ.ГГГГ (например: 30.11.2026)\n- Стоимость — числом", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        this.bDDataSet.Rentals.RejectChanges();
                        MessageBox.Show("Ошибка сохранения (проверьте, существуют ли указанные ID авто и клиента в таблицах): " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        

        // 9. КНОПКА «УДАЛИТЬ» (Удаляет выделенную запись об аренде из таблицы и из БД Access)
        private void button9_Click(object sender, EventArgs e)
        {
            // Если таблица аренды называется не dataGridView3, замените имя здесь
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выделите всю строку (кликните по серому квадратику слева от строки)!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Вы уверены, что хотите удалить эту запись об аренде?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    rentalsBindingSource.RemoveCurrent();
                    this.rentalsTableAdapter.Update(this.bDDataSet.Rentals);
                    MessageBox.Show("Запись об аренде успешно удалена!");
                }
                catch (Exception ex)
                {
                    this.bDDataSet.Rentals.RejectChanges();
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";
            string search = textBox4.Text.Trim(); // Замените textBox4 на имя поля рядом с кнопкой "Найти"

            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                string query = "SELECT UserID, Login, Password, Role FROM [Users] WHERE [Login] LIKE ?";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@p1", "%" + search + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView4.DataSource = dt;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form8 addUserForm = new Form8();
            if (addUserForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Сразу обновляем таблицу после добавления
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (dataGridView4.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!");
                return;
            }

            int userId = Convert.ToInt32(dataGridView4.CurrentRow.Cells["UserID"].Value);

            if (MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";
                using (OleDbConnection conn = new OleDbConnection(connStr))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand("DELETE FROM [Users] WHERE UserID = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUsers();
            }
        }
    }
}
