using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Comfort_Resort
{
    public partial class home_form : Form
    {
        public home_form()
        {
            InitializeComponent();
        }

        private void btnadmin_home_Click(object sender, EventArgs e)
        {
            admin_form check = new admin_form();
            check.Show();
        }

        private void home_form_Load(object sender, EventArgs e)
        {
            btnadmin_home.Enabled = false;
            
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (txbxadminID.Text == "987da" && txtbxadminPass.Text == "qwerty12")
            {
                btnadmin_home.Enabled = true;
            }
            else MessageBox.Show("Please Enter Correct Details", "Comfort Resort");
            txtbxadminPass.Clear();
            txbxadminID.Clear();
        }

        private void btnexit_home_Click(object sender, EventArgs e)
        {
            DialogResult nowexit;
            nowexit = MessageBox.Show("Confirm if you want to Exit", "Comfort Resort",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (nowexit == DialogResult.Yes)
            {
                Application.Exit();
            }
          
            else if (nowexit == DialogResult.No)
            {
                MessageBox.Show("Thank you!", "Comfort Resort");
            }
                
            }

        private void btnregister_Click(object sender, EventArgs e)
        {
            Client_Registration regs = new Client_Registration();
            regs.Show();
        }

        private void btnnext_home_Click(object sender, EventArgs e)
            
        {
            
            if (txtbxclient_home.Text == "cl890" && txtbxpassclient_home.Text == "mjkli")
            {
                Booking order = new Booking();
                order.Show();
            }
            else MessageBox.Show("Account not found! Please register first", "Comfort Resort");
            txtbxclient_home.Clear();
            txtbxpassclient_home.Clear();
            if( txtbxclient_home.Text != txtbxpassclient_home.Text)
            {
                btnnext_home.Enabled = true;
            }    


            
            

        }

        private void btnreview_home_Click(object sender, EventArgs e)
        {
            Review comm = new Review();
                comm.Show();
        }
    }

    } 

