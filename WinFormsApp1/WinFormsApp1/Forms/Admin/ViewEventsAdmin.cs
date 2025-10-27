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
    public partial class ViewEventsAdmin : Form
    {
        private Person person;
        private Form form;
        private int eventid;
        private string organizername;
        private int participantid;
        private string participantName;
        public ViewEventsAdmin(Person person, Form form, int eventid, string organizername, int participantid, string participantName)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
            this.eventid = eventid;
            this.organizername = organizername;
            this.participantid = participantid;
            this.participantName = participantName;
        }

        private void ViewEventsAdmin_Load(object sender, EventArgs e)
        {
            UserAdminController u1 = new UserAdminController();
            u1.DisplayParticipantJoinnedEvents(eventid, organizername, dataGridView1);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];


                participantid = Convert.ToInt32(selectedRow.Cells["Participant_ID"].Value);

                participantName = selectedRow.Cells["Participant_Name"].Value.ToString();


                MessageBox.Show("Selected Participant ID: " + participantid.ToString());
                MessageBox.Show("Selected Participant Name: " + participantName.ToString());


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserAdminController controller = new UserAdminController();
            controller.RemoveParticipant(participantid, dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EventManagement eventManagement = new EventManagement(person, form);
            eventManagement.Show();
            this.Hide();
        }
    }
}
