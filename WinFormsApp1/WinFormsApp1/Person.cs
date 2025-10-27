using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace Assingment_SDAM
{
    public abstract class Person : PersonInterface
    {
        string connectionString = "Server=127.0.0.1;Database=event-management;User ID=root;Password=;";

        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private string email;
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        private string password;

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private string role;

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        private string tele_number;

        public string TeleNumber
        {
            get { return tele_number; }
            set { tele_number = value; }

        }

        public Person(string name, string email, string password, string role, string tele_)
        {
            this.name = name;//Assinging names for fields
            this.email = email;
            this.password = password;
            this.role = role;
            this.tele_number = tele_;
        }
        public Person(string name, string role, string password)
        {
            this.name=name;
            this.password=password;
            this.role = role;
        }
        public Person() { }







        //Methods
        public abstract void Register(Person person, Form form);
        public abstract void Login(Person person, Form form);
        public bool ValidateData()
        {
            if (Validateusername() && Validateemail() && Validatephone() && validatePassword())
            {

                return true;
            }
            else
            {

                return false;
            }
        }

        public bool Validateusername()
        {
            // Updated validation logic
            if (!string.IsNullOrWhiteSpace(Name) && (Name.Length >= 3 && Name.Length <= 30) && Name.All(c => char.IsLetter(c) || c == '_'))

            {
                return true;
            }
            else
            {
                MessageBox.Show("Username should contain only letters and underscores and should be greater than 3 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        public bool Validateemail()
        {
            // Updated validation logic
            if (!string.IsNullOrWhiteSpace(Email) && Email.Contains("@") && (Email.Length >= 10 && Email.Length <= 70))

            {
                return true;
            }
            else
            {
                MessageBox.Show("Email should contain '@' and should not be empty.\nAnd need to have 25 characters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool Validatephone()
        {
            // Updated validation logic
            if (tele_number.Length == 10 && tele_number.All(char.IsDigit))
            {
                return true;
            }
            else
            {
                MessageBox.Show("Invalid Phone Number! It should contain exactly 10 digits.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool validatePassword()
        {
            // Updated validation logic
            if (Password.Length >= 8 && Password.Length <= 30 && Password.All(char.IsLetterOrDigit))
            {
                return true;
            }
            else
            {
                MessageBox.Show("Invalid Password! It should be between 8 and 15 characters long and contain only letters and digits.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public void savedata(Person person, string tablename)
        {
            string query = $"INSERT INTO {tablename} (Username, Password, Email, Contact_num, Role) VALUES (@Username, @Password, @Email, @Contactnum, @Role)";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();


                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@Username", person.Name);
                        command.Parameters.AddWithValue("@Password", person.Password);
                        command.Parameters.AddWithValue("@Email", person.Email);
                        command.Parameters.AddWithValue("@Contactnum", person.TeleNumber);
                        command.Parameters.AddWithValue("@Role", person.Role);


                        int rowsAffected = command.ExecuteNonQuery();


                        MessageBox.Show($"{rowsAffected} row(s) inserted.");
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
        public bool authenticateuser(Person person, string tablename)
        {

            string query = $"SELECT * FROM {tablename} WHERE Username = @Username AND Password = @Password";


            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@Username", person.Name);
                        command.Parameters.AddWithValue("@Password", person.Password);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                return true;
                            }
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occured: " + ex.Message);
                    return false;
                }
            }
        }


        //Child classes- Override



    }
}
