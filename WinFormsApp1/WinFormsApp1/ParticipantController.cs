using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment_SDAM
{
    internal class ParticipantController
    {
        Participant participant = new Participant();

        public ParticipantController() { }

        public void Login(string username, string password, string role, Form form)
        {
            Person participant = new Participant(username, role, password);
            participant.Login(participant, form);
            bool validatedata = participant.ValidateData();
            if (validatedata)
            {
                ParticipantDashboard o1 = new ParticipantDashboard(participant, form);
                o1.Show();
                form.Hide();
            }
        }
        public void Register(string name, string email, string password, string role, string tele_, Form form)
        {
            Person participant = new Participant(name, email, password, role, tele_);
            bool validatedata = participant.ValidateData();
            if (validatedata)
            {
                participant.Register(participant, form);

            }
        }
        public void DisplayJoinedEvents(Person person, DataGridView data)
        {
            participant.DisplayJoinedEventsParticipant(person, data);
        }
        public void leavetheEvent(int eventId, int participantID)
        {
            participant.DeleteUser(eventId, participantID);
        }
        public void JoinEvents(Person person,int selectedEventId,string selectedEventname,string organizername) 
        {
            Event e1 = new Event(selectedEventId, selectedEventname, organizername);
            bool hasJoined = participant.HasParticipantJoined(selectedEventname, selectedEventId, person);
            if (hasJoined)
            {
                participant.JoinUsertoEvent(person, e1);
                MessageBox.Show($"User:{person.Name} Sucessfully Joined to the Event :{e1.EventName}");
            }
            else
            {
                MessageBox.Show("You have already joined this event", "Error");
            }
        }
        public void displayAllevents(DataGridView data)
        {
            EventController e1 = new EventController();
            e1.DisplayTheEvents(data);
        }
    }
}
