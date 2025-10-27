using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment_SDAM
{
    internal class EventController
    {
        private Event e1 = new Event();

        public void SaveEvent(string eventname, string organizer, string location, DateTime date, DateTime deadline, decimal participants,Person person, Form form) 
        { 
            e1= new Event(eventname, organizer,location,date,deadline,participants);
           bool validate = e1.ValidateEventData(e1);
            if (validate)
            {
                e1.SaveEvent(e1);
                MessageBox.Show($"The name: {e1.EventName}\nThe organizer: {e1.Organizer}\nThe location: {e1.Location}\nThe time: {e1.Date}\nThe deadline: {e1.Deadline}\n The no.of participants: {e1.Participants}");

                OrganizerDashboard o1 = new OrganizerDashboard(person, form);
                o1.Show();
                form.Hide();
            }

        }
        public void updateEvents(int eventId, string newEventName, DateTime newEventTime, string newEventLocation, DateTime newEventDeadline, decimal newParticipants,Person person,Form form)
        {
            e1.EditEvent(eventId, newEventName, newEventTime, newEventLocation, newEventDeadline, newParticipants);
            bool validate = e1.ValidateEventData(e1);
            if (validate)
            {
                MessageBox.Show("event updated sucessfully daddy!");

                OrganizerDashboard o1 = new OrganizerDashboard(person, form);
                o1.Show();
                form.Hide();
            }
        }
        public void DeleteEvents(int eventId,Person person, Form form)
        {
            e1.DeleteEvent(eventId);


        }
        public void DisplayTheEvents(DataGridView data)
        {
            e1.LoadEvents(data);
        }
        public void KickUserFromEvent(int id ,DataGridView data)
        {
            e1.RemoveParticipant(id, data);
        }
    }
}
