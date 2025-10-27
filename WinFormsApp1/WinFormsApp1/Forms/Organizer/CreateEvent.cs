using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using Google.Protobuf.Compiler;

namespace Assingment_SDAM.Forms
{
    public partial class CreateEvent : Form
    {
        private Person person;
        private Form form;
        public CreateEvent(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string eventname = event_name.Text;
            string eventorganizer = event_organizer.Text;
            string eventlocation = eventLocation.Text;
            DateTime eventtime = event_time.Value;
            DateTime eventdeadline = event_deadline.Value;
            Decimal numparticipants = number_participants.Value;

            //MessageBox.Show($"The name: {eventname}\nThe organizer: {eventorganizer}\nThe location: {eventLocation}\nThe time: {eventtime}\nThe deadline: {eventdeadline}\n The no.of participants: {numparticipants}");
            EventController controller = new EventController();
            controller.SaveEvent(eventname, eventorganizer, eventlocation, eventtime, eventdeadline, numparticipants, person, this);




        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void CreateEvent_Load(object sender, EventArgs e)
        {
            event_organizer.Text = person.Name;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OrganizerDashboard organizerDashboardForm = new OrganizerDashboard(person, form);

            organizerDashboardForm.Show();

            this.Hide();
        }
    }
}
