namespace DVLD.PeopleForms_UserControls
{
    partial class frmEditUser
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
            this.stcPersonInfo = new DVLD.SlateTabControl();
            this.tbPersonalInfo = new System.Windows.Forms.TabPage();
            this.uctrlPersonDetailsWithFilter1 = new DVLD.PeopleForms_UserControls.PersonForms.uctrlPersonDetailsWithFilter();
            this.btnNext = new DVLD.SlateDarkButton();
            this.tbLoginInfo = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.crownLabel9 = new ReaLTaiizor.Controls.CrownLabel();
            this.btnClose = new DVLD.SlateDarkButton();
            this.btnSave = new DVLD.SlateDarkButton();
            this.uctrlLoginInfo1 = new DVLD.PeopleForms_UserControls.UserForms.uctrlLoginInfo();
            this.btnPrevious = new DVLD.SlateDarkButton();
            this.stcPersonInfo.SuspendLayout();
            this.tbPersonalInfo.SuspendLayout();
            this.tbLoginInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // stcPersonInfo
            // 
            this.stcPersonInfo.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.stcPersonInfo.ControlBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.stcPersonInfo.Controls.Add(this.tbPersonalInfo);
            this.stcPersonInfo.Controls.Add(this.tbLoginInfo);
            this.stcPersonInfo.HoverTabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.stcPersonInfo.InactiveTabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.stcPersonInfo.Location = new System.Drawing.Point(45, 136);
            this.stcPersonInfo.Name = "stcPersonInfo";
            this.stcPersonInfo.Padding = new System.Drawing.Point(16, 8);
            this.stcPersonInfo.PageBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.stcPersonInfo.SelectedIndex = 0;
            this.stcPersonInfo.Size = new System.Drawing.Size(1825, 1044);
            this.stcPersonInfo.TabIndex = 0;
            // 
            // tbPersonalInfo
            // 
            this.tbPersonalInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tbPersonalInfo.Controls.Add(this.uctrlPersonDetailsWithFilter1);
            this.tbPersonalInfo.Controls.Add(this.btnNext);
            this.tbPersonalInfo.ForeColor = System.Drawing.Color.White;
            this.tbPersonalInfo.Location = new System.Drawing.Point(4, 38);
            this.tbPersonalInfo.Name = "tbPersonalInfo";
            this.tbPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbPersonalInfo.Size = new System.Drawing.Size(1817, 1002);
            this.tbPersonalInfo.TabIndex = 1;
            this.tbPersonalInfo.Text = "Personal Info";
            // 
            // uctrlPersonDetailsWithFilter1
            // 
            this.uctrlPersonDetailsWithFilter1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlPersonDetailsWithFilter1.Location = new System.Drawing.Point(65, 27);
            this.uctrlPersonDetailsWithFilter1.Name = "uctrlPersonDetailsWithFilter1";
            this.uctrlPersonDetailsWithFilter1.Size = new System.Drawing.Size(1674, 855);
            this.uctrlPersonDetailsWithFilter1.TabIndex = 0;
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
            this.btnNext.Location = new System.Drawing.Point(1374, 888);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(251, 68);
            this.btnNext.TabIndex = 206;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tbLoginInfo
            // 
            this.tbLoginInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tbLoginInfo.Controls.Add(this.btnPrevious);
            this.tbLoginInfo.Controls.Add(this.uctrlLoginInfo1);
            this.tbLoginInfo.ForeColor = System.Drawing.Color.White;
            this.tbLoginInfo.Location = new System.Drawing.Point(4, 38);
            this.tbLoginInfo.Name = "tbLoginInfo";
            this.tbLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbLoginInfo.Size = new System.Drawing.Size(1817, 1002);
            this.tbLoginInfo.TabIndex = 2;
            this.tbLoginInfo.Text = "User Info";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.panel1.Font = new System.Drawing.Font("Tahoma", 2.142857F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(849, 136);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(281, 10);
            this.panel1.TabIndex = 205;
            // 
            // crownLabel9
            // 
            this.crownLabel9.AutoSize = true;
            this.crownLabel9.Font = new System.Drawing.Font("Alexandria", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.crownLabel9.Location = new System.Drawing.Point(791, 36);
            this.crownLabel9.Name = "crownLabel9";
            this.crownLabel9.Size = new System.Drawing.Size(396, 97);
            this.crownLabel9.TabIndex = 204;
            this.crownLabel9.Text = "Update User";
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
            this.btnClose.Location = new System.Drawing.Point(1047, 1195);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(251, 68);
            this.btnClose.TabIndex = 207;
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
            this.btnSave.Location = new System.Drawing.Point(1423, 1195);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(251, 68);
            this.btnSave.TabIndex = 208;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // uctrlLoginInfo1
            // 
            this.uctrlLoginInfo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlLoginInfo1.ConfirmPassword = "";
            this.uctrlLoginInfo1.IsActive = false;
            this.uctrlLoginInfo1.Location = new System.Drawing.Point(82, 77);
            this.uctrlLoginInfo1.Name = "uctrlLoginInfo1";
            this.uctrlLoginInfo1.Password = "";
            this.uctrlLoginInfo1.Size = new System.Drawing.Size(1639, 719);
            this.uctrlLoginInfo1.TabIndex = 0;
            this.uctrlLoginInfo1.UserName = "";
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
            this.btnPrevious.Location = new System.Drawing.Point(1374, 867);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(251, 68);
            this.btnPrevious.TabIndex = 207;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // frmEditUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(2564, 1404);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.stcPersonInfo);
            this.Controls.Add(this.crownLabel9);
            this.Name = "frmEditUser";
            this.Text = "frmEditUser";
            this.stcPersonInfo.ResumeLayout(false);
            this.tbPersonalInfo.ResumeLayout(false);
            this.tbLoginInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SlateTabControl stcPersonInfo;
        private System.Windows.Forms.TabPage tbPersonalInfo;
        private PersonForms.uctrlPersonDetailsWithFilter uctrlPersonDetailsWithFilter1;
        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.CrownLabel crownLabel9;
        private SlateDarkButton btnNext;
        private SlateDarkButton btnClose;
        private SlateDarkButton btnSave;
        private System.Windows.Forms.TabPage tbLoginInfo;
        private UserForms.uctrlLoginInfo uctrlLoginInfo1;
        private SlateDarkButton btnPrevious;
    }
}