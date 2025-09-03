using Vehicle_Repair_Shop_management_System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vehicle_Repair_Shop_management_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load_1(object sender, EventArgs e)
        {
            
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string sql = "SELECT id, password FROM Login WHERE id= '" + this.txtUsername.Text + "' AND password='" + this.txtPassword.Text + "';";

            DataAccess da = new DataAccess();
            DataSet ds = da.ExecuteQuery(sql);

            if (ds.Tables[0].Rows.Count == 1)
            {
                Adminpanel d = new Adminpanel();
                this.Hide();
                d.Show();
            }
            else
            {
                MessageBox.Show("Login Invalid!!!");
            }
        }
    }
}
