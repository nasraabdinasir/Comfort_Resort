namespace Comfort_Resort
{
    partial class Review
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Review));
            this.lbltitle_review = new System.Windows.Forms.Label();
            this.dataGridViewReview_page = new System.Windows.Forms.DataGridView();
            this.Room_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Room_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rtAdminreview_page = new System.Windows.Forms.RichTextBox();
            this.btnverify_review = new System.Windows.Forms.Button();
            this.btnremove_RP = new System.Windows.Forms.Button();
            this.lblAdmincode_RP = new System.Windows.Forms.Label();
            this.txtadmincode_RP = new System.Windows.Forms.TextBox();
            this.btnupdate_review = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbxroomtype_review = new System.Windows.Forms.ComboBox();
            this.cmbxstatus_review = new System.Windows.Forms.ComboBox();
            this.cmbxroomID_review = new System.Windows.Forms.ComboBox();
            this.txtbxclientcomment_review = new System.Windows.Forms.TextBox();
            this.txtcomment_review = new System.Windows.Forms.TextBox();
            this.rtComment = new System.Windows.Forms.RichTextBox();
            this.lblcomments = new System.Windows.Forms.Label();
            this.lblcliname = new System.Windows.Forms.Label();
            this.lblcomment = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnsharecomment_review = new System.Windows.Forms.Button();
            this.btnhome_review = new System.Windows.Forms.Button();
            this.btnbook_review = new System.Windows.Forms.Button();
            this.btnregister_review = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnexit_review = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReview_page)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbltitle_review
            // 
            this.lbltitle_review.AutoSize = true;
            this.lbltitle_review.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle_review.Location = new System.Drawing.Point(844, 21);
            this.lbltitle_review.Name = "lbltitle_review";
            this.lbltitle_review.Size = new System.Drawing.Size(194, 35);
            this.lbltitle_review.TabIndex = 1;
            this.lbltitle_review.Text = "Room Availability";
            // 
            // dataGridViewReview_page
            // 
            this.dataGridViewReview_page.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReview_page.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Room_Type,
            this.Room_ID,
            this.Status});
            this.dataGridViewReview_page.Location = new System.Drawing.Point(606, 69);
            this.dataGridViewReview_page.Name = "dataGridViewReview_page";
            this.dataGridViewReview_page.RowHeadersWidth = 62;
            this.dataGridViewReview_page.RowTemplate.Height = 28;
            this.dataGridViewReview_page.Size = new System.Drawing.Size(529, 137);
            this.dataGridViewReview_page.TabIndex = 2;
            // 
            // Room_Type
            // 
            this.Room_Type.HeaderText = "Room_Type";
            this.Room_Type.MinimumWidth = 8;
            this.Room_Type.Name = "Room_Type";
            this.Room_Type.Width = 150;
            // 
            // Room_ID
            // 
            this.Room_ID.HeaderText = "Room_ID";
            this.Room_ID.MinimumWidth = 8;
            this.Room_ID.Name = "Room_ID";
            this.Room_ID.Width = 150;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 8;
            this.Status.Name = "Status";
            this.Status.Width = 150;
            // 
            // rtAdminreview_page
            // 
            this.rtAdminreview_page.BackColor = System.Drawing.Color.Gainsboro;
            this.rtAdminreview_page.Location = new System.Drawing.Point(52, 40);
            this.rtAdminreview_page.Name = "rtAdminreview_page";
            this.rtAdminreview_page.Size = new System.Drawing.Size(390, 295);
            this.rtAdminreview_page.TabIndex = 3;
            this.rtAdminreview_page.Text = "";
            // 
            // btnverify_review
            // 
            this.btnverify_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnverify_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnverify_review.Location = new System.Drawing.Point(189, 100);
            this.btnverify_review.Name = "btnverify_review";
            this.btnverify_review.Size = new System.Drawing.Size(82, 31);
            this.btnverify_review.TabIndex = 4;
            this.btnverify_review.Text = "Verify";
            this.btnverify_review.UseVisualStyleBackColor = false;
            this.btnverify_review.Click += new System.EventHandler(this.btnupdatereview_RP_Click);
            // 
            // btnremove_RP
            // 
            this.btnremove_RP.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnremove_RP.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnremove_RP.Location = new System.Drawing.Point(502, 79);
            this.btnremove_RP.Name = "btnremove_RP";
            this.btnremove_RP.Size = new System.Drawing.Size(82, 39);
            this.btnremove_RP.TabIndex = 6;
            this.btnremove_RP.Text = "Remove";
            this.btnremove_RP.UseVisualStyleBackColor = false;
            this.btnremove_RP.Click += new System.EventHandler(this.btnremove_RP_Click);
            // 
            // lblAdmincode_RP
            // 
            this.lblAdmincode_RP.AutoSize = true;
            this.lblAdmincode_RP.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmincode_RP.Location = new System.Drawing.Point(89, 56);
            this.lblAdmincode_RP.Name = "lblAdmincode_RP";
            this.lblAdmincode_RP.Size = new System.Drawing.Size(113, 28);
            this.lblAdmincode_RP.TabIndex = 9;
            this.lblAdmincode_RP.Text = "Admin_Code";
            // 
            // txtadmincode_RP
            // 
            this.txtadmincode_RP.Location = new System.Drawing.Point(257, 53);
            this.txtadmincode_RP.Name = "txtadmincode_RP";
            this.txtadmincode_RP.Size = new System.Drawing.Size(129, 26);
            this.txtadmincode_RP.TabIndex = 12;
            // 
            // btnupdate_review
            // 
            this.btnupdate_review.BackColor = System.Drawing.SystemColors.Control;
            this.btnupdate_review.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnupdate_review.Location = new System.Drawing.Point(338, 275);
            this.btnupdate_review.Name = "btnupdate_review";
            this.btnupdate_review.Size = new System.Drawing.Size(86, 38);
            this.btnupdate_review.TabIndex = 13;
            this.btnupdate_review.Text = "Update";
            this.btnupdate_review.UseVisualStyleBackColor = false;
            this.btnupdate_review.Click += new System.EventHandler(this.btnupdate_review_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(73, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Room_ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(73, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 20);
            this.label3.TabIndex = 15;
            this.label3.Text = "Room_Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(73, 244);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 16;
            this.label4.Text = "Status";
            // 
            // cmbxroomtype_review
            // 
            this.cmbxroomtype_review.FormattingEnabled = true;
            this.cmbxroomtype_review.Items.AddRange(new object[] {
            "Single Room",
            "Studio Rooms",
            "Presidential Suites",
            "Cottages"});
            this.cmbxroomtype_review.Location = new System.Drawing.Point(189, 159);
            this.cmbxroomtype_review.Name = "cmbxroomtype_review";
            this.cmbxroomtype_review.Size = new System.Drawing.Size(96, 28);
            this.cmbxroomtype_review.TabIndex = 17;
            // 
            // cmbxstatus_review
            // 
            this.cmbxstatus_review.FormattingEnabled = true;
            this.cmbxstatus_review.Items.AddRange(new object[] {
            "Available",
            "Reserved"});
            this.cmbxstatus_review.Location = new System.Drawing.Point(189, 244);
            this.cmbxstatus_review.Name = "cmbxstatus_review";
            this.cmbxstatus_review.Size = new System.Drawing.Size(96, 28);
            this.cmbxstatus_review.TabIndex = 17;
            // 
            // cmbxroomID_review
            // 
            this.cmbxroomID_review.FormattingEnabled = true;
            this.cmbxroomID_review.Items.AddRange(new object[] {
            "SR201",
            "SR205",
            "SR209",
            "DL302",
            "DL307",
            "ST409",
            "ST406",
            "PS706",
            "PS709"});
            this.cmbxroomID_review.Location = new System.Drawing.Point(189, 199);
            this.cmbxroomID_review.Name = "cmbxroomID_review";
            this.cmbxroomID_review.Size = new System.Drawing.Size(96, 28);
            this.cmbxroomID_review.TabIndex = 18;
            // 
            // txtbxclientcomment_review
            // 
            this.txtbxclientcomment_review.Location = new System.Drawing.Point(148, 47);
            this.txtbxclientcomment_review.Name = "txtbxclientcomment_review";
            this.txtbxclientcomment_review.Size = new System.Drawing.Size(186, 36);
            this.txtbxclientcomment_review.TabIndex = 19;
            // 
            // txtcomment_review
            // 
            this.txtcomment_review.Location = new System.Drawing.Point(148, 96);
            this.txtcomment_review.Name = "txtcomment_review";
            this.txtcomment_review.Size = new System.Drawing.Size(186, 36);
            this.txtcomment_review.TabIndex = 20;
            // 
            // rtComment
            // 
            this.rtComment.Location = new System.Drawing.Point(644, 256);
            this.rtComment.Name = "rtComment";
            this.rtComment.Size = new System.Drawing.Size(491, 223);
            this.rtComment.TabIndex = 26;
            this.rtComment.Text = "";
            this.rtComment.TextChanged += new System.EventHandler(this.rtComment_TextChanged);
            // 
            // lblcomments
            // 
            this.lblcomments.AutoSize = true;
            this.lblcomments.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcomments.Location = new System.Drawing.Point(883, 218);
            this.lblcomments.Name = "lblcomments";
            this.lblcomments.Size = new System.Drawing.Size(252, 35);
            this.lblcomments.TabIndex = 25;
            this.lblcomments.Text = "Comments and Reviews";
            // 
            // lblcliname
            // 
            this.lblcliname.AutoSize = true;
            this.lblcliname.Location = new System.Drawing.Point(21, 47);
            this.lblcliname.Name = "lblcliname";
            this.lblcliname.Size = new System.Drawing.Size(112, 28);
            this.lblcliname.TabIndex = 27;
            this.lblcliname.Text = "Client_Name";
            // 
            // lblcomment
            // 
            this.lblcomment.AutoSize = true;
            this.lblcomment.Location = new System.Drawing.Point(21, 96);
            this.lblcomment.Name = "lblcomment";
            this.lblcomment.Size = new System.Drawing.Size(90, 28);
            this.lblcomment.TabIndex = 28;
            this.lblcomment.Text = "Comment";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.btnsharecomment_review);
            this.groupBox1.Controls.Add(this.lblcliname);
            this.groupBox1.Controls.Add(this.lblcomment);
            this.groupBox1.Controls.Add(this.txtbxclientcomment_review);
            this.groupBox1.Controls.Add(this.txtcomment_review);
            this.groupBox1.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(52, 357);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(361, 201);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Public Comments";
            // 
            // btnsharecomment_review
            // 
            this.btnsharecomment_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnsharecomment_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsharecomment_review.Location = new System.Drawing.Point(220, 139);
            this.btnsharecomment_review.Name = "btnsharecomment_review";
            this.btnsharecomment_review.Size = new System.Drawing.Size(114, 56);
            this.btnsharecomment_review.TabIndex = 29;
            this.btnsharecomment_review.Text = "Share";
            this.btnsharecomment_review.UseVisualStyleBackColor = false;
            this.btnsharecomment_review.Click += new System.EventHandler(this.btnsharecomment_review_Click);
            // 
            // btnhome_review
            // 
            this.btnhome_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnhome_review.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhome_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnhome_review.Location = new System.Drawing.Point(13, 17);
            this.btnhome_review.Name = "btnhome_review";
            this.btnhome_review.Size = new System.Drawing.Size(75, 41);
            this.btnhome_review.TabIndex = 30;
            this.btnhome_review.Text = "Home";
            this.btnhome_review.UseVisualStyleBackColor = false;
            this.btnhome_review.Click += new System.EventHandler(this.btnhome_review_Click);
            // 
            // btnbook_review
            // 
            this.btnbook_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnbook_review.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnbook_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnbook_review.Location = new System.Drawing.Point(131, 17);
            this.btnbook_review.Name = "btnbook_review";
            this.btnbook_review.Size = new System.Drawing.Size(91, 41);
            this.btnbook_review.TabIndex = 31;
            this.btnbook_review.Text = "Booking";
            this.btnbook_review.UseVisualStyleBackColor = false;
            this.btnbook_review.Click += new System.EventHandler(this.btnbook_review_Click);
            // 
            // btnregister_review
            // 
            this.btnregister_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnregister_review.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnregister_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnregister_review.Location = new System.Drawing.Point(262, 17);
            this.btnregister_review.Name = "btnregister_review";
            this.btnregister_review.Size = new System.Drawing.Size(89, 43);
            this.btnregister_review.TabIndex = 32;
            this.btnregister_review.Text = "Register";
            this.btnregister_review.UseVisualStyleBackColor = false;
            this.btnregister_review.Click += new System.EventHandler(this.btnregister_review_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnexit_review);
            this.panel1.Controls.Add(this.btnhome_review);
            this.panel1.Controls.Add(this.btnregister_review);
            this.panel1.Controls.Add(this.btnbook_review);
            this.panel1.Location = new System.Drawing.Point(644, 485);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(491, 67);
            this.panel1.TabIndex = 33;
            // 
            // btnexit_review
            // 
            this.btnexit_review.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnexit_review.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnexit_review.ForeColor = System.Drawing.SystemColors.Control;
            this.btnexit_review.Location = new System.Drawing.Point(397, 13);
            this.btnexit_review.Name = "btnexit_review";
            this.btnexit_review.Size = new System.Drawing.Size(75, 48);
            this.btnexit_review.TabIndex = 34;
            this.btnexit_review.Text = "Exit";
            this.btnexit_review.UseVisualStyleBackColor = false;
            this.btnexit_review.Click += new System.EventHandler(this.btnexit_review_Click);
            // 
            // Review
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1171, 570);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblcomments);
            this.Controls.Add(this.rtComment);
            this.Controls.Add(this.cmbxroomID_review);
            this.Controls.Add(this.cmbxstatus_review);
            this.Controls.Add(this.cmbxroomtype_review);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnupdate_review);
            this.Controls.Add(this.txtadmincode_RP);
            this.Controls.Add(this.lblAdmincode_RP);
            this.Controls.Add(this.btnremove_RP);
            this.Controls.Add(this.btnverify_review);
            this.Controls.Add(this.rtAdminreview_page);
            this.Controls.Add(this.dataGridViewReview_page);
            this.Controls.Add(this.lbltitle_review);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Review";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Review_Page";
            this.Load += new System.EventHandler(this.Review_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReview_page)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbltitle_review;
        private System.Windows.Forms.DataGridView dataGridViewReview_page;
        private System.Windows.Forms.DataGridViewTextBoxColumn Room_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Room_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.RichTextBox rtAdminreview_page;
        private System.Windows.Forms.Button btnverify_review;
        private System.Windows.Forms.Button btnremove_RP;
        private System.Windows.Forms.Label lblAdmincode_RP;
        private System.Windows.Forms.TextBox txtadmincode_RP;
        private System.Windows.Forms.Button btnupdate_review;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbxroomtype_review;
        private System.Windows.Forms.ComboBox cmbxstatus_review;
        private System.Windows.Forms.ComboBox cmbxroomID_review;
        private System.Windows.Forms.TextBox txtbxclientcomment_review;
        private System.Windows.Forms.TextBox txtcomment_review;
        private System.Windows.Forms.RichTextBox rtComment;
        private System.Windows.Forms.Label lblcomments;
        private System.Windows.Forms.Label lblcliname;
        private System.Windows.Forms.Label lblcomment;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnsharecomment_review;
        private System.Windows.Forms.Button btnhome_review;
        private System.Windows.Forms.Button btnbook_review;
        private System.Windows.Forms.Button btnregister_review;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnexit_review;
    }
}