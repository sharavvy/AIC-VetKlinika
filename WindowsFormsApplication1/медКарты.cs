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
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT id, appointment AS 'Прием', complaints AS 'Жалобы', " +
                           "diagnosis AS 'Диагноз', treatment AS 'Лечение', " +
                           "recommendations AS 'Рекомендации', services AS 'Услуги' FROM medical_cards";
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";

            try
            {
                MySqlConnection connection = new MySqlConnection(connString);
                adapter = new MySqlDataAdapter(query, connection);
                MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns["id"] != null)
                    dataGridView1.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "INSERT INTO medical_cards (appointment, complaints, diagnosis, treatment, recommendations, services) " +
                           "VALUES (@app, @comp, @diag, @treat, @rec, @serv)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@app", txtAppointment.Text);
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

                        txtAppointment.Clear(); txtComplaints.Clear(); txtDiagnosis.Clear();
                        txtTreatment.Clear(); txtRecommendations.Clear(); txtServices.Clear();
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

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE medical_cards SET appointment=@app, complaints=@comp, " +
                           "diagnosis=@diag, treatment=@treat, recommendations=@rec, services=@serv WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@app", txtAppointment.Text);
                    cmd.Parameters.AddWithValue("@comp", txtComplaints.Text);
                    cmd.Parameters.AddWithValue("@diag", txtDiagnosis.Text);
                    cmd.Parameters.AddWithValue("@treat", txtTreatment.Text);
                    cmd.Parameters.AddWithValue("@rec", txtRecommendations.Text);
                    cmd.Parameters.AddWithValue("@serv", txtServices.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Данные обновлены!");
                        LoadData();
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
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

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

                        txtAppointment.Clear(); txtComplaints.Clear(); txtDiagnosis.Clear();
                        txtTreatment.Clear(); txtRecommendations.Clear(); txtServices.Clear();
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
            txtAppointment.Clear();
            txtComplaints.Clear();
            txtDiagnosis.Clear();
            txtTreatment.Clear();
            txtRecommendations.Clear();
            txtServices.Clear();
            txtAppointment.Focus();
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtAppointment.Text = row.Cells["Прием"].Value?.ToString();
                txtComplaints.Text = row.Cells["Жалобы"].Value?.ToString();
                txtDiagnosis.Text = row.Cells["Диагноз"].Value?.ToString();
                txtTreatment.Text = row.Cells["Лечение"].Value?.ToString();
                txtRecommendations.Text = row.Cells["Рекомендации"].Value?.ToString();
                txtServices.Text = row.Cells["Услуги"].Value?.ToString();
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
        private void медКарты_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void медКарты_MouseMove(object sender, MouseEventArgs e)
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

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}