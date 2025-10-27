 using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1;
using System.Data;

namespace Assingment_SDAM
{
    public class Event
    {
        string connectionString = "Server=127.0.0.1;Database=event-management;User ID=root;Password=;";
        private int eventid;
        public int Eventid
        {
            get { return eventid; }
            set { eventid = value; }
        }
        private string eventname;
        
        public string EventName
        { 
            get { return eventname; }
            set { eventname = value; }
        }
        private string organizer;

        public string Organizer
        {
            get { return organizer; }
            set { organizer = value; }
        }
        private string location;
        public string Location
        {
            get { return location; }
            set { location = value; }
        }
        private DateTime date;
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }
        private DateTime deadline;

        public DateTime Deadline
        {
            get { return deadline; }
            set { deadline = value; }
        }
        private decimal participants;
        public decimal Participants
        {
            get { return participants; }
            set { participants = value; }
        }
        public Event() { }
        public Event( string eventname, string organizer,string location ,DateTime date, DateTime deadline, decimal participants)
        {
            //this.eventid = eventid;
            this.eventname = eventname;
            this.location = location;
            this.organizer = organizer;
            this.date = date;
            this.deadline = deadline;
            this.participants = participants;

        }
        public Event(int eventid, string eventname, string organizer)
        {
            this.eventid = eventid; ;
            this.eventname = eventname;
            this.organizer = organizer;
        }

        //public void SaveEvent(Event ceremony)
        //{
        //    Database database = new Database();
        //    database.SaveEvent(ceremony);

        //}

        //this is to validate event data 
        public bool ValidateEventData(Event ceremony)
        {
            if (string.IsNullOrWhiteSpace(ceremony.EventName))
            {
                MessageBox.Show("Event Name is required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ceremony.location))
            {
                MessageBox.Show("Event Location is required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ceremony.Organizer))
            {
                MessageBox.Show("Event Organizer is required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (ceremony.date <= DateTime.Now)
            {
                MessageBox.Show("Event Date must be in the future", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (ceremony.Deadline >= ceremony.date || ceremony.Deadline <= DateTime.Now)
            {
                MessageBox.Show("Event Deadline must be before the event date and in the future", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (ceremony.Participants <= 0)
            {
                MessageBox.Show("Number of participants must be greater than 0", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        //this is the method to save event
        public void SaveEvent(Event ceremony)
        {
            

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();


                    string query = "INSERT INTO event_table (Event_ID, Event_Name,Event_Organizer, Event_Location, Event_Time,  Event_Deadline, Num_participants) VALUES (@EventId, @EventName,@EventOrganizer, @EventLocation,  @Time,  @EventDeadline, @NParticipants)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EventId", ceremony.Eventid);
                        command.Parameters.AddWithValue("@EventName", ceremony.EventName);
                        command.Parameters.AddWithValue("@EventOrganizer", ceremony.Organizer);
                        command.Parameters.AddWithValue("@EventLocation", ceremony.Location);
                        command.Parameters.AddWithValue("@Time", ceremony.Date); // Fixed the parameter name to match property
                        command.Parameters.AddWithValue("@EventDeadline", ceremony.Deadline);
                        command.Parameters.AddWithValue("@NParticipants", ceremony.Participants);

                        int rowsAffected = command.ExecuteNonQuery();
                        Console.WriteLine("Rows affected: " + rowsAffected);
                    }
                    MessageBox.Show("Creating the event was successful");
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        //method to edit event
        public void EditEvent(int eventId, string newEventName, DateTime newEventTime, string newEventLocation, DateTime newEventDeadline, decimal newParticipants)
        {
            string query = "UPDATE event_table SET Event_Name = @NewEventName, Event_Time = @NewEventTime, Event_Location = @NewEventLocation, Event_Deadline=@NewEventDeadline, Num_participants=@NewParticipants WHERE Event_ID = @EventID";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@NewEventName", newEventName);
                        command.Parameters.AddWithValue("@NewEventTime", newEventTime);
                        command.Parameters.AddWithValue("@NewEventLocation", newEventLocation);
                        command.Parameters.AddWithValue("@NewEventDeadline", newEventDeadline);
                        command.Parameters.AddWithValue("@NewParticipants", newParticipants);
                        command.Parameters.AddWithValue("@EventID", eventId);


                        int rowsAffected = command.ExecuteNonQuery();

                        // Check if the event was successfully updated
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Event updated successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Event not found or unable to update.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Display error message if something goes wrong
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        //this is the method to delete event
        public void DeleteEvent(int eventId)
        {

            string query = "DELETE FROM event_table WHERE Event_ID = @EventID";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@EventID", eventId);


                        int rowsAffected = command.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Event deleted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Event not found or unable to delete.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        //this is the method to load events
        public void LoadEvents(DataGridView data)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    // Open the connection to the database
                    connection.Open();

                    // Define the SQL query to retrieve all events
                    string query = "SELECT * FROM event_Table"; // Replace 'Event' with your actual table name

                    // Create a data adapter
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);

                    // Create a DataTable to hold the data
                    DataTable eventTable = new DataTable();

                    // Fill the DataTable with data from the database
                    adapter.Fill(eventTable);

                    // Bind the DataTable to the DataGridView
                    data.DataSource = eventTable;

                    // Close the connection (not strictly necessary because of the 'using' block)
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                // Display any errors that occur
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        public void RemoveParticipant(int participantid, DataGridView datagrid)
        {
            string deleteQuery = "DELETE FROM eventtable_participants WHERE Participant_ID = @ID";
            string selectQuery = "SELECT * FROM eventtable_participants"; // For refreshing DataGridView after deletion

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Execute the delete query
                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    // Add parameter for participant ID
                    command.Parameters.AddWithValue("@ID", participantid);

                    // Execute the delete command
                    int rowsAffected = command.ExecuteNonQuery();

                    // Check if a row was deleted
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Participant with ID {participantid} has been removed.");

                        // Refresh the DataGridView to show updated participants list
                        using (MySqlDataAdapter dataAdapter = new MySqlDataAdapter(selectQuery, connection))
                        {
                            DataTable dataTable = new DataTable();
                            dataAdapter.Fill(dataTable);
                            datagrid.DataSource = dataTable;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"No participant found with ID {participantid}.");
                    }
                }
            }
        }
    }

}
