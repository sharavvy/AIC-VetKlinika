using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Меню : Form
    {
        public Меню()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Приём Приём = new Приём();
            Приём.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Клиенты Клиенты = new Клиенты();
            Клиенты.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Врачи Врачи = new Врачи();
            Врачи.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Животные Животные = new Животные();
            Животные.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Услуги Услуги = new Услуги();
            Услуги.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            медКарты медКарты = new медКарты();
            медКарты.Show();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        Point lastPoint;
        private void Меню_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void Меню_MouseMove(object sender, MouseEventArgs e)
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

        private void Меню_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
