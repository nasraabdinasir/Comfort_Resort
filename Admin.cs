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
    public partial class admin_form : Form
    {
        public admin_form()
        {
            InitializeComponent();
        }
        public string conString = "Data Source=DESKTOP-6MI7H02;Initial Catalog=DDOOCP_database;Integrated Security=True";

        private void admin_form_Load(object sender, EventArgs e)
        {

        }

        private void btncreate_page_Click(object sender, EventArgs e)
        {

        }

        private void cmbxroomtype_page_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxroomtype_page.Text == "Single Room")
            {
                txtbxrootype_page.Text = "100";
            }

            if (cmbxroomtype_page.Text == "Studio Rooms")
            {
                txtbxrootype_page.Text = "500";
            }
            if (cmbxroomtype_page.Text == "Presidential Suites")
            {
                txtbxrootype_page.Text = "10000";
            }
            if (cmbxroomtype_page.Text == "Cottages")
            {
                txtbxrootype_page.Text = "5000";
            }
            if (cmbxroomtype_page.Text == "Deluxe Rooms")
            {
                txtbxrootype_page.Text = "2500";
            }
        }

        private void cmbxactivities_page_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxactivities_page.Text == "Horse Riding")
            {
                txtbxactivities_page.Text = "50";
            }
            if (cmbxactivities_page.Text == "Boat Surfing")
            {
                txtbxactivities_page.Text = "70";
            }
            if (cmbxactivities_page.Text == "Gym and Spa")
            {
                txtbxactivities_page.Text = "100";
            }
            if (cmbxactivities_page.Text == "Chauffer")
            {
                txtbxactivities_page.Text = "110";
            }
        }

        private void cmbxlaundry_page_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxlaundry_page.Text == "0.5")
            {
                txtbxlaundry_page.Text = "10";
            }
            if (cmbxlaundry_page.Text == "1")
            {
                txtbxlaundry_page.Text = "15";
            }
            if (cmbxlaundry_page.Text == "1.5")
            {
                txtbxlaundry_page.Text = "20";
            }
            if (cmbxlaundry_page.Text == "2.0")
            {
                txtbxlaundry_page.Text = "25";
            }
        }

        private void btnSaveEmployee_admin_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            if (con.State == System.Data.ConnectionState.Open)
            {
                string q = "insert into Employee_tbl(Employee_ID,Employee_Name,Phone)values('" + txtbxEmployeeID_admin.Text.ToString() + "'," +
                    "'" + txtbxEmployeeName_admin.Text.ToString() + "','" + txtbxEmployeePhone_admin.Text.ToString() + "')";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Connection made successfully..!");
            }
            dataGridViewemployee_admin.Rows.Add(txtbxEmployeeID_admin.Text, txtbxEmployeeName_admin.Text, txtbxEmployeePhone_admin.Text);
            
        }

        private void btnEditEmployee_admin_Click(object sender, EventArgs e)
        {
            txtbxEmployeeID_admin.Clear();
            txtbxEmployeeName_admin.Clear();
            txtbxEmployeePhone_admin.Clear();
        }

        private void lblDeleteEmployee_admin_Click(object sender, EventArgs e)
        {

            if (dataGridViewemployee_admin.SelectedRows.Count>0)
            {   
                dataGridViewemployee_admin.Rows.RemoveAt(this.dataGridViewemployee_admin.SelectedRows[0].Index);
                
            }
            else
            {
                MessageBox.Show("Select a row to be deleted", "Comfort Resort");
            }
           

        }

        private void btnReceipt_admin_Click(object sender, EventArgs e)
        {
            richTextReceipt_admin.AppendText("Comfort Resort \t\t\t" + "\n");
            richTextReceipt_admin.AppendText("Client_Name:" + txtbxclientn_page.Text + "\n");
            richTextReceipt_admin.AppendText("Room Type:" + txtbxrootype_page.Text + "\n");
            richTextReceipt_admin.AppendText("Address:" + txtbxphone_page.Text + "\n");
            richTextReceipt_admin.AppendText("Stay Duration::" + cmbxnodays_page.Text + "\n");
            richTextReceipt_admin.AppendText("More Activites:" + txtbxactivities_page.Text + "\n");
            richTextReceipt_admin.AppendText("Laundry:" + txtbxlaundry_page.Text + "\n");
            
        }

        private void btnTotal_admin_Click(object sender, EventArgs e)
        {
            int RM = int.Parse(txtbxrootype_page.Text);
            int NoOfDays = int.Parse(cmbxnodays_page.Text);
            int Activity = int.Parse(txtbxactivities_page.Text);
            int laundry = int.Parse(txtbxlaundry_page.Text);

            int Total = (RM * NoOfDays) + Activity + laundry;
            txtbxTotal_admin.Text = "" + Total;
        }
    }
    
    }

