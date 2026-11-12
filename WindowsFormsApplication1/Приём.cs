using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Приём : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;

        public Приём()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        private void LoadCombos()
        {
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";

            // Клиенты
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Клиенты: показываем "Фамилия Имя Отчество", значение — id
                    DataTable dtClients = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name, '')) AS display FROM clients ORDER BY last_name", conn))
                        da.Fill(dtClients);
                    cmbClient.DataSource = dtClients;
                    cmbClient.DisplayMember = "display";
                    cmbClient.ValueMember = "id";
                    cmbClient.SelectedIndex = -1;

                    // Животные: показываем "Кличка (Вид, Порода)", значение — id
                    DataTable dtAnimals = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT id, CONCAT(nickname, ' (', IFNULL(species,''), ', ', IFNULL(breed,''), ')') AS display FROM animals ORDER BY nickname", conn))
                        da.Fill(dtAnimals);
                    cmbAnimal.DataSource = dtAnimals;
                    cmbAnimal.DisplayMember = "display";
                    cmbAnimal.ValueMember = "id";
                    cmbAnimal.SelectedIndex = -1;

                    // Врачи: "Фамилия Имя Отчество (Должность)"
                    DataTable dtDoctors = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name,''), ' (', IFNULL(position,''), ')') AS display FROM doctors ORDER BY last_name", conn))
                        da.Fill(dtDoctors);
                    cmbDoctor.DataSource = dtDoctors;
                    cmbDoctor.DisplayMember = "display";
                    cmbDoctor.ValueMember = "id";
                    cmbDoctor.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке списков: " + ex.Message);
                }
            }
        }

        private void LoadData()
        {
            // Подтягиваем данные вместе с текстом из связанных таблиц
            string query = @"SELECT p.id, 
                                    CONCAT(c.last_name, ' ', c.first_name, ' ', IFNULL(c.middle_name,'')) AS 'Клиент',
                                    CONCAT(a.nickname, ' (', IFNULL(a.species,''), ')') AS 'Животное',
                                    CONCAT(d.last_name, ' ', d.first_name, ' ', IFNULL(d.middle_name,'')) AS 'Врач',
                                    p.date AS 'Дата', p.time AS 'Время', p.reason AS 'Причина',
                                    p.client AS client_id, p.animal AS animal_id, p.doctor AS doctor_id
                             FROM приём p
                             LEFT JOIN clients c ON p.client = c.id
                             LEFT JOIN animals a ON p.animal = a.id
                             LEFT JOIN doctors d ON p.doctor = d.id";
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";

            try
            {
                MySqlConnection connection = new MySqlConnection(connString);
                adapter = new MySqlDataAdapter(query, connection);
                MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                // Прячем технические колонки
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["client_id"] != null) dataGridView1.Columns["client_id"].Visible = false;
                if (dataGridView1.Columns["animal_id"] != null) dataGridView1.Columns["animal_id"].Visible = false;
                if (dataGridView1.Columns["doctor_id"] != null) dataGridView1.Columns["doctor_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedIndex == -1 || cmbAnimal.SelectedIndex == -1 || cmbDoctor.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите клиента, животное и врача из списков.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "INSERT INTO приём (client, animal, doctor, date, time, reason) " +
                           "VALUES (@client, @animal, @doctor, @date, @time, @reason)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@client", Convert.ToInt32(cmbClient.SelectedValue));
                    cmd.Parameters.AddWithValue("@animal", Convert.ToInt32(cmbAnimal.SelectedValue));
                    cmd.Parameters.AddWithValue("@doctor", Convert.ToInt32(cmbDoctor.SelectedValue));
                    cmd.Parameters.AddWithValue("@date", string.IsNullOrWhiteSpace(txtDate.Text) ? (object)DBNull.Value : txtDate.Text);
                    cmd.Parameters.AddWithValue("@time", string.IsNullOrWhiteSpace(txtTime.Text) ? (object)DBNull.Value : txtTime.Text);
                    cmd.Parameters.AddWithValue("@reason", txtReason.Text);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена!");
                        LoadData();
                        button4_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при добавлении: " + ex.Message);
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

            var idCell = dataGridView1.CurrentRow.Cells["id"].Value;
            if (idCell == null || idCell == DBNull.Value) { return; }
            int id = Convert.ToInt32(idCell);

            if (cmbClient.SelectedIndex == -1 || cmbAnimal.SelectedIndex == -1 || cmbDoctor.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите клиента, животное и врача.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE приём SET client=@client, animal=@animal, doctor=@doctor, " +
                           "date=@date, time=@time, reason=@reason WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@client", Convert.ToInt32(cmbClient.SelectedValue));
                    cmd.Parameters.AddWithValue("@animal", Convert.ToInt32(cmbAnimal.SelectedValue));
                    cmd.Parameters.AddWithValue("@doctor", Convert.ToInt32(cmbDoctor.SelectedValue));
                    cmd.Parameters.AddWithValue("@date", string.IsNullOrWhiteSpace(txtDate.Text) ? (object)DBNull.Value : txtDate.Text);
                    cmd.Parameters.AddWithValue("@time", string.IsNullOrWhiteSpace(txtTime.Text) ? (object)DBNull.Value : txtTime.Text);
                    cmd.Parameters.AddWithValue("@reason", (object)txtReason.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Запись обновлена!", "Успех",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обновлении: " + ex.Message);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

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
                        LoadData();
                        button4_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cmbClient.SelectedIndex = -1;
            cmbAnimal.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            txtDate.Clear();
            txtTime.Clear();
            txtReason.Clear();
            cmbClient.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Устанавливаем выбранные значения в ComboBox по ID
            if (row.Cells["client_id"].Value != DBNull.Value)
                cmbClient.SelectedValue = row.Cells["client_id"].Value;
            else
                cmbClient.SelectedIndex = -1;

            if (row.Cells["animal_id"].Value != DBNull.Value)
                cmbAnimal.SelectedValue = row.Cells["animal_id"].Value;
            else
                cmbAnimal.SelectedIndex = -1;

            if (row.Cells["doctor_id"].Value != DBNull.Value)
                cmbDoctor.SelectedValue = row.Cells["doctor_id"].Value;
            else
                cmbDoctor.SelectedIndex = -1;

            txtDate.Text = SafeGetValue(row, "Дата");
            txtTime.Text = SafeGetValue(row, "Время");
            txtReason.Text = SafeGetValue(row, "Причина");
        }

        private string SafeGetValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
                return "";
            return row.Cells[columnName].Value.ToString();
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
                adapter.Update(dt);
                MessageBox.Show("Все изменения успешно сохранены в БД!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        // --- Служебные обработчики (без изменений) ---
        private void label1_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Меню Меню = new Меню();
            Меню.Show();
        }
        private void label8_Click(object sender, EventArgs e) { Application.Exit(); }

        Point lastPoint;
        private void Приём_MouseDown(object sender, MouseEventArgs e) { lastPoint = new Point(e.X, e.Y); }
        private void Приём_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Left += e.Y - lastPoint.Y;
            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e) { lastPoint = new Point(e.X, e.Y); }
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Left += e.Y - lastPoint.Y;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}