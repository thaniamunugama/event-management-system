using Assingment_SDAM.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1;
using MySql.Data.MySqlClient;


namespace Assingment_SDAM
{
    internal class Oraganizer : Person
    {
        string connectionString = "Server=127.0.0.1;Database=event-management;User ID=root;Password=;";

        public Oraganizer(string name, string email, string password, string role, string tele_) : base(name, email, password, role, tele_) { }

        public Oraganizer() { }

        public Oraganizer(string name, string password, string role) : base(name, password, role) { }

        public override void Register(Person person, Form form)
        {
            person.savedata(person, "organizer");
           

        }
        public override void Login(Person person, Form form)
        {
            

            // Check if the organizer exists in the 'organizer' table
            if (person.authenticateuser(person, "organizer"))
            {
                MessageBox.Show("Organizer login successful!");
                OrganizerDashboard dashboard = new OrganizerDashboard(person, form); // Open Organizer Dashboard
                dashboard.Show();
                form.Hide(); // Hide the login form
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }

        }
        public void LoadOrganizerMadeEvents(DataGridView data, Person person)
        {


            string query = $"SELECT * FROM event_table WHERE Event_Organizer = '{person.Name}' ORDER BY Event_Organizer";


            DataTable dataTable = new DataTable();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    connection.Open();


                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                    {

                        adapter.Fill(dataTable);
                    }


                    data.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


    }
    

}
