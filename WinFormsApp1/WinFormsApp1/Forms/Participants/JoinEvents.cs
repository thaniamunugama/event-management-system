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

    public partial class JoinEvents : Form
    {
        private Person person;
        private Form form;
        private int selectedeventid;
        private string organizerName;
        private string eventName;
        private int eventID;
        private int participantID;
        public JoinEvents(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void JoinEvents_Load(object sender, EventArgs e)
        {
            ParticipantController p1 = new ParticipantController();
            p1.displayAllevents(dataGridView1);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];


                selectedeventid = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);

                organizerName = selectedRow.Cells["Event_Organizer"].Value.ToString();
                eventName = selectedRow.Cells["Event_Name"].Value.ToString();


                MessageBox.Show("Selected Event ID: " + selectedeventid.ToString());
                MessageBox.Show("Selected Event organizer: " + organizerName.ToString());
                MessageBox.Show("Selected Event name: " + eventName.ToString());


            }
        }

        private void joineventbtn_Click(object sender, EventArgs e)
        {
            ParticipantController p1 = new ParticipantController();

            p1.JoinEvents(person, selectedeventid, eventName, organizerName);


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ParticipantController participantController = new ParticipantController();

            participantController.leavetheEvent(eventID, participantID);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ParticipantDashboard participantDashboard = new ParticipantDashboard(person, this);
            participantDashboard.Show();
            this.Hide();
        }
    }
}
