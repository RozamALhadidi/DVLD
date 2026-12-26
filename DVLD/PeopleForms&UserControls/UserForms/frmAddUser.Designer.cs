namespace DVLD.PeopleForms_UserControls
{
    partial class frmAddUser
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
            this.crownLabel9 = new ReaLTaiizor.Controls.CrownLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.stcPersonInfo = new DVLD.SlateTabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new DVLD.SlateDarkButton();
            this.uctrlPersonDetailsWithFilter1 = new DVLD.PeopleForms_UserControls.PersonForms.uctrlPersonDetailsWithFilter();
            this.tpLoginInfo = new System.Windows.Forms.TabPage();
            this.slatePanel2 = new SlatePanel();
            this.crownLabel1 = new ReaLTaiizor.Controls.CrownLabel();
            this.slatePanel1 = new SlatePanel();
            this.crownLabel17 = new System.Windows.Forms.Label();
            this.lblPasswordRules = new System.Windows.Forms.Label();
            this.crownLabel2 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.chkbIsActive = new ReaLTaiizor.Controls.CheckBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tbConfirmPassword = new DVLD.SlateTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbPassword = new DVLD.SlateTextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.tbUsername = new DVLD.SlateTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnPrevious = new DVLD.SlateDarkButton();
            this.btnClose = new DVLD.SlateDarkButton();
            this.btnSave = new DVLD.SlateDarkButton();
            this.errorUserNameProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.errorConfirmPasswordProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.stcPersonInfo.SuspendLayout();
            this.tpPersonalInfo.SuspendLayout();
            this.tpLoginInfo.SuspendLayout();
            this.slatePanel2.SuspendLayout();
            this.slatePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorUserNameProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorConfirmPasswordProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // crownLabel9
            // 
            this.crownLabel9.AutoSize = true;
            this.crownLabel9.Font = new System.Drawing.Font("Alexandria", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.crownLabel9.Location = new System.Drawing.Point(789, 24);
            this.crownLabel9.Name = "crownLabel9";
            this.crownLabel9.Size = new System.Drawing.Size(449, 97);
            this.crownLabel9.TabIndex = 202;
            this.crownLabel9.Text = "Add New User";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.panel1.Font = new System.Drawing.Font("Tahoma", 2.142857F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(846, 124);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 10);
            this.panel1.TabIndex = 203;
            // 
            // stcPersonInfo
            // 
            this.stcPersonInfo.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.stcPersonInfo.ControlBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.stcPersonInfo.Controls.Add(this.tpPersonalInfo);
            this.stcPersonInfo.Controls.Add(this.tpLoginInfo);
            this.stcPersonInfo.Font = new System.Drawing.Font("Arial Narrow", 8.142858F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stcPersonInfo.HoverTabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.stcPersonInfo.InactiveTabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.stcPersonInfo.Location = new System.Drawing.Point(120, 167);
            this.stcPersonInfo.Name = "stcPersonInfo";
            this.stcPersonInfo.Padding = new System.Drawing.Point(16, 8);
            this.stcPersonInfo.PageBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.stcPersonInfo.SelectedIndex = 0;
            this.stcPersonInfo.Size = new System.Drawing.Size(1771, 1015);
            this.stcPersonInfo.TabIndex = 0;
            // 
            // tpPersonalInfo
            // 
            this.tpPersonalInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tpPersonalInfo.Controls.Add(this.btnNext);
            this.tpPersonalInfo.Controls.Add(this.uctrlPersonDetailsWithFilter1);
            this.tpPersonalInfo.ForeColor = System.Drawing.Color.White;
            this.tpPersonalInfo.Location = new System.Drawing.Point(4, 38);
            this.tpPersonalInfo.Name = "tpPersonalInfo";
            this.tpPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPersonalInfo.Size = new System.Drawing.Size(1763, 973);
            this.tpPersonalInfo.TabIndex = 0;
            this.tpPersonalInfo.Text = "Personal Info";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnNext.Image = global::DVLD.Properties.Resources.right;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.Location = new System.Drawing.Point(1340, 865);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(251, 68);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // uctrlPersonDetailsWithFilter1
            // 
            this.uctrlPersonDetailsWithFilter1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlPersonDetailsWithFilter1.Font = new System.Drawing.Font("Corbel Light", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uctrlPersonDetailsWithFilter1.Location = new System.Drawing.Point(44, 9);
            this.uctrlPersonDetailsWithFilter1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.uctrlPersonDetailsWithFilter1.Name = "uctrlPersonDetailsWithFilter1";
            this.uctrlPersonDetailsWithFilter1.Size = new System.Drawing.Size(1691, 857);
            this.uctrlPersonDetailsWithFilter1.TabIndex = 0;
            // 
            // tpLoginInfo
            // 
            this.tpLoginInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tpLoginInfo.Controls.Add(this.slatePanel2);
            this.tpLoginInfo.Controls.Add(this.slatePanel1);
            this.tpLoginInfo.Controls.Add(this.btnPrevious);
            this.tpLoginInfo.ForeColor = System.Drawing.Color.White;
            this.tpLoginInfo.Location = new System.Drawing.Point(4, 38);
            this.tpLoginInfo.Name = "tpLoginInfo";
            this.tpLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpLoginInfo.Size = new System.Drawing.Size(1763, 973);
            this.tpLoginInfo.TabIndex = 1;
            this.tpLoginInfo.Text = "Login Info";
            // 
            // slatePanel2
            // 
            this.slatePanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.slatePanel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slatePanel2.BorderThickness = 2;
            this.slatePanel2.Controls.Add(this.crownLabel1);
            this.slatePanel2.Location = new System.Drawing.Point(155, 57);
            this.slatePanel2.Name = "slatePanel2";
            this.slatePanel2.Size = new System.Drawing.Size(297, 83);
            this.slatePanel2.TabIndex = 250;
            // 
            // crownLabel1
            // 
            this.crownLabel1.AutoSize = true;
            this.crownLabel1.Font = new System.Drawing.Font("Alexandria", 15.85714F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.crownLabel1.Location = new System.Drawing.Point(39, 10);
            this.crownLabel1.Name = "crownLabel1";
            this.crownLabel1.Size = new System.Drawing.Size(219, 64);
            this.crownLabel1.TabIndex = 202;
            this.crownLabel1.Text = "Login Info";
            // 
            // slatePanel1
            // 
            this.slatePanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.slatePanel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slatePanel1.BorderThickness = 2;
            this.slatePanel1.Controls.Add(this.crownLabel17);
            this.slatePanel1.Controls.Add(this.lblPasswordRules);
            this.slatePanel1.Controls.Add(this.crownLabel2);
            this.slatePanel1.Controls.Add(this.pictureBox4);
            this.slatePanel1.Controls.Add(this.pictureBox1);
            this.slatePanel1.Controls.Add(this.chkbIsActive);
            this.slatePanel1.Controls.Add(this.pictureBox5);
            this.slatePanel1.Controls.Add(this.label3);
            this.slatePanel1.Controls.Add(this.pictureBox2);
            this.slatePanel1.Controls.Add(this.tbConfirmPassword);
            this.slatePanel1.Controls.Add(this.label2);
            this.slatePanel1.Controls.Add(this.tbPassword);
            this.slatePanel1.Controls.Add(this.lblID);
            this.slatePanel1.Controls.Add(this.tbUsername);
            this.slatePanel1.Controls.Add(this.label1);
            this.slatePanel1.Controls.Add(this.pictureBox3);
            this.slatePanel1.Location = new System.Drawing.Point(117, 103);
            this.slatePanel1.Name = "slatePanel1";
            this.slatePanel1.Size = new System.Drawing.Size(1498, 707);
            this.slatePanel1.TabIndex = 280;
            // 
            // crownLabel17
            // 
            this.crownLabel17.AutoSize = true;
            this.crownLabel17.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel17.ForeColor = System.Drawing.Color.White;
            this.crownLabel17.Location = new System.Drawing.Point(144, 103);
            this.crownLabel17.Name = "crownLabel17";
            this.crownLabel17.Size = new System.Drawing.Size(131, 49);
            this.crownLabel17.TabIndex = 265;
            this.crownLabel17.Text = "User ID:";
            // 
            // lblPasswordRules
            // 
            this.lblPasswordRules.AutoSize = true;
            this.lblPasswordRules.Font = new System.Drawing.Font("Alexandria", 8.142858F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordRules.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPasswordRules.Location = new System.Drawing.Point(765, 338);
            this.lblPasswordRules.Name = "lblPasswordRules";
            this.lblPasswordRules.Size = new System.Drawing.Size(0, 34);
            this.lblPasswordRules.TabIndex = 264;
            // 
            // crownLabel2
            // 
            this.crownLabel2.AutoSize = true;
            this.crownLabel2.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.crownLabel2.Location = new System.Drawing.Point(144, 332);
            this.crownLabel2.Name = "crownLabel2";
            this.crownLabel2.Size = new System.Drawing.Size(161, 49);
            this.crownLabel2.TabIndex = 269;
            this.crownLabel2.Text = "Password";
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::DVLD.Properties.Resources.user_permissions__1_;
            this.pictureBox4.Location = new System.Drawing.Point(354, 551);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(66, 62);
            this.pictureBox4.TabIndex = 279;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.circle_user__2_;
            this.pictureBox1.Location = new System.Drawing.Point(350, 207);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 40);
            this.pictureBox1.TabIndex = 270;
            this.pictureBox1.TabStop = false;
            // 
            // chkbIsActive
            // 
            this.chkbIsActive.Checked = false;
            this.chkbIsActive.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(76)))), ((int)(((byte)(85)))));
            this.chkbIsActive.CheckedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(76)))), ((int)(((byte)(85)))));
            this.chkbIsActive.CheckedDisabledColor = System.Drawing.Color.Gray;
            this.chkbIsActive.CheckedEnabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.chkbIsActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkbIsActive.Enable = true;
            this.chkbIsActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkbIsActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(125)))), ((int)(((byte)(132)))));
            this.chkbIsActive.Location = new System.Drawing.Point(458, 565);
            this.chkbIsActive.Name = "chkbIsActive";
            this.chkbIsActive.Size = new System.Drawing.Size(138, 16);
            this.chkbIsActive.TabIndex = 278;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::DVLD.Properties.Resources.key__4_;
            this.pictureBox5.Location = new System.Drawing.Point(350, 321);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(66, 62);
            this.pictureBox5.TabIndex = 268;
            this.pictureBox5.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label3.Location = new System.Drawing.Point(161, 551);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 49);
            this.label3.TabIndex = 277;
            this.label3.Text = "Is Active";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLD.Properties.Resources.credit_card_buyer;
            this.pictureBox2.Location = new System.Drawing.Point(346, 99);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(53, 53);
            this.pictureBox2.TabIndex = 266;
            this.pictureBox2.TabStop = false;
            // 
            // tbConfirmPassword
            // 
            this.tbConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tbConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbConfirmPassword.Font = new System.Drawing.Font("Alexandria", 10F);
            this.tbConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbConfirmPassword.Location = new System.Drawing.Point(458, 462);
            this.tbConfirmPassword.Name = "tbConfirmPassword";
            this.tbConfirmPassword.Size = new System.Drawing.Size(260, 36);
            this.tbConfirmPassword.TabIndex = 276;
            this.tbConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.tbConfirmPassword_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label2.Location = new System.Drawing.Point(144, 208);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 49);
            this.label2.TabIndex = 271;
            this.label2.Text = "UserName";
            // 
            // tbPassword
            // 
            this.tbPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tbPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPassword.Font = new System.Drawing.Font("Alexandria", 10F);
            this.tbPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbPassword.Location = new System.Drawing.Point(454, 338);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(260, 36);
            this.tbPassword.TabIndex = 275;
            this.tbPassword.TextChanged += new System.EventHandler(this.tbPassword_TextChanged);
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblID.Location = new System.Drawing.Point(441, 99);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(74, 49);
            this.lblID.TabIndex = 267;
            this.lblID.Text = "????";
            // 
            // tbUsername
            // 
            this.tbUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.tbUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbUsername.Font = new System.Drawing.Font("Alexandria", 10F);
            this.tbUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbUsername.Location = new System.Drawing.Point(454, 223);
            this.tbUsername.Name = "tbUsername";
            this.tbUsername.Size = new System.Drawing.Size(260, 36);
            this.tbUsername.TabIndex = 274;
            this.tbUsername.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbUsername_KeyPress);
            this.tbUsername.Validating += new System.ComponentModel.CancelEventHandler(this.tbUsername_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Alexandria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label1.Location = new System.Drawing.Point(29, 444);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(286, 49);
            this.label1.TabIndex = 273;
            this.label1.Text = "Confirm Password";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::DVLD.Properties.Resources.key__3_1;
            this.pictureBox3.Location = new System.Drawing.Point(354, 445);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(66, 62);
            this.pictureBox3.TabIndex = 272;
            this.pictureBox3.TabStop = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPrevious.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.Image = global::DVLD.Properties.Resources.left;
            this.btnPrevious.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrevious.Location = new System.Drawing.Point(1340, 861);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(251, 68);
            this.btnPrevious.TabIndex = 206;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.cross_circle__4_;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1098, 1199);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(251, 68);
            this.btnClose.TabIndex = 204;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Image = global::DVLD.Properties.Resources.disk__1_;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(1464, 1199);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(251, 68);
            this.btnSave.TabIndex = 205;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorUserNameProvider
            // 
            this.errorUserNameProvider.ContainerControl = this;
            // 
            // errorConfirmPasswordProvider
            // 
            this.errorConfirmPasswordProvider.ContainerControl = this;
            // 
            // frmAddUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1967, 1288);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.crownLabel9);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.stcPersonInfo);
            this.Name = "frmAddUser";
            this.Text = "frmAddUser";
            this.stcPersonInfo.ResumeLayout(false);
            this.tpPersonalInfo.ResumeLayout(false);
            this.tpLoginInfo.ResumeLayout(false);
            this.slatePanel2.ResumeLayout(false);
            this.slatePanel2.PerformLayout();
            this.slatePanel1.ResumeLayout(false);
            this.slatePanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorUserNameProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorConfirmPasswordProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SlateTabControl stcPersonInfo;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.TabPage tpLoginInfo;
        private ReaLTaiizor.Controls.CrownLabel crownLabel9;
        private System.Windows.Forms.Panel panel1;
        private PersonForms.uctrlPersonDetailsWithFilter uctrlPersonDetailsWithFilter1;
        private SlateDarkButton btnNext;
        private SlateDarkButton btnClose;
        private SlateDarkButton btnSave;
        private SlatePanel slatePanel2;
        private SlateDarkButton btnPrevious;
        private ReaLTaiizor.Controls.CrownLabel crownLabel1;
        private System.Windows.Forms.ErrorProvider errorUserNameProvider;
        private SlatePanel slatePanel1;
        private System.Windows.Forms.Label crownLabel17;
        private System.Windows.Forms.Label crownLabel2;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ReaLTaiizor.Controls.CheckBox chkbIsActive;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private SlateTextBox tbConfirmPassword;
        private System.Windows.Forms.Label label2;
        private SlateTextBox tbPassword;
        private System.Windows.Forms.Label lblID;
        private SlateTextBox tbUsername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ErrorProvider errorConfirmPasswordProvider;
        private System.Windows.Forms.Label lblPasswordRules;
    }
}