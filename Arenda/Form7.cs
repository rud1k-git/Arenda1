using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form7 : Form
    {
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";


        int _carId;
        decimal _pricePerDay;

        public Form7(int carId, string carName, decimal pricePerDay)
        {
            InitializeComponent();
            _carId = carId;
            _pricePerDay = pricePerDay;
            lblCarInfo.Text = $"Выбран авто: {carName} ({pricePerDay} руб./сутки)";
        }

        // Кнопка "Арендовать" (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            int days = (dateTimePicker2.Value.Date - dateTimePicker1.Value.Date).Days;
            if (days <= 0) days = 1;
            decimal totalCost = days * _pricePerDay;

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                // 1. Добавляем клиента (textBox1 = ФИО, textBox2 = Паспорт, textBox3 = Права, textBox4 = Телефон)
                string insertClient = "INSERT INTO Clients (FullName, Passport, DriverLicense, Phone) VALUES (?, ?, ?, ?)";
                using (OleDbCommand cmdClient = new OleDbCommand(insertClient, conn))
                {
                    cmdClient.Parameters.AddWithValue("@p1", textBox1.Text);
                    cmdClient.Parameters.AddWithValue("@p2", textBox2.Text);
                    cmdClient.Parameters.AddWithValue("@p3", textBox3.Text);
                    cmdClient.Parameters.AddWithValue("@p4", textBox4.Text);
                    cmdClient.ExecuteNonQuery();
                }

                // Получаем ID нового клиента
                int newClientId;
                using (OleDbCommand cmdId = new OleDbCommand("SELECT @@IDENTITY", conn))
                {
                    newClientId = Convert.ToInt32(cmdId.ExecuteScalar());
                }

                // 2. Записываем аренду (dateTimePicker1 = Начало, dateTimePicker2 = Окончание)
                string insertRental = "INSERT INTO Rentals (CarID, ClientID, DateStart, DateEnd, TotalCost) VALUES (?, ?, ?, ?, ?)";
                using (OleDbCommand cmdRental = new OleDbCommand(insertRental, conn))
                {
                    cmdRental.Parameters.AddWithValue("@p1", _carId);
                    cmdRental.Parameters.AddWithValue("@p2", newClientId);
                    cmdRental.Parameters.AddWithValue("@p3", dateTimePicker1.Value.Date);
                    cmdRental.Parameters.AddWithValue("@p4", dateTimePicker2.Value.Date);
                    cmdRental.Parameters.AddWithValue("@p5", totalCost);
                    cmdRental.ExecuteNonQuery();
                }

                // 3. Меняем статус машины на 'В аренде'
                string updateCar = "UPDATE Cars SET Status = 'В аренде' WHERE CarID = ?";
                using (OleDbCommand cmdUpdate = new OleDbCommand(updateCar, conn))
                {
                    cmdUpdate.Parameters.AddWithValue("@p1", _carId);
                    cmdUpdate.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Аренда оформлена! Итоговая сумма: {totalCost} руб.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Кнопка "Закрыть" (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
