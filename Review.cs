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
    public partial class Review : Form
    {
        public Review()
        {
            InitializeComponent();
        }
        public string conString = "Data Source=DESKTOP-6MI7H02;Initial Catalog=DDOOCP_database;Integrated Security=True";


        private void btnupdatereview_RP_Click(object sender, EventArgs e)
        {
            if(txtadmincode_RP.Text == "9review@" )
            {
               btnverify_review.Enabled = true;
                btnremove_RP.Enabled = true;
                
                btnupdate_review.Enabled = true;
            }
            else MessageBox.Show("Please Enter Correct Details", "Comfort Resort");
            txtadmincode_RP.Clear();
            dataGridViewReview_page.Enabled = true;

            

            
        }
        

        private void Review_Load(object sender, EventArgs e)
        {
            btnupdate_review.Enabled = false;
            
            btnremove_RP.Enabled = false;
            

        }

        private void btnupdate_review_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            if (con.State == System.Data.ConnectionState.Open)
            {
                string q = "insert into Room_Availability_tbl(Room_Type,Room_ID,Status)values('" + cmbxroomtype_review.Text.ToString() + "'," +
                    "'" + cmbxroomID_review.Text.ToString() + "','" + cmbxstatus_review.Text.ToString() + "')";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Connection made successfully..!");
            }
            dataGridViewReview_page.Rows.Add(cmbxroomID_review.SelectedItem, cmbxroomtype_review.SelectedItem, 
                cmbxstatus_review.SelectedItem);
            btnupdate_review.Enabled=false; 
        }

        private void btnsharecomment_review_Click(object sender, EventArgs e)
        {
            rtComment.AppendText("Comfort Resort Comment Section" + "\n");
            rtComment.AppendText("Client_Name:\t" +  (txtbxclientcomment_review.Text) + "\n");
            rtComment.AppendText("Comment: \t" +  (txtcomment_review.Text) + "\n");

            
        }

        private void btnhome_review_Click(object sender, EventArgs e)
        {
            home_form HR = new home_form();
            HR.Show();
        }

        private void btnbook_review_Click(object sender, EventArgs e)
        {
            Booking bkr = new Booking();
            bkr.Show();
        }

        private void btnregister_review_Click(object sender, EventArgs e)
        {
            Client_Registration CRR = new Client_Registration();
            CRR.Show(); 
        }

        private void rtComment_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnexit_review_Click(object sender, EventArgs e)
        {
            DialogResult RExit;
            RExit = MessageBox.Show("Confirm if you want to exit", "Comfort Resort",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (RExit == DialogResult.OK)
            {
                Application.Exit();
            }
            else if (RExit == DialogResult.Cancel)
            {
                MessageBox.Show("Welcome back member", "Comfort Resort");
            }
            
        }

        private void btnremove_RP_Click(object sender, EventArgs e)
        {
            if (dataGridViewReview_page.SelectedRows.Count>0)
            {
                dataGridViewReview_page.Rows.RemoveAt(this.dataGridViewReview_page.SelectedRows[0].Index);
                
                
            }
            else
            {
                MessageBox.Show("Select a row to be deleted", "Comfort Resort");
            }
        }
    }
}
