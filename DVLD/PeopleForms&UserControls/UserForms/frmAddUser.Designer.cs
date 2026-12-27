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
            this.btnPrevious = new DVLD.SlateDarkButton();
            this.uctrlLoginInfo1 = new DVLD.PeopleForms_UserControls.UserForms.uctrlLoginInfo();
            this.btnClose = new DVLD.SlateDarkButton();
            this.btnSave = new DVLD.SlateDarkButton();
            this.errorUserNameProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.errorConfirmPasswordProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.stcPersonInfo.SuspendLayout();
            this.tpPersonalInfo.SuspendLayout();
            this.tpLoginInfo.SuspendLayout();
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
            this.tpLoginInfo.Controls.Add(this.btnPrevious);
            this.tpLoginInfo.Controls.Add(this.uctrlLoginInfo1);
            this.tpLoginInfo.ForeColor = System.Drawing.Color.White;
            this.tpLoginInfo.Location = new System.Drawing.Point(4, 38);
            this.tpLoginInfo.Name = "tpLoginInfo";
            this.tpLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpLoginInfo.Size = new System.Drawing.Size(1763, 973);
            this.tpLoginInfo.TabIndex = 1;
            this.tpLoginInfo.Text = "Login Info";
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
            // uctrlLoginInfo1
            // 
            this.uctrlLoginInfo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlLoginInfo1.ConfirmPassword = "";
            this.uctrlLoginInfo1.ID = ((short)(-1));
            this.uctrlLoginInfo1.IsActive = false;
            this.uctrlLoginInfo1.Location = new System.Drawing.Point(64, 60);
            this.uctrlLoginInfo1.Name = "uctrlLoginInfo1";
            this.uctrlLoginInfo1.Password = "";
            this.uctrlLoginInfo1.Size = new System.Drawing.Size(1612, 795);
            this.uctrlLoginInfo1.TabIndex = 207;
            this.uctrlLoginInfo1.UserName = "";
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
        private SlateDarkButton btnPrevious;
        private System.Windows.Forms.ErrorProvider errorUserNameProvider;
        private System.Windows.Forms.ErrorProvider errorConfirmPasswordProvider;
        private UserForms.uctrlLoginInfo uctrlLoginInfo1;
    }
}