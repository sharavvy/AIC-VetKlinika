using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApplication1
{
    public partial class Приём : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;
        public Приём()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT id, client AS 'Клиент', animal AS 'Животное', doctor AS 'Врач', " +
                   "date AS 'Дата', time AS 'Время', reason AS 'Причина' FROM приём";
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";

            try
            {
                // Создаем подключение, но не используем using, чтобы адаптер мог работать с ним позже
                MySqlConnection connection = new MySqlConnection(connString);
                adapter = new MySqlDataAdapter(query, connection);

                // ВАЖНО: CommandBuilder сам сгенерирует UPDATE/INSERT/DELETE запросы
                // на основе вашего SELECT. Без него изменения не сохранятся!
                MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns["id"] != null)
                    dataGridView1.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtClient.Clear();
            txtAnimal.Clear();
            txtDoctor.Clear();
            txtDate.Clear();
            txtTime.Clear();
            txtReason.Clear();
            txtClient.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            // Подтверждение удаления
            if (MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "DELETE FROM приём WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись удалена!");
                        LoadData(); // Обновляем таблицу

                        // Очищаем поля
                        txtClient.Clear(); txtAnimal.Clear(); txtDoctor.Clear();
                        txtDate.Clear(); txtTime.Clear(); txtReason.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись в таблице для изменения.");
                return;
            }

            // Берем ID из выделенной строки
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE приём SET client=@client, animal=@animal, doctor=@doctor, " +
                           "date=@date, time=@time, reason=@reason WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@client", txtClient.Text);
                    cmd.Parameters.AddWithValue("@animal", txtAnimal.Text);
                    cmd.Parameters.AddWithValue("@doctor", txtDoctor.Text);
                    cmd.Parameters.AddWithValue("@date", string.IsNullOrWhiteSpace(txtDate.Text) ? (object)DBNull.Value : txtDate.Text);
                    cmd.Parameters.AddWithValue("@time", string.IsNullOrWhiteSpace(txtTime.Text) ? (object)DBNull.Value : txtTime.Text);
                    cmd.Parameters.AddWithValue("@reason", txtReason.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись обновлена!");
                        LoadData(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обновлении: " + ex.Message);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "INSERT INTO приём (client, animal, doctor, date, time, reason) " +
                           "VALUES (@client, @animal, @doctor, @date, @time, @reason)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@client", txtClient.Text);
                    cmd.Parameters.AddWithValue("@animal", txtAnimal.Text);
                    cmd.Parameters.AddWithValue("@doctor", txtDoctor.Text);

                    // Проверка на пустую дату/время, чтобы не было ошибки
                    cmd.Parameters.AddWithValue("@date", string.IsNullOrWhiteSpace(txtDate.Text) ? (object)DBNull.Value : txtDate.Text);
                    cmd.Parameters.AddWithValue("@time", string.IsNullOrWhiteSpace(txtTime.Text) ? (object)DBNull.Value : txtTime.Text);

                    cmd.Parameters.AddWithValue("@reason", txtReason.Text);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена!");
                        LoadData(); // Обновляем таблицу

                        // Очищаем поля
                        txtClient.Clear(); txtAnimal.Clear(); txtDoctor.Clear();
                        txtDate.Clear(); txtTime.Clear(); txtReason.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при добавлении: " + ex.Message);
                    }
                }
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Меню Меню = new Меню();
            Меню.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        Point lastPoint;
        private void Приём_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void Приём_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Left += e.Y - lastPoint.Y;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Left += e.Y - lastPoint.Y;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtClient.Text = row.Cells["Клиент"].Value?.ToString();
                txtAnimal.Text = row.Cells["Животное"].Value?.ToString();
                txtDoctor.Text = row.Cells["Врач"].Value?.ToString();
                txtDate.Text = row.Cells["Дата"].Value?.ToString();
                txtTime.Text = row.Cells["Время"].Value?.ToString();
                txtReason.Text = row.Cells["Причина"].Value?.ToString();
            }
        }

        private void btnSaveTable_Click(object sender, EventArgs e)
        {
            if (adapter == null || dt == null)
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            try
            {
                // Берем все изменения из DataGridView и применяем их к базе
                adapter.Update(dt);
                MessageBox.Show("Все изменения успешно сохранены в БД!");

                // Перезагружаем данные, чтобы убедиться, что всё применилось
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}
