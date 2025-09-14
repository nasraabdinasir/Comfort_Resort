namespace Comfort_Resort
{
    partial class Client_Registration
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Client_Registration));
            this.pncreateuser_reg = new System.Windows.Forms.Panel();
            this.lblcreateaccount = new System.Windows.Forms.Label();
            this.pncreatefields = new System.Windows.Forms.Panel();
            this.txtbxaddress_reg = new System.Windows.Forms.TextBox();
            this.txtbxcontact_reg = new System.Windows.Forms.TextBox();
            this.txtbxlname_reg = new System.Windows.Forms.TextBox();
            this.txtbxfname_reg = new System.Windows.Forms.TextBox();
            this.lbladdress_reg = new System.Windows.Forms.Label();
            this.lblcontact_reg = new System.Windows.Forms.Label();
            this.lbllname_reg = new System.Windows.Forms.Label();
            this.lblfname_reg = new System.Windows.Forms.Label();
            this.pnuserdetails = new System.Windows.Forms.Panel();
            this.lbldob_reg = new System.Windows.Forms.Label();
            this.dateTimePickerDOB_reg = new System.Windows.Forms.DateTimePicker();
            this.lblusername = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtbxconfirmpass_reg = new System.Windows.Forms.TextBox();
            this.txtbxpassword_reg = new System.Windows.Forms.TextBox();
            this.txtbxusername_reg = new System.Windows.Forms.TextBox();
            this.lblconfirmpass_reg = new System.Windows.Forms.Label();
            this.dataGridViewUser_reg = new System.Windows.Forms.DataGridView();
            this.First_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Last_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Contact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Birth_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Confirm_Password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.btnsave_reg = new System.Windows.Forms.Button();
            this.btnexit_reg = new System.Windows.Forms.Button();
            this.btnbook_reg = new System.Windows.Forms.Button();
            this.pncreateuser_reg.SuspendLayout();
            this.pncreatefields.SuspendLayout();
            this.pnuserdetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUser_reg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // pncreateuser_reg
            // 
            this.pncreateuser_reg.BackColor = System.Drawing.SystemColors.Info;
            this.pncreateuser_reg.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pncreateuser_reg.Controls.Add(this.lblcreateaccount);
            this.pncreateuser_reg.Location = new System.Drawing.Point(711, 12);
            this.pncreateuser_reg.Name = "pncreateuser_reg";
            this.pncreateuser_reg.Size = new System.Drawing.Size(391, 57);
            this.pncreateuser_reg.TabIndex = 0;
            // 
            // lblcreateaccount
            // 
            this.lblcreateaccount.AutoSize = true;
            this.lblcreateaccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblcreateaccount.Font = new System.Drawing.Font("Segoe Print", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcreateaccount.Location = new System.Drawing.Point(76, 14);
            this.lblcreateaccount.Name = "lblcreateaccount";
            this.lblcreateaccount.Size = new System.Drawing.Size(234, 38);
            this.lblcreateaccount.TabIndex = 0;
            this.lblcreateaccount.Text = "CREATE ACCOUNT";
            // 
            // pncreatefields
            // 
            this.pncreatefields.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pncreatefields.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pncreatefields.Controls.Add(this.txtbxaddress_reg);
            this.pncreatefields.Controls.Add(this.txtbxcontact_reg);
            this.pncreatefields.Controls.Add(this.txtbxlname_reg);
            this.pncreatefields.Controls.Add(this.txtbxfname_reg);
            this.pncreatefields.Controls.Add(this.lbladdress_reg);
            this.pncreatefields.Controls.Add(this.lblcontact_reg);
            this.pncreatefields.Controls.Add(this.lbllname_reg);
            this.pncreatefields.Controls.Add(this.lblfname_reg);
            this.pncreatefields.Location = new System.Drawing.Point(26, 28);
            this.pncreatefields.Name = "pncreatefields";
            this.pncreatefields.Size = new System.Drawing.Size(482, 246);
            this.pncreatefields.TabIndex = 1;
            // 
            // txtbxaddress_reg
            // 
            this.txtbxaddress_reg.Location = new System.Drawing.Point(218, 179);
            this.txtbxaddress_reg.Name = "txtbxaddress_reg";
            this.txtbxaddress_reg.Size = new System.Drawing.Size(182, 26);
            this.txtbxaddress_reg.TabIndex = 1;
            // 
            // txtbxcontact_reg
            // 
            this.txtbxcontact_reg.Location = new System.Drawing.Point(218, 128);
            this.txtbxcontact_reg.Name = "txtbxcontact_reg";
            this.txtbxcontact_reg.Size = new System.Drawing.Size(182, 26);
            this.txtbxcontact_reg.TabIndex = 1;
            this.txtbxcontact_reg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Numbers_Only);
            // 
            // txtbxlname_reg
            // 
            this.txtbxlname_reg.Location = new System.Drawing.Point(218, 79);
            this.txtbxlname_reg.Name = "txtbxlname_reg";
            this.txtbxlname_reg.Size = new System.Drawing.Size(182, 26);
            this.txtbxlname_reg.TabIndex = 1;
            // 
            // txtbxfname_reg
            // 
            this.txtbxfname_reg.Location = new System.Drawing.Point(218, 26);
            this.txtbxfname_reg.Name = "txtbxfname_reg";
            this.txtbxfname_reg.Size = new System.Drawing.Size(182, 26);
            this.txtbxfname_reg.TabIndex = 1;
            // 
            // lbladdress_reg
            // 
            this.lbladdress_reg.AutoSize = true;
            this.lbladdress_reg.Location = new System.Drawing.Point(47, 182);
            this.lbladdress_reg.Name = "lbladdress_reg";
            this.lbladdress_reg.Size = new System.Drawing.Size(68, 20);
            this.lbladdress_reg.TabIndex = 0;
            this.lbladdress_reg.Text = "Address";
            // 
            // lblcontact_reg
            // 
            this.lblcontact_reg.AutoSize = true;
            this.lblcontact_reg.Location = new System.Drawing.Point(50, 128);
            this.lblcontact_reg.Name = "lblcontact_reg";
            this.lblcontact_reg.Size = new System.Drawing.Size(65, 20);
            this.lblcontact_reg.TabIndex = 0;
            this.lblcontact_reg.Text = "Contact";
            // 
            // lbllname_reg
            // 
            this.lbllname_reg.AutoSize = true;
            this.lbllname_reg.Location = new System.Drawing.Point(47, 79);
            this.lbllname_reg.Name = "lbllname_reg";
            this.lbllname_reg.Size = new System.Drawing.Size(91, 20);
            this.lbllname_reg.TabIndex = 0;
            this.lbllname_reg.Text = "Last_Name";
            // 
            // lblfname_reg
            // 
            this.lblfname_reg.AutoSize = true;
            this.lblfname_reg.Location = new System.Drawing.Point(47, 29);
            this.lblfname_reg.Name = "lblfname_reg";
            this.lblfname_reg.Size = new System.Drawing.Size(91, 20);
            this.lblfname_reg.TabIndex = 0;
            this.lblfname_reg.Text = "First_Name";
            // 
            // pnuserdetails
            // 
            this.pnuserdetails.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pnuserdetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnuserdetails.Controls.Add(this.lbldob_reg);
            this.pnuserdetails.Controls.Add(this.dateTimePickerDOB_reg);
            this.pnuserdetails.Controls.Add(this.lblusername);
            this.pnuserdetails.Controls.Add(this.label6);
            this.pnuserdetails.Controls.Add(this.txtbxconfirmpass_reg);
            this.pnuserdetails.Controls.Add(this.txtbxpassword_reg);
            this.pnuserdetails.Controls.Add(this.txtbxusername_reg);
            this.pnuserdetails.Controls.Add(this.lblconfirmpass_reg);
            this.pnuserdetails.Location = new System.Drawing.Point(618, 124);
            this.pnuserdetails.Name = "pnuserdetails";
            this.pnuserdetails.Size = new System.Drawing.Size(484, 231);
            this.pnuserdetails.TabIndex = 1;
            // 
            // lbldob_reg
            // 
            this.lbldob_reg.AutoSize = true;
            this.lbldob_reg.Location = new System.Drawing.Point(29, 85);
            this.lbldob_reg.Name = "lbldob_reg";
            this.lbldob_reg.Size = new System.Drawing.Size(86, 20);
            this.lbldob_reg.TabIndex = 5;
            this.lbldob_reg.Text = "Birth_Date";
            // 
            // dateTimePickerDOB_reg
            // 
            this.dateTimePickerDOB_reg.Location = new System.Drawing.Point(233, 72);
            this.dateTimePickerDOB_reg.Name = "dateTimePickerDOB_reg";
            this.dateTimePickerDOB_reg.Size = new System.Drawing.Size(222, 26);
            this.dateTimePickerDOB_reg.TabIndex = 4;
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.Location = new System.Drawing.Point(29, 32);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(83, 20);
            this.lblusername.TabIndex = 3;
            this.lblusername.Text = "Username";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(29, 146);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Password";
            // 
            // txtbxconfirmpass_reg
            // 
            this.txtbxconfirmpass_reg.Location = new System.Drawing.Point(233, 189);
            this.txtbxconfirmpass_reg.Name = "txtbxconfirmpass_reg";
            this.txtbxconfirmpass_reg.PasswordChar = '*';
            this.txtbxconfirmpass_reg.Size = new System.Drawing.Size(200, 26);
            this.txtbxconfirmpass_reg.TabIndex = 1;
            // 
            // txtbxpassword_reg
            // 
            this.txtbxpassword_reg.Location = new System.Drawing.Point(233, 140);
            this.txtbxpassword_reg.Name = "txtbxpassword_reg";
            this.txtbxpassword_reg.PasswordChar = '*';
            this.txtbxpassword_reg.Size = new System.Drawing.Size(200, 26);
            this.txtbxpassword_reg.TabIndex = 1;
            // 
            // txtbxusername_reg
            // 
            this.txtbxusername_reg.Location = new System.Drawing.Point(233, 26);
            this.txtbxusername_reg.Name = "txtbxusername_reg";
            this.txtbxusername_reg.Size = new System.Drawing.Size(200, 26);
            this.txtbxusername_reg.TabIndex = 1;
            this.txtbxusername_reg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.numblett_only);
            // 
            // lblconfirmpass_reg
            // 
            this.lblconfirmpass_reg.AutoSize = true;
            this.lblconfirmpass_reg.Location = new System.Drawing.Point(29, 195);
            this.lblconfirmpass_reg.Name = "lblconfirmpass_reg";
            this.lblconfirmpass_reg.Size = new System.Drawing.Size(142, 20);
            this.lblconfirmpass_reg.TabIndex = 1;
            this.lblconfirmpass_reg.Text = "Confirm_Password";
            // 
            // dataGridViewUser_reg
            // 
            this.dataGridViewUser_reg.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewUser_reg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUser_reg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.First_Name,
            this.Last_Name,
            this.Contact,
            this.Address,
            this.Username,
            this.Birth_Date,
            this.Password,
            this.Confirm_Password});
            this.dataGridViewUser_reg.Location = new System.Drawing.Point(173, 389);
            this.dataGridViewUser_reg.Name = "dataGridViewUser_reg";
            this.dataGridViewUser_reg.RowHeadersWidth = 62;
            this.dataGridViewUser_reg.RowTemplate.Height = 28;
            this.dataGridViewUser_reg.Size = new System.Drawing.Size(929, 150);
            this.dataGridViewUser_reg.TabIndex = 2;
            this.dataGridViewUser_reg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // First_Name
            // 
            this.First_Name.HeaderText = "First_Name";
            this.First_Name.MinimumWidth = 8;
            this.First_Name.Name = "First_Name";
            this.First_Name.Width = 150;
            // 
            // Last_Name
            // 
            this.Last_Name.HeaderText = "Last_Name";
            this.Last_Name.MinimumWidth = 8;
            this.Last_Name.Name = "Last_Name";
            this.Last_Name.Width = 150;
            // 
            // Contact
            // 
            this.Contact.HeaderText = "Contact";
            this.Contact.MinimumWidth = 8;
            this.Contact.Name = "Contact";
            this.Contact.Width = 150;
            // 
            // Address
            // 
            this.Address.HeaderText = "Address";
            this.Address.MinimumWidth = 8;
            this.Address.Name = "Address";
            this.Address.Width = 150;
            // 
            // Username
            // 
            this.Username.HeaderText = "Username";
            this.Username.MinimumWidth = 8;
            this.Username.Name = "Username";
            this.Username.Width = 150;
            // 
            // Birth_Date
            // 
            this.Birth_Date.HeaderText = "Birth_Date";
            this.Birth_Date.MinimumWidth = 8;
            this.Birth_Date.Name = "Birth_Date";
            this.Birth_Date.Width = 150;
            // 
            // Password
            // 
            this.Password.HeaderText = "Password";
            this.Password.MinimumWidth = 8;
            this.Password.Name = "Password";
            this.Password.Width = 150;
            // 
            // Confirm_Password
            // 
            this.Confirm_Password.HeaderText = "Confirm_Password";
            this.Confirm_Password.MinimumWidth = 8;
            this.Confirm_Password.Name = "Confirm_Password";
            this.Confirm_Password.Width = 150;
            // 
            // btnsave_reg
            // 
            this.btnsave_reg.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnsave_reg.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsave_reg.Location = new System.Drawing.Point(42, 303);
            this.btnsave_reg.Name = "btnsave_reg";
            this.btnsave_reg.Size = new System.Drawing.Size(75, 52);
            this.btnsave_reg.TabIndex = 3;
            this.btnsave_reg.Text = "Save";
            this.btnsave_reg.UseVisualStyleBackColor = false;
            this.btnsave_reg.Click += new System.EventHandler(this.btnsave_reg_Click);
            // 
            // btnexit_reg
            // 
            this.btnexit_reg.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnexit_reg.ForeColor = System.Drawing.SystemColors.Control;
            this.btnexit_reg.Location = new System.Drawing.Point(42, 490);
            this.btnexit_reg.Name = "btnexit_reg";
            this.btnexit_reg.Size = new System.Drawing.Size(75, 49);
            this.btnexit_reg.TabIndex = 3;
            this.btnexit_reg.Text = "Exit";
            this.btnexit_reg.UseVisualStyleBackColor = false;
            this.btnexit_reg.Click += new System.EventHandler(this.btnexit_reg_Click);
            // 
            // btnbook_reg
            // 
            this.btnbook_reg.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnbook_reg.ForeColor = System.Drawing.SystemColors.Control;
            this.btnbook_reg.Location = new System.Drawing.Point(42, 401);
            this.btnbook_reg.Name = "btnbook_reg";
            this.btnbook_reg.Size = new System.Drawing.Size(75, 40);
            this.btnbook_reg.TabIndex = 5;
            this.btnbook_reg.Text = "Book";
            this.btnbook_reg.UseVisualStyleBackColor = false;
            this.btnbook_reg.Click += new System.EventHandler(this.btnbook_reg_Click);
            // 
            // Client_Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1152, 595);
            this.Controls.Add(this.btnbook_reg);
            this.Controls.Add(this.btnexit_reg);
            this.Controls.Add(this.btnsave_reg);
            this.Controls.Add(this.dataGridViewUser_reg);
            this.Controls.Add(this.pnuserdetails);
            this.Controls.Add(this.pncreatefields);
            this.Controls.Add(this.pncreateuser_reg);
            this.Name = "Client_Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Client_Registration";
            this.Load += new System.EventHandler(this.Client_Registration_Load);
            this.pncreateuser_reg.ResumeLayout(false);
            this.pncreateuser_reg.PerformLayout();
            this.pncreatefields.ResumeLayout(false);
            this.pncreatefields.PerformLayout();
            this.pnuserdetails.ResumeLayout(false);
            this.pnuserdetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUser_reg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pncreateuser_reg;
        private System.Windows.Forms.Label lblcreateaccount;
        private System.Windows.Forms.Panel pncreatefields;
        private System.Windows.Forms.TextBox txtbxaddress_reg;
        private System.Windows.Forms.TextBox txtbxcontact_reg;
        private System.Windows.Forms.TextBox txtbxlname_reg;
        private System.Windows.Forms.TextBox txtbxfname_reg;
        private System.Windows.Forms.Label lbladdress_reg;
        private System.Windows.Forms.Label lblcontact_reg;
        private System.Windows.Forms.Label lbllname_reg;
        private System.Windows.Forms.Label lblfname_reg;
        private System.Windows.Forms.Panel pnuserdetails;
        private System.Windows.Forms.Label lblusername;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtbxconfirmpass_reg;
        private System.Windows.Forms.TextBox txtbxpassword_reg;
        private System.Windows.Forms.TextBox txtbxusername_reg;
        private System.Windows.Forms.Label lblconfirmpass_reg;
        private System.Windows.Forms.Label lbldob_reg;
        private System.Windows.Forms.DateTimePicker dateTimePickerDOB_reg;
        private System.Windows.Forms.DataGridView dataGridViewUser_reg;
        private System.Windows.Forms.DataGridViewTextBoxColumn First_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Last_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Contact;
        private System.Windows.Forms.DataGridViewTextBoxColumn Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Birth_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Password;
        private System.Windows.Forms.DataGridViewTextBoxColumn Confirm_Password;
        private System.Windows.Forms.Button btnsave_reg;
        private System.Windows.Forms.Button btnexit_reg;
        private System.Windows.Forms.Button btnbook_reg;
        private System.Windows.Forms.BindingSource bindingSource1;
    }
}