using Google.Protobuf.Compiler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assingment_SDAM.Forms.Admin
{
    public partial class ViewDatabase : Form
    {
        private Person person;
        private Form form;
        public ViewDatabase(Person person, Form form)
        {
            InitializeComponent();
            this.person = person;
            this.form = form;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ViewDatabase_Load(object sender, EventArgs e)
        {
            UserAdminController adminController = new UserAdminController();
            adminController.Displaytables(Datagrid_Organizer, Datagrid_participant);

            UserAdminController a1 = new UserAdminController();
            a1.DisplayAllEvents(Datagrid_Events);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard(person, this.form);
            ad.Show();
            this.Hide();
        }
    }
}
