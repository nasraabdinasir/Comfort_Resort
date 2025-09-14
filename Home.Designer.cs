namespace Comfort_Resort
{
    partial class home_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(home_form));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblcom_resorttitle = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.txtbxadminPass = new System.Windows.Forms.TextBox();
            this.txbxadminID = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnAdmin_ID = new System.Windows.Forms.Button();
            this.btnadmin_home = new System.Windows.Forms.Button();
            this.btnexit_home = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnreview_home = new System.Windows.Forms.Button();
            this.btnregister = new System.Windows.Forms.Button();
            this.grpbxcustomer = new System.Windows.Forms.GroupBox();
            this.btnnext_home = new System.Windows.Forms.Button();
            this.txtbxpassclient_home = new System.Windows.Forms.TextBox();
            this.txtbxclient_home = new System.Windows.Forms.TextBox();
            this.btnpassclient_home = new System.Windows.Forms.Button();
            this.btnclientID_home = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.grpbxcustomer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblcom_resorttitle);
            this.panel1.Location = new System.Drawing.Point(339, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(390, 73);
            this.panel1.TabIndex = 0;
            // 
            // lblcom_resorttitle
            // 
            this.lblcom_resorttitle.AutoSize = true;
            this.lblcom_resorttitle.Font = new System.Drawing.Font("Segoe Print", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcom_resorttitle.Location = new System.Drawing.Point(50, 0);
            this.lblcom_resorttitle.Name = "lblcom_resorttitle";
            this.lblcom_resorttitle.Size = new System.Drawing.Size(274, 57);
            this.lblcom_resorttitle.TabIndex = 1;
            this.lblcom_resorttitle.Text = "Comfort Resort";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.groupBox1.Controls.Add(this.btnlogin);
            this.groupBox1.Controls.Add(this.txtbxadminPass);
            this.groupBox1.Controls.Add(this.txbxadminID);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.btnAdmin_ID);
            this.groupBox1.Location = new System.Drawing.Point(152, 125);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(359, 241);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Administrator";
            // 
            // btnlogin
            // 
            this.btnlogin.Location = new System.Drawing.Point(212, 183);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(119, 39);
            this.btnlogin.TabIndex = 2;
            this.btnlogin.Text = "Log In";
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // txtbxadminPass
            // 
            this.txtbxadminPass.Location = new System.Drawing.Point(187, 120);
            this.txtbxadminPass.Name = "txtbxadminPass";
            this.txtbxadminPass.PasswordChar = '*';
            this.txtbxadminPass.Size = new System.Drawing.Size(144, 26);
            this.txtbxadminPass.TabIndex = 1;
            // 
            // txbxadminID
            // 
            this.txbxadminID.Location = new System.Drawing.Point(187, 52);
            this.txbxadminID.Name = "txbxadminID";
            this.txbxadminID.Size = new System.Drawing.Size(144, 26);
            this.txbxadminID.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(36, 107);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(119, 39);
            this.button2.TabIndex = 0;
            this.button2.Text = "Password";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnAdmin_ID
            // 
            this.btnAdmin_ID.Location = new System.Drawing.Point(36, 45);
            this.btnAdmin_ID.Name = "btnAdmin_ID";
            this.btnAdmin_ID.Size = new System.Drawing.Size(113, 40);
            this.btnAdmin_ID.TabIndex = 0;
            this.btnAdmin_ID.Text = "Admin_ID";
            this.btnAdmin_ID.UseVisualStyleBackColor = true;
            // 
            // btnadmin_home
            // 
            this.btnadmin_home.Location = new System.Drawing.Point(12, 245);
            this.btnadmin_home.Name = "btnadmin_home";
            this.btnadmin_home.Size = new System.Drawing.Size(119, 39);
            this.btnadmin_home.TabIndex = 3;
            this.btnadmin_home.Text = "Administrator";
            this.btnadmin_home.UseVisualStyleBackColor = true;
            this.btnadmin_home.Click += new System.EventHandler(this.btnadmin_home_Click);
            // 
            // btnexit_home
            // 
            this.btnexit_home.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnexit_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnexit_home.ForeColor = System.Drawing.SystemColors.Control;
            this.btnexit_home.Location = new System.Drawing.Point(474, 27);
            this.btnexit_home.Name = "btnexit_home";
            this.btnexit_home.Size = new System.Drawing.Size(75, 41);
            this.btnexit_home.TabIndex = 4;
            this.btnexit_home.Text = "Exit";
            this.btnexit_home.UseVisualStyleBackColor = false;
            this.btnexit_home.Click += new System.EventHandler(this.btnexit_home_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btnreview_home);
            this.panel2.Controls.Add(this.btnregister);
            this.panel2.Controls.Add(this.btnexit_home);
            this.panel2.Location = new System.Drawing.Point(472, 428);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(610, 103);
            this.panel2.TabIndex = 5;
            // 
            // btnreview_home
            // 
            this.btnreview_home.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnreview_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnreview_home.ForeColor = System.Drawing.SystemColors.Control;
            this.btnreview_home.Location = new System.Drawing.Point(251, 27);
            this.btnreview_home.Name = "btnreview_home";
            this.btnreview_home.Size = new System.Drawing.Size(96, 41);
            this.btnreview_home.TabIndex = 7;
            this.btnreview_home.Text = "Review";
            this.btnreview_home.UseVisualStyleBackColor = false;
            this.btnreview_home.Click += new System.EventHandler(this.btnreview_home_Click);
            // 
            // btnregister
            // 
            this.btnregister.BackColor = System.Drawing.Color.Black;
            this.btnregister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnregister.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnregister.Location = new System.Drawing.Point(39, 27);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(103, 41);
            this.btnregister.TabIndex = 6;
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = false;
            this.btnregister.Click += new System.EventHandler(this.btnregister_Click);
            // 
            // grpbxcustomer
            // 
            this.grpbxcustomer.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.grpbxcustomer.Controls.Add(this.btnnext_home);
            this.grpbxcustomer.Controls.Add(this.txtbxpassclient_home);
            this.grpbxcustomer.Controls.Add(this.txtbxclient_home);
            this.grpbxcustomer.Controls.Add(this.btnpassclient_home);
            this.grpbxcustomer.Controls.Add(this.btnclientID_home);
            this.grpbxcustomer.Location = new System.Drawing.Point(757, 125);
            this.grpbxcustomer.Name = "grpbxcustomer";
            this.grpbxcustomer.Size = new System.Drawing.Size(359, 241);
            this.grpbxcustomer.TabIndex = 1;
            this.grpbxcustomer.TabStop = false;
            this.grpbxcustomer.Text = "Sign In";
            // 
            // btnnext_home
            // 
            this.btnnext_home.Location = new System.Drawing.Point(256, 178);
            this.btnnext_home.Name = "btnnext_home";
            this.btnnext_home.Size = new System.Drawing.Size(75, 44);
            this.btnnext_home.TabIndex = 2;
            this.btnnext_home.Text = "Next";
            this.btnnext_home.UseVisualStyleBackColor = true;
            this.btnnext_home.Click += new System.EventHandler(this.btnnext_home_Click);
            // 
            // txtbxpassclient_home
            // 
            this.txtbxpassclient_home.Location = new System.Drawing.Point(187, 120);
            this.txtbxpassclient_home.Name = "txtbxpassclient_home";
            this.txtbxpassclient_home.PasswordChar = '*';
            this.txtbxpassclient_home.Size = new System.Drawing.Size(144, 26);
            this.txtbxpassclient_home.TabIndex = 1;
            // 
            // txtbxclient_home
            // 
            this.txtbxclient_home.Location = new System.Drawing.Point(187, 52);
            this.txtbxclient_home.Name = "txtbxclient_home";
            this.txtbxclient_home.Size = new System.Drawing.Size(144, 26);
            this.txtbxclient_home.TabIndex = 1;
            // 
            // btnpassclient_home
            // 
            this.btnpassclient_home.Location = new System.Drawing.Point(36, 107);
            this.btnpassclient_home.Name = "btnpassclient_home";
            this.btnpassclient_home.Size = new System.Drawing.Size(119, 39);
            this.btnpassclient_home.TabIndex = 0;
            this.btnpassclient_home.Text = "Password";
            this.btnpassclient_home.UseVisualStyleBackColor = true;
            // 
            // btnclientID_home
            // 
            this.btnclientID_home.Location = new System.Drawing.Point(36, 45);
            this.btnclientID_home.Name = "btnclientID_home";
            this.btnclientID_home.Size = new System.Drawing.Size(113, 40);
            this.btnclientID_home.TabIndex = 0;
            this.btnclientID_home.Text = "Client_ID";
            this.btnclientID_home.UseVisualStyleBackColor = true;
            // 
            // home_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1147, 558);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnadmin_home);
            this.Controls.Add(this.grpbxcustomer);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Name = "home_form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home_Page";
            this.Load += new System.EventHandler(this.home_form_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.grpbxcustomer.ResumeLayout(false);
            this.grpbxcustomer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblcom_resorttitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.TextBox txtbxadminPass;
        private System.Windows.Forms.TextBox txbxadminID;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnAdmin_ID;
        private System.Windows.Forms.Button btnadmin_home;
        private System.Windows.Forms.Button btnexit_home;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.GroupBox grpbxcustomer;
        private System.Windows.Forms.TextBox txtbxpassclient_home;
        private System.Windows.Forms.TextBox txtbxclient_home;
        private System.Windows.Forms.Button btnpassclient_home;
        private System.Windows.Forms.Button btnclientID_home;
        private System.Windows.Forms.Button btnnext_home;
        private System.Windows.Forms.Button btnreview_home;
    }
}

