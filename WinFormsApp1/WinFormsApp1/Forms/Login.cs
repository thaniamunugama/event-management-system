using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assingment_SDAM.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


        }

        private void signin_button_Click(object sender, EventArgs e)
        {

            string name = username_login.Text;
            string password = password_login.Text;


            string role = participantradio_login.Checked ? "participant" :
                          organizerradio_login.Checked ? "organizer" :
                          adminradio_login.Checked ? "admin" : null;


            if (role == null)
            {
                MessageBox.Show("Please select a role.");
                return;
            }




            Person person;
            switch (role)
            {
                case "admin":
                    //person = new UserAdmin(name, password, role); // Create an Organizer object
                    UserAdminController controller1 = new UserAdminController();
                    controller1.Login(name, password, role, this);
                    break;
                case "organizer":
                    //person = new Oraganizer(name, placeholderEmail, password, role, placeholderTeleNumber); // Create an Organizer object
                    OrganizerController controller = new OrganizerController();
                    controller.Login(name, password, role, this);
                    break;
                case "participant":
                    //person = new Participant(name, password, role); // Create a Participant object
                    //break;
                    ParticipantController controller2 = new ParticipantController();
                    controller2.Login(name, password, role, this);
                    break;
                default:
                    MessageBox.Show("Invalid role selected.");
                    return;
            }



        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }

        private void username_login_TextChanged(object sender, EventArgs e)
        {

        }

        private void password_login_TextChanged(object sender, EventArgs e)
        {

        }

        private void username_login_Click(object sender, EventArgs e)
        {
            username_login.Clear();
        }

        private void password_login_Click(object sender, EventArgs e)
        {
            password_login.Clear();
        }

        private void organizerradio_login_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
