using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Comfort_Resort
{
    public partial class Client_Registration : Form
    {
        public Client_Registration()
        {
            InitializeComponent();
        }
        public string conString = "Data Source=DESKTOP-6MI7H02;Initial Catalog=DDOOCP_database;Integrated Security=True";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnexit_reg_Click(object sender, EventArgs e)
        {
            home_form back = new home_form();
            back.Show();
        }

        private void btnsave_reg_Click(object sender, EventArgs e)
        {
            dataGridViewUser_reg.Rows.Add(txtbxfname_reg.Text, txtbxlname_reg.Text,
                txtbxcontact_reg.Text, txtbxaddress_reg.Text, txtbxusername_reg.Text,
                dateTimePickerDOB_reg.Text, txtbxpassword_reg.Text, txtbxconfirmpass_reg.Text);

            if (txtbxpassword_reg.Text != txtbxconfirmpass_reg.Text )
            {
                btnbook_reg.Enabled = false;
                MessageBox.Show("Confirm your password to book", "Comfort Resort", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                txtbxusername_reg.Clear();
                txtbxpassword_reg.Clear();
                txtbxconfirmpass_reg.Clear();
            }
            else if (txtbxpassword_reg.Text == "" && txtbxconfirmpass_reg.Text == "" && txtbxusername_reg.Text == "" && txtbxfname_reg.Text == "" && txtbxlname_reg.Text == "" && txtbxcontact_reg.Text == ""
                && txtbxaddress_reg.Text == "") 
                    {
                MessageBox.Show("Please insert correct information to proceed", "Comfort Resort");
                btnbook_reg.Enabled = false;
                
                   } 
            else if (txtbxpassword_reg.Text == txtbxconfirmpass_reg.Text)
            {
                btnbook_reg.Enabled = true;
            }
            
            
        }

        private void btnbook_reg_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conString);
             con.Open();
            if (con.State==System.Data.ConnectionState.Open)
            {
                string q = "insert into Client_tbl(First_Name,Last_Name,Contact,Address,Username,Birth_Date,Password,Confirm_Password)values('" + txtbxfname_reg.Text.ToString() + "','" + txtbxlname_reg.Text.ToString() + "','" + txtbxcontact_reg.Text.ToString() + "','" + txtbxaddress_reg.Text.ToString() + "'," +
                    "'" + txtbxusername_reg.Text.ToString() + "','" + txtbxpassword_reg.Text.ToString() + "','" + txtbxconfirmpass_reg.Text.ToString() + "','" + dateTimePickerDOB_reg.Text.ToString() + "')";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Connection made successfully..!");
            }
                
                //SqlCommand sqlCommand = new SqlCommand("Client_tbl", sqlconn);
                //sqlCommand.CommandType = CommandType.StoredProcedure;
                //sqlCommand.Parameters.AddWithValue("@");
            


            Booking product = new Booking();
            product.Show();
            
        }

        private void Client_Registration_Load(object sender, EventArgs e)
        {
            btnbook_reg.Enabled = false;
        }

        private void Numbers_Only(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch>10)
            {
                e.Handled = true;
            }
        }

        private void numblett_only(object sender, KeyPressEventArgs e)
        {
            char U = e.KeyChar;
            if (!char.IsLetterOrDigit(U) && U>10)
            {
                e.Handled =true;    
            }
        }
    }
}
