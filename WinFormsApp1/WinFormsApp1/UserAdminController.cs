using Assingment_SDAM.Forms;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1;

namespace Assingment_SDAM
{
    internal class UserAdminController
    {
        private UserAdmin admin = new UserAdmin();
        public UserAdminController() { }

        public void Login(string username, string password, string role, Form form)
        {
            Person admin = new UserAdmin(username, role, password);
            admin.Login(admin, form);
            bool validatedata = admin.ValidateData();
            if (validatedata)
            {
                AdminDashboard o1 = new AdminDashboard(admin, form);
                o1.Show();
                form.Hide();
            }
        }
        public void Register(string name, string email, string password, string role, string tele_,Form form)
        {
            Person admin = new UserAdmin(name ,email, password,role ,tele_);
            admin.Register(admin, form);
            bool validatedata = admin.ValidateData();
            if (validatedata)
            {
                AdminDashboard o1 = new AdminDashboard(admin,form); 
                o1.Show();
                form.Hide();
            }
        }
        public void RemoveParticipant(int participantId,DataGridView data)
        {
            EventController c1 = new EventController();
            c1.KickUserFromEvent(participantId,data);
        }
        public void Displaytables(DataGridView data1,DataGridView data2)
        {
            admin.GetOrganizers(data1);
            admin.DisplayParticipants(data2);
        }

        public void DeleteParticipant(int selectedid,DataGridView data) 
        {
            

            if (selectedid != -1)
            {

                admin.DeleteParticipant(selectedid);
                admin.DisplayParticipants(data);
                
            }
            else
            {
                MessageBox.Show("Please Select the User  before pressing The Button!", "Select the User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void DeleteOrg(int selectedid, DataGridView data) 
        {
            if (selectedid != -1)
            {
                
                admin.DeleteOrganizer(selectedid);
                admin.GetOrganizers(data);
            }
            else
            {
                MessageBox.Show("Please Select the User  before pressing The Button!", "Select the User", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
        public void DisplayAllEvents(DataGridView data)
        {
            EventController e1 = new EventController(); 
            e1.DisplayTheEvents(data);
        }
        public void DisplayParticipantJoinnedEvents(int eventId, string organizerName, DataGridView datagrid)
        {
            admin.ShowParticipantsofEvents(eventId, organizerName, datagrid);
        }


    }
}
