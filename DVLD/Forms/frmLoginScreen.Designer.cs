namespace DVLD.Forms
{
    partial class frmLoginScreen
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
            this.slatePanel1 = new SlatePanel();
            this.lblProgress = new DVLD.SlateLabel();
            this.progbarLogin = new DVLD.SlateProgressBar();
            this.lblVersion = new DVLD.SlateLabel();
            this.btnEye = new DVLD.SlateEyeButton();
            this.btnClose = new DVLD.SlateDarkButton();
            this.chkRememberMe = new DVLD.SlateCheckBox();
            this.btnLogin = new DVLD.SlateDarkButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.slateLabel2 = new DVLD.SlateLabel();
            this.txtPassword = new DVLD.SlateTextBox();
            this.slateLabel1 = new DVLD.SlateLabel();
            this.txtUsername = new DVLD.SlateTextBox();
            this.lblTtile = new DVLD.SlateLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.slatePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // slatePanel1
            // 
            this.slatePanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.slatePanel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slatePanel1.BorderThickness = 7;
            this.slatePanel1.Controls.Add(this.lblProgress);
            this.slatePanel1.Controls.Add(this.progbarLogin);
            this.slatePanel1.Controls.Add(this.lblVersion);
            this.slatePanel1.Controls.Add(this.btnEye);
            this.slatePanel1.Controls.Add(this.btnClose);
            this.slatePanel1.Controls.Add(this.chkRememberMe);
            this.slatePanel1.Controls.Add(this.btnLogin);
            this.slatePanel1.Controls.Add(this.pictureBox2);
            this.slatePanel1.Controls.Add(this.pictureBox3);
            this.slatePanel1.Controls.Add(this.slateLabel2);
            this.slatePanel1.Controls.Add(this.txtPassword);
            this.slatePanel1.Controls.Add(this.slateLabel1);
            this.slatePanel1.Controls.Add(this.txtUsername);
            this.slatePanel1.Controls.Add(this.lblTtile);
            this.slatePanel1.Controls.Add(this.panel1);
            this.slatePanel1.Controls.Add(this.pictureBox1);
            this.slatePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.slatePanel1.Location = new System.Drawing.Point(0, 0);
            this.slatePanel1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.slatePanel1.Name = "slatePanel1";
            this.slatePanel1.Padding = new System.Windows.Forms.Padding(7);
            this.slatePanel1.Size = new System.Drawing.Size(1800, 900);
            this.slatePanel1.TabIndex = 1;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgress.Font = new System.Drawing.Font("Alexandria", 9.857142F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblProgress.Location = new System.Drawing.Point(1183, 617);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(0, 40);
            this.lblProgress.TabIndex = 282;
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblProgress.Underline = false;
            this.lblProgress.UnderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblProgress.UnderlineThickness = 3;
            this.lblProgress.UseMnemonic = false;
            // 
            // progbarLogin
            // 
            this.progbarLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.progbarLogin.CornerRadius = 6;
            this.progbarLogin.Location = new System.Drawing.Point(1180, 670);
            this.progbarLogin.Maximum = 100;
            this.progbarLogin.Minimum = 0;
            this.progbarLogin.Name = "progbarLogin";
            this.progbarLogin.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.progbarLogin.Size = new System.Drawing.Size(408, 78);
            this.progbarLogin.TabIndex = 281;
            this.progbarLogin.Text = "slateProgressBar1";
            this.progbarLogin.TrackBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.progbarLogin.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.progbarLogin.Value = 0;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Font = new System.Drawing.Font("Alexandria", 9.857142F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblVersion.Location = new System.Drawing.Point(747, 826);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(141, 40);
            this.lblVersion.TabIndex = 280;
            this.lblVersion.Text = "Version 1.2";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblVersion.Underline = false;
            this.lblVersion.UnderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblVersion.UnderlineThickness = 3;
            this.lblVersion.UseMnemonic = false;
            // 
            // btnEye
            // 
            this.btnEye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnEye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEye.Location = new System.Drawing.Point(1594, 267);
            this.btnEye.Name = "btnEye";
            this.btnEye.Revealed = false;
            this.btnEye.Size = new System.Drawing.Size(47, 38);
            this.btnEye.TabIndex = 279;
            this.btnEye.TabStop = false;
            this.btnEye.Text = "slateEyeButton1";
            this.btnEye.Click += new System.EventHandler(this.btnEye_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnClose.Image = global::DVLD.Properties.Resources.cross_circle__1_;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1697, 39);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(66, 56);
            this.btnClose.TabIndex = 278;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkRememberMe.Checked = false;
            this.chkRememberMe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRememberMe.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold);
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.chkRememberMe.Location = new System.Drawing.Point(1340, 344);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(265, 53);
            this.chkRememberMe.TabIndex = 277;
            this.chkRememberMe.Text = "Remember Me";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnLogin.Image = global::DVLD.Properties.Resources.entrance;
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.Location = new System.Drawing.Point(1422, 426);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(166, 60);
            this.btnLogin.TabIndex = 276;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLD.Properties.Resources.circle_user__2_;
            this.pictureBox2.Location = new System.Drawing.Point(1270, 178);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(44, 40);
            this.pictureBox2.TabIndex = 273;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::DVLD.Properties.Resources.key__3_1;
            this.pictureBox3.Location = new System.Drawing.Point(1268, 269);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(66, 62);
            this.pictureBox3.TabIndex = 274;
            this.pictureBox3.TabStop = false;
            // 
            // slateLabel2
            // 
            this.slateLabel2.AutoSize = true;
            this.slateLabel2.BackColor = System.Drawing.Color.Transparent;
            this.slateLabel2.Font = new System.Drawing.Font("Alexandria", 14.14286F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slateLabel2.ForeColor = System.Drawing.Color.White;
            this.slateLabel2.Location = new System.Drawing.Point(1040, 248);
            this.slateLabel2.Name = "slateLabel2";
            this.slateLabel2.Size = new System.Drawing.Size(203, 59);
            this.slateLabel2.TabIndex = 6;
            this.slateLabel2.Text = "Password:";
            this.slateLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.slateLabel2.Underline = false;
            this.slateLabel2.UnderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slateLabel2.UnderlineThickness = 3;
            this.slateLabel2.UseMnemonic = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Alexandria", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtPassword.Location = new System.Drawing.Point(1340, 269);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(248, 36);
            this.txtPassword.TabIndex = 5;
            // 
            // slateLabel1
            // 
            this.slateLabel1.AutoSize = true;
            this.slateLabel1.BackColor = System.Drawing.Color.Transparent;
            this.slateLabel1.Font = new System.Drawing.Font("Alexandria", 14.14286F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slateLabel1.ForeColor = System.Drawing.Color.White;
            this.slateLabel1.Location = new System.Drawing.Point(1040, 169);
            this.slateLabel1.Name = "slateLabel1";
            this.slateLabel1.Size = new System.Drawing.Size(209, 59);
            this.slateLabel1.TabIndex = 4;
            this.slateLabel1.Text = "Username:";
            this.slateLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.slateLabel1.Underline = false;
            this.slateLabel1.UnderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slateLabel1.UnderlineThickness = 3;
            this.slateLabel1.UseMnemonic = false;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Alexandria", 10F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtUsername.Location = new System.Drawing.Point(1340, 178);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(248, 36);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUsername_KeyPress);
            // 
            // lblTtile
            // 
            this.lblTtile.AutoSize = true;
            this.lblTtile.BackColor = System.Drawing.Color.Transparent;
            this.lblTtile.Font = new System.Drawing.Font("Alexandria", 20.14286F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTtile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblTtile.Location = new System.Drawing.Point(124, 128);
            this.lblTtile.Name = "lblTtile";
            this.lblTtile.Size = new System.Drawing.Size(613, 332);
            this.lblTtile.TabIndex = 2;
            this.lblTtile.Text = "WELCOME TO \r\n DRIVING & VEHICLE \r\nLICENSE DEPARTMENT \r\n(DVLD) SYSTEM";
            this.lblTtile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTtile.Underline = false;
            this.lblTtile.UnderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblTtile.UnderlineThickness = 3;
            this.lblTtile.UseMnemonic = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.panel1.Location = new System.Drawing.Point(906, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(16, 890);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::DVLD.Properties.Resources.Login_Screen_4K;
            this.pictureBox1.Location = new System.Drawing.Point(7, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(900, 886);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // frmLoginScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1800, 900);
            this.Controls.Add(this.slatePanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLoginScreen";
            this.Text = "Form1";
            this.slatePanel1.ResumeLayout(false);
            this.slatePanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private SlatePanel slatePanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private SlateLabel lblTtile;
        private SlateLabel slateLabel2;
        private SlateTextBox txtPassword;
        private SlateLabel slateLabel1;
        private SlateTextBox txtUsername;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private SlateDarkButton btnLogin;
        private SlateCheckBox chkRememberMe;
        private SlateDarkButton btnClose;
        private SlateEyeButton btnEye;
        private SlateLabel lblVersion;
        private SlateProgressBar progbarLogin;
        private SlateLabel lblProgress;
    }
}