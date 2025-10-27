using Assingment_SDAM.Forms.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1;

namespace Assingment_SDAM.Forms
{
    public partial class AdminDashboard : Form
    {
        private Person person;
        private Form form;
        public AdminDashboard(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            UserAdminController a1 = new UserAdminController();
            a1.DisplayAllEvents(dataGridView1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EventManagement eventManagement = new EventManagement(person, this);
            eventManagement.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {




        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }


        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(person, form);
            adminDashboard.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            userManagement um = new userManagement(person, this);
            this.Hide();
            um.Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ViewDatabase vd = new ViewDatabase(person, form);
            this.Hide();
            vd.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(person, form);
            adminDashboard.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
