using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1;

namespace Assingment_SDAM
{
    internal class UserAdmin:Person
    {
        string connectionString = "Server=127.0.0.1;Database=event-management;User ID=root;Password=;";

        public UserAdmin(string name, string email, string password, string role, string tele_) : base(name, email, password, role, tele_) { }
        
        public UserAdmin() { }
        public UserAdmin(string name, string password, string role) : base(name, password, role) { }

        public override void Register(Person person, Form form)
        {
            person.savedata(person, "admin");
            

        }
        public override void Login(Person person, Form form)
        {

            // Check if the organizer exists in the 'organizer' table
            if (person.authenticateuser(person, "admin"))
            {
                MessageBox.Show("Admin login successful!");
                AdminDashboard dashboard = new AdminDashboard(person, form); // Open Organizer Dashboard
                dashboard.Show();
                form.Hide(); // Hide the login form
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }

        }

        public void DisplayParticipants(DataGridView data)
        {
            // Create a new connection object
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Define the query to retrieve data
                    string query = "SELECT * FROM participant";

                    // Create a MySqlDataAdapter
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(query, connection);

                    // Create a DataTable to hold the data
                    DataTable dataTable = new DataTable();

                    // Fill the DataTable with data
                    dataAdapter.Fill(dataTable);

                    // Bind the DataTable to the DataGridView
                    data.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        public void GetOrganizers(DataGridView data)
        {
            // Create a new connection object
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Define the query to retrieve data
                    string query = "SELECT * FROM organizer";

                    // Create a MySqlDataAdapter
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(query, connection);

                    // Create a DataTable to hold the data
                    DataTable dataTable = new DataTable();

                    // Fill the DataTable with data
                    dataAdapter.Fill(dataTable);

                    // Bind the DataTable to the DataGridView
                    data.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        public void DeleteParticipant(int participantId)
        {
            string delUserquery = "DELETE FROM participant WHERE Participant_ID = @Id";
            string delParticipantFromEvent = "DELETE FROM eventtable_participants WHERE Participant_ID = @Id";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(delUserquery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", participantId);
                        int affectedRow = command.ExecuteNonQuery();
                        if (affectedRow > 0)
                        {
                            MessageBox.Show("User sucessfully Deleted!", "Deletion Sucessful!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            MessageBox.Show($"No participant found with ID {participantId}.");
                        }

                    }
                    using (MySqlCommand command = new MySqlCommand(delParticipantFromEvent, connection))
                    {
                        command.Parameters.AddWithValue("@Id", participantId);
                        int affectedRow = command.ExecuteNonQuery();
                        if (affectedRow > 0)
                        {
                            MessageBox.Show("User sucessfully Deleted! from the Event ", "Deletion Sucessful!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            MessageBox.Show($"No participant found with ID {participantId}.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    connection.Close();
                }

            }
        }
        public void DeleteOrganizer(int OrganizerId)
        {
            // Get the organizer's name using the method you created
            string name = GetOrganizerName(OrganizerId);

            // Define the queries to delete the organizer, their events, and their participants from the event
            string delUserQuery = "DELETE FROM organizer WHERE Organizer_ID = @Id";
            string delEventParticipantsQuery = "DELETE FROM eventtable_participants WHERE Organizer_ID = @Id";
            string delEventQuery = "DELETE FROM event_table WHERE Event_Organizer = @OrganizerName";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (MySqlCommand command = new MySqlCommand())
                    {
                        command.Connection = connection;
                        command.Transaction = transaction;

                        // Delete from the 'organizer' table
                        command.CommandText = delUserQuery;
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", OrganizerId);
                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show("Organizer successfully deleted!", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"No organizer found with ID {OrganizerId}.");
                            return; // If the organizer is not found, there's no need to delete the related data.
                        }

                        // Delete related events from the 'event_table'
                        command.CommandText = delEventQuery;
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@OrganizerName", name);
                        affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show("Organizer's events successfully deleted!", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"No events found for organizer '{name}'.");
                        }

                        // Delete participants from the events organized by the organizer
                        command.CommandText = delEventParticipantsQuery;
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", OrganizerId);
                        affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show("Organizer's event participants successfully deleted!", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"No participants found for events organized by organizer ID {OrganizerId}.");
                        }
                    }

                    // Commit transaction if all operations succeed
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    try
                    {
                        // Roll back the transaction in case of any error
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        MessageBox.Show($"Rollback error: {rollbackEx.Message}", "Rollback Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        public string GetOrganizerName(int id)
        {
            string name = null;  // Initialize with null in case no result is found

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT Username FROM organizer WHERE Organizer_ID = @id";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", id);

                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        name = reader["Username"].ToString();  // Access the "Username" column
                    }
                }
            }

            return name ?? "Name not found";  // Return a default message if no name is found
        }
        public void ShowParticipantsofEvents(int eventId, string organizerName, DataGridView datagrid)
        {
            string query = "SELECT * FROM eventtable_participants WHERE Event_ID = @ID AND Organizer_Name = @name";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Create MySqlCommand to use parameters
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Add parameters
                    command.Parameters.AddWithValue("@ID", eventId);
                    command.Parameters.AddWithValue("@name", organizerName);

                    // Create data adapter using the command
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(command);

                    DataTable dataTable = new DataTable();

                    // Fill the DataTable
                    dataAdapter.Fill(dataTable);

                    // Bind the DataTable to the DataGridView
                    datagrid.DataSource = dataTable;
                }
            }
        }

    }
}
