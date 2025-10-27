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
    public partial class OrganizerDashboard : Form
    {
        private Person person;
        private Form form;
        private int selectedeventid;
        public OrganizerDashboard(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateEvent createEvent = new CreateEvent(person, form);
            createEvent.Show();
            this.Hide();
        }

        private void OrganizerDashboard_Load(object sender, EventArgs e)
        {
            OrganizerController con = new OrganizerController();
            con.DisplayUsermadeEvents(organizerdatagrid, person);


        }

        private void button6_Click(object sender, EventArgs e)
        {
            //OrganizerDashboard organizerDashboardForm = new OrganizerDashboard(person, form);

            ////show the register form
            //organizerDashboardForm.Show();

            ////hide the login form
            //this.Hide();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DeleteEvent deleteEventForm = new DeleteEvent(person, this);

            //show the register form
            deleteEventForm.Show();

            //hide the login form
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedeventid != 0)
            {
                EditEvents editEvents = new EditEvents(person, this, selectedeventid);
                editEvents.Show();
                this.Hide();
            }
        }

        private void organizerdatagrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = organizerdatagrid.Rows[e.RowIndex];


                selectedeventid = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);  // Replace "EventID" with the actual column name or index


                MessageBox.Show("Selected Event ID: " + selectedeventid.ToString());


            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        //private void button1_Click(object sender, EventArgs e)
        //{

        //}

        //private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    Login login = new Login();
        //    login.Show();
        //    this.Hide();

        //}

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OrganizerDashboard organizerDashboard = new OrganizerDashboard(person, form);
            organizerDashboard.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();

        }
    }
}
