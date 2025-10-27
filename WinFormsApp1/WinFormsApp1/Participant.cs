using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1;
using Microsoft.VisualBasic.ApplicationServices;

namespace Assingment_SDAM
{
    internal class Participant : Person
    {
        public Participant(string name, string email, string password, string role, string tele_) : base(name, email, password, role,tele_) { }
        public Participant(string name, string password, string role) : base(name, password, role) { }
        public Participant() { }
        string connectionString = "Server=127.0.0.1;Database=event-management;User ID=root;Password=;";

        public override void Register(Person person, Form form)
        {
            
            person.savedata(person, "participant");
            ParticipantDashboard p1 = new ParticipantDashboard(person, form);

            p1.Show();
            form.Hide();
        }
        public override void Login(Person person, Form form)
        {
           

            // Check if the admin exists in the 'admin' table
            if (person.authenticateuser(person, "participant"))
            {
                MessageBox.Show("Participant login successful!");
                ParticipantDashboard dashboard = new ParticipantDashboard(person, form); // Open Participant Dashboard
                dashboard.Show();
                form.Hide(); // Hide the login form
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }

        }
        public int GetParticipantIdByUsername(Person person)
        {
            MessageBox.Show(person.Name);
            string query = "SELECT Participant_ID  FROM participant WHERE Username = @Username";

            int userId = -1;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        //error
                        command.Parameters.AddWithValue("@Username", person.Name);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = reader.GetInt32(0);
                            }
                            else
                            {
                                MessageBox.Show("User not found.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }

            return userId;
        }
        public void DisplayJoinedEventsParticipant(Person person, DataGridView data)
        {
            int userId = GetParticipantIdByUsername(person); // Fetch the Participant ID using the username
            string query = "SELECT * FROM eventtable_participants WHERE Participant_ID = @id";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Create a MySqlCommand to execute the query with the parameter
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Add the parameter to the query
                    command.Parameters.AddWithValue("@id", userId);

                    // Create a data adapter
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);

                    // Create a DataTable to hold the data
                    DataTable eventTable = new DataTable();

                    // Fill the DataTable with data from the database
                    adapter.Fill(eventTable);

                    // Bind the DataTable to the DataGridView
                    data.DataSource = eventTable;
                }

                // Connection will automatically be closed when exiting the 'using' block
            }
        }
        public void DeleteUser(int eventId, int participantID)
        {

            string query = "DELETE FROM  eventtable_participants WHERE Event_ID = @EventID AND Participant_ID = @PID";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@EventID", eventId);
                        command.Parameters.AddWithValue("@PID", participantID);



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

        public int GetOrganizerID(Event ceremony)
        {
            int organizerID = -1;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT Organizer_ID FROM organizer WHERE Username = @Username";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Username", ceremony.Organizer);

                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        organizerID = reader.GetInt32("Organizer_ID");  // Assuming your ID column is of type INT
                    }
                }
            }

            return organizerID;  // Return the ID or -1 if not found
        }
        
        public void JoinUsertoEvent(Person person, Event ceremony)
        {
            // Assuming the method GetParticipantIdByUsername accepts a username as a string and returns the participant ID
            int userId = GetParticipantIdByUsername(person);

            // Assuming the method GetOrganizerIdByUsername accepts an organizer name and returns the organizer ID
            int organizerId = GetOrganizerID(ceremony);

            string query = "INSERT INTO eventtable_participants (Organizer_ID,Organizer_Name,Event_ID,Event_Name,Participant_ID,Participant_Name) " +
                           "VALUES (@Organizerid,@Organizername, @eventid,@eventname, @participantid, @participantname )";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Adding parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@eventid", ceremony.Eventid);
                        command.Parameters.AddWithValue("@participantid", userId);
                        command.Parameters.AddWithValue("@eventname", ceremony.EventName);
                        command.Parameters.AddWithValue("@participantname", person.Name);
                        command.Parameters.AddWithValue("@Organizerid", organizerId);
                        command.Parameters.AddWithValue("@Organizername", ceremony.Organizer);

                        // Execute the query
                        int rowsAffected = command.ExecuteNonQuery();

                        // Show success message if rows were inserted
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Event added to the event_participant table.");
                        }
                        else
                        {
                            MessageBox.Show("No rows were affected. Please check your data.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Display any errors that occur
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    // Close the connection
                    connection.Close();
                }
            }
        }

        public bool HasParticipantJoined(string selectedEventName, int selectedEventId, Person person)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Query to check if the participant has joined the event by name and ID
                    string query = $"SELECT COUNT(*) FROM eventtable_participants WHERE Participant_Name = @UserId AND Event_Id = @EventId";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@UserId", person.Name);
                        cmd.Parameters.AddWithValue("@EventId", selectedEventId); // Add event ID to the query

                        connection.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        connection.Close();

                        // Return true if the participant count is greater than 0
                        return count > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"An error occurred while checking participant status: {ex.Message}");
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An unexpected error occurred: {ex.Message}");
                    return false;
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close(); // Ensure the connection is closed in case of an error
                    }
                }
            }
        }


    }



}

