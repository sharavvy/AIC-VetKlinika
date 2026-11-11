using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Животные : Form
    {
        private MySqlDataAdapter adapter;
        private DataTable dt;

        public Животные()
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
                    DataTable dtOwners = new DataTable();
                    // Снова берем ID и текст
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        @"SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name, '')) AS display 
                          FROM clients ORDER BY last_name", conn))
                        da.Fill(dtOwners);

                    cmbOwner.DataSource = dtOwners;
                    cmbOwner.DisplayMember = "display"; // Показываем ФИО
                    cmbOwner.ValueMember = "id";        // А внутри прячем ID
                    cmbOwner.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке владельцев: " + ex.Message);
                }
            }
        }

        private void LoadData()
        {
            // Используем JOIN, чтобы показать ФИО владельца вместо числа
            string query = @"SELECT a.id, 
                                    CONCAT(c.last_name, ' ', c.first_name) AS 'Владелец',
                                    a.nickname AS 'Кличка',
                                    a.species AS 'Вид',
                                    a.breed AS 'Порода',
                                    a.age AS 'Возраст',
                                    a.gender AS 'Пол',
                                    a.owner AS owner_id
                             FROM animals a
                             LEFT JOIN clients c ON a.owner = c.id";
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
                if (dataGridView1.Columns["owner_id"] != null) dataGridView1.Columns["owner_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbOwner.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите владельца.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "INSERT INTO animals (owner, nickname, species, breed, age, gender) " +
                           "VALUES (@owner, @nickname, @species, @breed, @age, @gender)";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    // Отправляем ID (число)
                    cmd.Parameters.AddWithValue("@owner", Convert.ToInt32(cmbOwner.SelectedValue));
                    cmd.Parameters.AddWithValue("@nickname", txtNickname.Text);
                    cmd.Parameters.AddWithValue("@species", txtSpecies.Text);
                    cmd.Parameters.AddWithValue("@breed", txtBreed.Text);

                    int age;
                    if (int.TryParse(txtAge.Text, out age))
                        cmd.Parameters.AddWithValue("@age", age);
                    else
                        cmd.Parameters.AddWithValue("@age", DBNull.Value);

                    cmd.Parameters.AddWithValue("@gender", txtGender.Text);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Животное успешно добавлено!");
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
                MessageBox.Show("Выберите животное в таблице для изменения.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idCell = dataGridView1.CurrentRow.Cells["id"].Value;
            if (idCell == null || idCell == DBNull.Value) return;
            int id = Convert.ToInt32(idCell);

            if (cmbOwner.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите владельца.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "UPDATE animals SET owner=@owner, nickname=@nickname, " +
                           "species=@species, breed=@breed, age=@age, gender=@gender WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@owner", Convert.ToInt32(cmbOwner.SelectedValue));
                    cmd.Parameters.AddWithValue("@nickname", (object)txtNickname.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@species", (object)txtSpecies.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@breed", (object)txtBreed.Text ?? DBNull.Value);

                    int age;
                    if (int.TryParse(txtAge.Text, out age))
                        cmd.Parameters.AddWithValue("@age", age);
                    else
                        cmd.Parameters.AddWithValue("@age", DBNull.Value);

                    cmd.Parameters.AddWithValue("@gender", (object)txtGender.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dataGridView1.CurrentRow == null) return;
            if (MessageBox.Show("Удалить выбранное животное?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            string connString = "Server=localhost;Database=modelirofanieproject;Uid=root;Pwd=;";
            string query = "DELETE FROM animals WHERE id=@id";

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Животное удалено!");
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
            cmbOwner.SelectedIndex = -1;
            txtNickname.Clear();
            txtSpecies.Clear();
            txtBreed.Clear();
            txtAge.Clear();
            txtGender.Clear();
            cmbOwner.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Автоматически выбираем нужного клиента в списке по его скрытому ID
            if (row.Cells["owner_id"].Value != DBNull.Value)
                cmbOwner.SelectedValue = row.Cells["owner_id"].Value;
            else
                cmbOwner.SelectedIndex = -1;

            txtNickname.Text = SafeGetValue(row, "Кличка");
            txtSpecies.Text = SafeGetValue(row, "Вид");
            txtBreed.Text = SafeGetValue(row, "Порода");
            txtAge.Text = SafeGetValue(row, "Возраст");
            txtGender.Text = SafeGetValue(row, "Пол");
        }

        private string SafeGetValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
                return "";
            return row.Cells[columnName].Value.ToString();
        }

        private void btnSaveTable_Click(object sender, EventArgs e)
        {
            if (adapter == null || dt == null) return;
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
        private void label8_Click(object sender, EventArgs e) { Application.Exit(); }

        Point lastPoint;
        private void Животные_MouseDown(object sender, MouseEventArgs e) { lastPoint = new Point(e.X, e.Y); }
        private void Животные_MouseMove(object sender, MouseEventArgs e)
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
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Животные_Load(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}