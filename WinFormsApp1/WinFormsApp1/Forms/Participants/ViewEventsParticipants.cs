using Google.Protobuf.Compiler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assingment_SDAM.Forms.Participants
{
    public partial class ViewEventsParticipants : Form
    {
        private Person person;
        private Form form;
        public ViewEventsParticipants(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
        }

        private void ViewEventsParticipants_Load(object sender, EventArgs e)
        {
            UserAdminController a1 = new UserAdminController();
            a1.DisplayAllEvents(dataGridView1);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ParticipantDashboard participantDashboard = new ParticipantDashboard(person, this);
            participantDashboard.Show();
            this.Hide();
        }
    }
}
