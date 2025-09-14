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
    public partial class Booking : Form


    { 
    
    
        public Booking()
        {
            InitializeComponent();
        }

        private void btnreceipt_book_Click(object sender, EventArgs e)
        {
            rtReceipt.AppendText("Comfort Resort \t\t\t" + "\n");
            rtReceipt.AppendText("Client_Name:" + txtbxclientname_book.Text + "\n");
            rtReceipt.AppendText("Address:" + txbxaddress_book.Text + "\n");
            rtReceipt.AppendText("Stay Duration::" + comboBoxNoOfDays_book.Text + "\n");
            rtReceipt.AppendText("More Activites:" + txtbxactivities_book.Text+ "\n");
            rtReceipt.AppendText("Laundry:" + txtbxlaundry_book.Text+ "\n");
            rtReceipt.AppendText("Total Amount:" + txttotal_book.Text + "\n");
           


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Booking_Load(object sender, EventArgs e)
        {
            comboBoxRoomType_book.Items.Add("Deluxe Rooms");
            
        }

        private void comboBoxRoomType_book_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRoomType_book.Text == "Single Room")
            {
                txtbxroomprices.Text = "100";
            }        
           
            if (comboBoxRoomType_book.Text == "Studio Rooms")
            {
                txtbxroomprices.Text = "500";
            }
            if (comboBoxRoomType_book.Text == "Presidential Suites")
            {
                txtbxroomprices.Text = "10000";
            }
            if (comboBoxRoomType_book.Text == "Cottages")
            {
                txtbxroomprices.Text = "5000";
            }
            if (comboBoxRoomType_book.Text == "Deluxe Rooms")
            {
                txtbxroomprices.Text = "2500";
            }
        }

        private void comboBoxNoOfDays_book_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBoxMoreActivities_book_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBoxMoreActivities_book.Text == "Horse Riding")
            {
                txtbxactivities_book.Text = "50";
            }
            if (comboBoxMoreActivities_book.Text == "Boat Surfing")
            {
                txtbxactivities_book.Text = "70";
            }
            if (comboBoxMoreActivities_book.Text == "Gym and Spa")
            {
                txtbxactivities_book.Text = "100";
            }
            if (comboBoxMoreActivities_book.Text == "Chauffer")
            {
                txtbxactivities_book.Text = "110";
            }
        }

        private void cmbxlaundry_book_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbxlaundry_book.Text == "0.5")
            {
                txtbxlaundry_book.Text = "10";
            }
            if (cmbxlaundry_book.Text == "1")
            {
                txtbxlaundry_book.Text = "15";
            }
            if (cmbxlaundry_book.Text == "1.5")
            {
                txtbxlaundry_book.Text = "20";
            }
            if (cmbxlaundry_book.Text == "2.0")
            {
                txtbxlaundry_book.Text = "25";
            }
        }

        private void txttotal_book_TextChanged(object sender, EventArgs e)
        {
            int Room = int.Parse(txtbxroomprices.Text);
            int NoOfDays = int.Parse(comboBoxNoOfDays_book.Text);
            int Activity = int.Parse(txtbxactivities_book.Text);
            int laundry = int.Parse(txtbxlaundry_book.Text);

            int Total = (Room * NoOfDays) + Activity + laundry;
            txttotal_book.Text = "" + Total;
            //double[] S = new double[6];

            //S[0] = Convert.ToDouble(txtbxroomprices.Text);
            //S[1] = Convert.ToDouble(comboBoxNoOfDays_book.Text);
            //S[2] = Convert.ToDouble(txtbxactivities_book.Text);
            //S[3] = Convert.ToDouble(txtbxlaundry_book.Text);
            //S[4] = Convert.ToDouble(txttotal_book.Text);

            //S[4] = (S[0] * S[1] + S[2] + S[3]);


            //string Total = Convert.ToString(S[4]);
            //Total = "S[4]";
            //txttotal_book.Text = "S[4]";

            //if ("S[4]" == Total)

            //{
            //    txttotal_book.Text = txttotal_book.Text + "S[4]";
            //}



        }

        private void btnConfirmBooking_book_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txttotal_book.Text = float.Parse(txtbxroomprices.Text)*float.Parse(comboBoxNoOfDays_book.Text)
                    + float.Parse(txtbxactivities_book.Text) + float.Parse(txtbxlaundry_book.Text).ToString();  
            }
            catch
            {

            }
        }

        private void btnEdit_book_Click(object sender, EventArgs e)
        {
            txtbxclientname_book.Clear();
            txtbxroomprices.Clear();
            txtbxactivities_book.Clear();
            txtbxlaundry_book.Clear();
            txttotal_book.Clear();
            txbxphone_book.Clear();
            txbxaddress_book.Clear();
            rtReceipt.Clear();

        }

       

        private void btntotaladmin_page_Click(object sender, EventArgs e)
        {
            int Room = int.Parse(txtbxroomprices.Text);
            int NoOfDays = int.Parse(comboBoxNoOfDays_book.Text);
            int Activity = int.Parse(txtbxactivities_book.Text);
            int laundry = int.Parse(txtbxlaundry_book.Text);

            int Total =(Room * NoOfDays) + Activity + laundry;
            txttotal_book.Text = "" + Total;
        

            //Double Rooms, Days, Activities, Laundry, TotalRate, TotalPrice;
            //if (txtbxroomprices.Text == "")
            //{
            //    MessageBox.Show("Please select a room", "Comfort Resort", MessageBoxButtons.OK
            //        , MessageBoxIcon.Information);
            //    txtbxroomprices.Focus();

            //}
            //else
            //{

            //    Rooms = Double.Parse(txtbxroomprice
            //    TotalRate = Days * Rooms;
            
            //    //TotalRate = v;
            //    TotalPrice = TotalRate + Activities + Laundry;

            //    txttotal_book.Text = String.Format("{0:C}", TotalPrice);


            //}

        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog savbook = new SaveFileDialog();
            savbook.FileName = "Notepad Text";
            savbook.Filter = "Text files (*.txt)| .txt| All Files (*.*) | *.*";

            if(savbook.ShowDialog() == DialogResult.OK)
            {
                using (System.IO.StreamWriter stm = new System.IO.StreamWriter(savbook.FileName))
                    stm.WriteLine(rtReceipt.Text);
            }
        }

        private void printToolStripButton_Click(object sender, EventArgs e)
        {
           
        }

        private void cutToolStripButton_Click(object sender, EventArgs e)
        {
            rtReceipt.Cut();    
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            rtReceipt.Copy();
        }

        private void pasteToolStripButton_Click(object sender, EventArgs e)
        {
            rtReceipt.Paste();
        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog bkfile = new OpenFileDialog();
            bkfile.Filter = "Textfiles (*.txt*) | *.txt | All files (*.*) | *.*";

            if (bkfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                rtReceipt.LoadFile (bkfile.FileName, RichTextBoxStreamType.PlainText);
        }

        private void btnreview_book_Click(object sender, EventArgs e)
        {
            Review RB = new Review();
            RB.Show();
        }

        private void txttotal_book_KeyDown(object sender, KeyEventArgs e)
        {
            int Room = int.Parse(txtbxroomprices.Text);
            int NoOfDays = int.Parse(comboBoxNoOfDays_book.Text);
            int Activity = int.Parse(txtbxactivities_book.Text);
            int laundry = int.Parse(txtbxlaundry_book.Text);

            int Total = (Room * NoOfDays) + Activity + laundry;
            txttotal_book.Text = "" + Total;
        }
    }
}
