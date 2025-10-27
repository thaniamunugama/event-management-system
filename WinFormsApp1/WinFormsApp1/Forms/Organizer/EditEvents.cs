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
using WinFormsApp1;

namespace Assingment_SDAM.Forms
{
    public partial class EditEvents : Form
    {
        private Person person;
        private Form form;
        private int selectedeventid;
        public EditEvents(Person person, Form form, int selectedeventid)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
            this.selectedeventid = selectedeventid;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string eventname = eventname_editevent.Text;
            string eventlocation = location_editevent.Text;
            DateTime eventdate = eventdate_editevent.Value;
            DateTime eventdeadline = eventdeadline_editevent.Value;
            decimal numparticipants = Convert.ToDecimal(numparticipants_editevent.Value);

            EventController eventcontroller = new EventController();
            eventcontroller.updateEvents(selectedeventid, eventname, eventdate, eventlocation, eventdeadline, numparticipants, person, this);



        }

        private void button3_Click(object sender, EventArgs e)
        {
            OrganizerDashboard organizerDashboardForm = new OrganizerDashboard(person, form);
            organizerDashboardForm.Show();
            this.Hide();
        }

        private void EditEvents_Load(object sender, EventArgs e)
        {
            organizername_editevent.Text = person.Name;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EventController eventcontroller = new EventController();
            eventcontroller.DeleteEvents(selectedeventid, person, this);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OrganizerDashboard organizerDashboardForm = new OrganizerDashboard(person, form);
            organizerDashboardForm.Show();
            this.Hide();
        }
    }
}
