using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Услуги : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;

        public Услуги()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT id, service_name AS 'Название услуги', description AS 'Описание', " +
                           "price AS 'Стоимость' FROM services";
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
            string query = "INSERT INTO services (service_name, description, price) " +
                           "VALUES (@name, @desc, @price)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@name", txtServiceName.Text);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text);

                    decimal price;
                    if (decimal.TryParse(txtPrice.Text, out price))
                        cmd.Parameters.AddWithValue("@price", price);
                    else
                        cmd.Parameters.AddWithValue("@price", 0);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Услуга успешно добавлена!");
                        LoadData();
                        txtServiceName.Clear(); txtDescription.Clear(); txtPrice.Clear();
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
                MessageBox.Show("Выберите услугу в таблице для изменения.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idCell = dataGridView1.CurrentRow.Cells["id"].Value;
            if (idCell == null || idCell == DBNull.Value)
            {
                MessageBox.Show("Не удалось определить ID услуги.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int id = Convert.ToInt32(idCell);

            if (string.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                MessageBox.Show("Название услуги не может быть пустым.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE services SET service_name=@name, description=@desc, price=@price WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@name", (object)txtServiceName.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@desc", (object)txtDescription.Text ?? DBNull.Value);

                    decimal price;
                    if (decimal.TryParse(txtPrice.Text, out price))
                        cmd.Parameters.AddWithValue("@price", price);
                    else
                        cmd.Parameters.AddWithValue("@price", 0);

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
                            MessageBox.Show("Услуга с таким ID не найдена в базе.", "Ошибка",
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
                MessageBox.Show("Выберите услугу для удаления.");
                return;
            }

            if (MessageBox.Show("Удалить выбранную услугу?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "DELETE FROM services WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Услуга удалена!");
                        LoadData();
                        txtServiceName.Clear(); txtDescription.Clear(); txtPrice.Clear();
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
            txtServiceName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtServiceName.Focus();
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

            txtServiceName.Text = SafeGetValue(row, "Название услуги");
            txtDescription.Text = SafeGetValue(row, "Описание");
            txtPrice.Text = SafeGetValue(row, "Стоимость");
        }

        private string SafeGetValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
                return "";

            return row.Cells[columnName].Value.ToString();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Меню Меню = new Меню();
            Меню.Show();
        }

        private void Услуги_Load(object sender, EventArgs e)
        {

        }

        Point lastPoint;
        private void Услуги_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void Услуги_MouseMove(object sender, MouseEventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}