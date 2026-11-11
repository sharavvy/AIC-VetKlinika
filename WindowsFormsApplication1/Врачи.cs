using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Врачи : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;

        public Врачи()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT id, last_name AS 'Фамилия', first_name AS 'Имя', middle_name AS 'Отчество', " +
                           "phone AS 'Телефон', position AS 'Должность' FROM doctors";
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
            string query = "INSERT INTO doctors (last_name, first_name, middle_name, phone, position) " +
                           "VALUES (@last_name, @first_name, @middle_name, @phone, @position)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@last_name", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@position", txtPosition.Text);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Врач успешно добавлен!");
                        LoadData();

                        txtLastName.Clear(); txtFirstName.Clear(); txtMiddleName.Clear();
                        txtPhone.Clear(); txtPosition.Clear();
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
                MessageBox.Show("Выберите врача в таблице для изменения.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idCell = dataGridView1.CurrentRow.Cells["id"].Value;
            if (idCell == null || idCell == DBNull.Value)
            {
                MessageBox.Show("Не удалось определить ID врача.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int id = Convert.ToInt32(idCell);

            if (string.IsNullOrWhiteSpace(txtLastName.Text) && string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Фамилия и Имя не могут быть пустыми одновременно.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE doctors SET last_name=@last_name, first_name=@first_name, " +
                           "middle_name=@middle_name, phone=@phone, position=@position WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@last_name", (object)txtLastName.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@first_name", (object)txtFirstName.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@middle_name", (object)txtMiddleName.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", (object)txtPhone.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@position", (object)txtPosition.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Данные успешно обновлены!", "Успех",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Врач с таким ID не найден в базе.", "Ошибка",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обновлении: " + ex.Message, "Ошибка БД",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите врача для удаления.");
                return;
            }

            if (MessageBox.Show("Удалить выбранного врача?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "DELETE FROM doctors WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Врач удален!");
                        LoadData();

                        txtLastName.Clear(); txtFirstName.Clear(); txtMiddleName.Clear();
                        txtPhone.Clear(); txtPosition.Clear();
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
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtPhone.Clear();
            txtPosition.Clear();
            txtLastName.Focus();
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
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtLastName.Text = SafeGetValue(row, "Фамилия");
            txtFirstName.Text = SafeGetValue(row, "Имя");
            txtMiddleName.Text = SafeGetValue(row, "Отчество");
            txtPhone.Text = SafeGetValue(row, "Телефон");
            txtPosition.Text = SafeGetValue(row, "Должность");
        }

        private string SafeGetValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
                return "";

            return row.Cells[columnName].Value.ToString();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Меню Меню = new Меню();
            Меню.Show();
        }

        private void label7_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        Point lastPoint;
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

        private void label1_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}