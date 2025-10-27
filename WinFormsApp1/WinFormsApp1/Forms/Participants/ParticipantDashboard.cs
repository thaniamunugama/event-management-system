using Assingment_SDAM.Forms.Participants;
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
    public partial class ParticipantDashboard : Form
    {


        private Person person;
        private Form form;
        private int eventID;
        private int participantID;


        public ParticipantDashboard(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            JoinEvents joinEvents = new JoinEvents(person, this);
            joinEvents.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];


                //selectedeventid = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);

                eventID = Convert.ToInt32(selectedRow.Cells["Event_ID"].Value);
                participantID = Convert.ToInt32(selectedRow.Cells["Participant_ID"].Value);


                MessageBox.Show("Selected Event ID: " + eventID.ToString());
                MessageBox.Show("Selected Event Participant ID: " + participantID.ToString());



            }
        }

        private void ParticipantDashboard_Load(object sender, EventArgs e)
        {
            ParticipantController controller = new ParticipantController();
            controller.DisplayJoinedEvents(person, dataGridView1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ParticipantController participantController = new ParticipantController();
            participantController.leavetheEvent(eventID, participantID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ViewEventsParticipants viewEventsParticipants = new ViewEventsParticipants(person, this);
            viewEventsParticipants.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ParticipantDashboard participantDashboard = new ParticipantDashboard(person, this);
            participantDashboard.Show();
            this.Hide();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ParticipantDashboard participantDashboard = new ParticipantDashboard(person, this);
            participantDashboard.Show();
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
