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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = username_register.Text;
            string email = email_register.Text;
            string password = password_register.Text;
            string contactnum = contactnum_register.Text;

            string role = participantradio_register.Checked ? participantradio_register.Text :
                         organizerradio_register.Checked ? organizerradio_register.Text :
                         adminradio_register.Checked ? adminradio_register.Text : "No option selected";
            MessageBox.Show($"The name: {name}\nThe email: {email}\nThe password: {password}\nThe Contact number: {contactnum}\nThe Role: {role}");

            //Person person = new Participant(name, email, password, role, contactnum);
            //MessageBox.Show(person.Name);

            if (participantradio_register.Checked)
            {
                ParticipantController u1 = new ParticipantController();
                u1.Register(name, email, password, role, contactnum, this);
            }
            if (organizerradio_register.Checked)
            {
                OrganizerController u1 = new OrganizerController();
                u1.Register(name, email, password, role, contactnum, this);
            }
            if (adminradio_register.Checked)
            {
                UserAdminController u1 = new UserAdminController();
                u1.Register(name, email, password, role, contactnum, this);
            }

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
 
            Login loginForm = new Login();

            loginForm.Show();


            this.Hide();
        }

        private void username_register_Click(object sender, EventArgs e)
        {
            username_register.Clear();
        }

        private void email_register_Click(object sender, EventArgs e)
        {
            email_register.Clear();
        }

        private void password_register_Click(object sender, EventArgs e)
        {
            password_register.Clear();
        }

        private void contactnum_register_Click(object sender, EventArgs e)
        {
            contactnum_register.Clear();
        }
    }
}
