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
    public partial class EventManagement : Form
    {
        private Person person;
        private Form form;
        private int eventid;
        private string organizername;
        private int participantid;
        private string participantName;
        public EventManagement(Person person, Form form)
        {
            InitializeComponent();
            this.form = form;
            this.person = person;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];


                eventid = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);
                organizername = selectedRow.Cells["Event_Organizer"].Value.ToString();



                MessageBox.Show("Selected Event ID: " + eventid.ToString());
                MessageBox.Show("Selected Event ID: " + organizername.ToString());


            }

        }

        private void EventManagement_Load(object sender, EventArgs e)
        {
            UserAdminController a1 = new UserAdminController();
            a1.DisplayAllEvents(dataGridView1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ViewEventsAdmin viewEventsAdmin = new ViewEventsAdmin(person, form, eventid, organizername, participantid, participantName);
            viewEventsAdmin.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            EventController eventcontroller = new EventController();
            eventcontroller.DeleteEvents(eventid, person, this);
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(person, this);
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
