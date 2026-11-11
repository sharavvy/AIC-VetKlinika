using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class медКарты : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;

        public медКарты()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        private void LoadCombos()
        {
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    DataTable dtAppointments = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        @"SELECT p.id, 
                                 CONCAT('Приём #', p.id, ' — ', 
                                        c.last_name, ' ', c.first_name, 
                                        ' (', IFNULL(p.date, ''), ' ', IFNULL(p.time, ''), ')') AS display
                          FROM приём p
                          LEFT JOIN clients c ON p.client = c.id
                          ORDER BY p.id DESC", conn))
                        da.Fill(dtAppointments);

                    cmbAppointment.DataSource = dtAppointments;
                    cmbAppointment.DisplayMember = "display";
                    cmbAppointment.ValueMember = "id";
                    cmbAppointment.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке приёмов: " + ex.Message);
                }
            }
        }

        private void LoadData()
        {
            string query = @"SELECT m.id,
                                    CONCAT('Приём #', m.appointment) AS 'Прием',
                                    m.complaints AS 'Жалобы',
                                    m.diagnosis AS 'Диагноз',
                                    m.treatment AS 'Лечение',
                                    m.recommendations AS 'Рекомендации',
                                    m.services AS 'Услуги',
                                    m.appointment AS appointment_id
                             FROM medical_cards m";
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";

            try
            {
                MySqlConnection connection = new MySqlConnection(connString);
                adapter = new MySqlDataAdapter(query, connection);
                MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["appointment_id"] != null) dataGridView1.Columns["appointment_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbAppointment.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите приём.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "INSERT INTO medical_cards (appointment, complaints, diagnosis, treatment, recommendations, services) " +
                           "VALUES (@app, @comp, @diag, @treat, @rec, @serv)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@app", Convert.ToInt32(cmbAppointment.SelectedValue));
                    cmd.Parameters.AddWithValue("@comp", txtComplaints.Text);
                    cmd.Parameters.AddWithValue("@diag", txtDiagnosis.Text);
                    cmd.Parameters.AddWithValue("@treat", txtTreatment.Text);
                    cmd.Parameters.AddWithValue("@rec", txtRecommendations.Text);
                    cmd.Parameters.AddWithValue("@serv", txtServices.Text);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Медкарта успешно добавлена!");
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
                MessageBox.Show("Выберите медкарту в таблице для изменения.");
                return;
            }

            var idCell = dataGridView1.CurrentRow.Cells["id"].Value;
            if (idCell == null || idCell == DBNull.Value) return;
            int id = Convert.ToInt32(idCell);

            if (cmbAppointment.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите приём.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE medical_cards SET appointment=@app, complaints=@comp, " +
                           "diagnosis=@diag, treatment=@treat, recommendations=@rec, services=@serv WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@app", Convert.ToInt32(cmbAppointment.SelectedValue));
                    cmd.Parameters.AddWithValue("@comp", (object)txtComplaints.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@diag", (object)txtDiagnosis.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@treat", (object)txtTreatment.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@rec", (object)txtRecommendations.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@serv", (object)txtServices.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Данные обновлены!", "Успех",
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
                MessageBox.Show("Выберите медкарту для удаления.");
                return;
            }
            if (MessageBox.Show("Удалить выбранную медкарту?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "DELETE FROM medical_cards WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Медкарта удалена!");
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
            cmbAppointment.SelectedIndex = -1;
            txtComplaints.Clear();
            txtDiagnosis.Clear();
            txtTreatment.Clear();
            txtRecommendations.Clear();
            txtServices.Clear();
            cmbAppointment.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            if (row.Cells["appointment_id"].Value != DBNull.Value)
                cmbAppointment.SelectedValue = row.Cells["appointment_id"].Value;
            else
                cmbAppointment.SelectedIndex = -1;

            txtComplaints.Text = SafeGetValue(row, "Жалобы");
            txtDiagnosis.Text = SafeGetValue(row, "Диагноз");
            txtTreatment.Text = SafeGetValue(row, "Лечение");
            txtRecommendations.Text = SafeGetValue(row, "Рекомендации");
            txtServices.Text = SafeGetValue(row, "Услуги");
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

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Меню Меню = new Меню();
            Меню.Show();
        }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        Point lastPoint;
        private void медКарты_MouseDown(object sender, MouseEventArgs e) { lastPoint = new Point(e.X, e.Y); }
        private void медКарты_MouseMove(object sender, MouseEventArgs e)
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
        private void label8_Click(object sender, EventArgs e) { Application.Exit(); }
    }
}