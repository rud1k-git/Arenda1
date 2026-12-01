using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arenda
{
    public partial class Form5 : Form
    {
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\..\BD.accdb;";


        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadFreeCars();
        }

        public void LoadFreeCars()
        {
            string query = @"SELECT CarID, Brand AS Марка, Model AS Модель, 
                             LicensePlate AS Госномер, PricePerDay AS [Цена за сутки], Status AS Статус 
                             FROM Cars 
                             WHERE Status = 'Свободен'";

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                // Скрываем столбец CarID от глаз пользователя, но оставляем для работы кода
                if (dataGridView1.Columns["CarID"] != null)
                    dataGridView1.Columns["CarID"].Visible = false;
            }
        }

        // Нажатие на кнопку "Оформить аренду"
        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли строка в таблице
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите автомобиль из списка!");
                return;
            }

            // Берем ID, название и цену выбранного автомобиля
            int selectedCarId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CarID"].Value);
            string carName = dataGridView1.CurrentRow.Cells["Марка"].Value + " " +
                             dataGridView1.CurrentRow.Cells["Модель"].Value;
            decimal pricePerDay = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Цена за сутки"].Value);

            // Открываем окно Form7 и передаем данные об авто
            Form7 orderForm = new Form7(selectedCarId, carName, pricePerDay);

            // Если аренда успешно оформлена — обновляем список машин
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                LoadFreeCars();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
