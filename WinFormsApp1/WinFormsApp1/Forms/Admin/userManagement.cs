using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1;

namespace Assingment_SDAM.Forms.Admin
{
    public partial class userManagement : Form
    {
        private Person person;
        private Form form;
        private int selectedOrg = -1;
        private int selectedUser = -1;
        public userManagement(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
        }

        private void userManagement_Load(object sender, EventArgs e)
        {


            UserAdminController adminController = new UserAdminController();
            adminController.Displaytables(Datagrid_Organizer, Datagrid_Participants);
        }

        private void Datagrid_Participants_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = Datagrid_Participants.Rows[e.RowIndex];


                selectedUser = Convert.ToInt32(selectedRow.Cells["Participant_ID"].Value);


                MessageBox.Show("Selected participant ID: " + selectedUser.ToString());


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Datagrid_Organizer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow selectedRow = Datagrid_Organizer.Rows[e.RowIndex];

                selectedOrg = Convert.ToInt32(selectedRow.Cells["Organizer_ID"].Value);

                MessageBox.Show("Selected Organizer ID: " + selectedOrg.ToString());


            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserAdminController userAdminController = new UserAdminController();
            userAdminController.DeleteParticipant(selectedUser, Datagrid_Participants);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserAdminController userAdminController = new UserAdminController();
            userAdminController.DeleteOrg(selectedOrg, Datagrid_Organizer);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard(person, this.form);
            ad.Show();
            this.Hide();
        }
    }
}
