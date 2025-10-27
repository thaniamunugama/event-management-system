using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment_SDAM
{
    internal class OrganizerController
    {
        private Oraganizer organizer = new Oraganizer();
        

        public OrganizerController() { }

        public void Login(string username, string password, string role, Form form)
        {
            Person organizer = new Oraganizer(username, role, password);
            organizer.Login(organizer, form);
            bool validatedata = organizer.ValidateData();
            if (validatedata)
            {
                OrganizerDashboard o1  = new OrganizerDashboard(organizer,form);
                o1.Show();
                form.Hide();
            }
        }

        public void Register(string name, string email, string password, string role, string tele_, Form form)
        {
            Person organizer = new Oraganizer(name, email, password, role, tele_);
            organizer.Register(organizer, form);
            bool validatedata = organizer.ValidateData();
            if (validatedata)
            {
                OrganizerDashboard o1 = new OrganizerDashboard(organizer, form);
                o1.Show();
                form.Hide();
            }
        }
        public void DisplayUsermadeEvents(DataGridView data, Person person)
        {
            organizer.LoadOrganizerMadeEvents(data, person);    
        }

    }
}
