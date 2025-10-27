using Google.Protobuf.Compiler;
using Microsoft.Extensions.Logging;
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
    public partial class DeleteEvent : Form
    {
        private Person person;
        private Form form;
        private int selectedeventid;
        public DeleteEvent(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            EventController eventController = new EventController();
            eventController.DeleteEvents(selectedeventid, person, this);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];


                selectedeventid = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);


                MessageBox.Show("Selected Event ID: " + selectedeventid.ToString());


            }
        }

        private void DeleteEvent_Load(object sender, EventArgs e)
        {

            OrganizerController con = new OrganizerController();
            con.DisplayUsermadeEvents(dataGridView1, person);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            EditEvents editEvents = new EditEvents(person, this, selectedeventid);
            editEvents.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OrganizerDashboard organizerDashboard = new OrganizerDashboard(person, this);
            organizerDashboard.Show();
            this.Hide();
        }
    }
}
