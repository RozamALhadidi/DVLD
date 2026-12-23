namespace DVLD.PeopleForms_UserControls.PersonForms
{
    partial class uctrlPersonDetailsWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.slatePanel2 = new SlatePanel();
            this.crownLabel9 = new ReaLTaiizor.Controls.CrownLabel();
            this.slatePanel1 = new SlatePanel();
            this.btnSearchUser = new DVLD.SlateDarkButton();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddUser = new DVLD.SlateDarkButton();
            this.txtFilter = new DVLD.SlateTextBox();
            this.cbFilter = new DVLD.SlateComboBox();
            this.uctrlPersonDetails1 = new DVLD.People.uctrlPersonDetails();
            this.slatePanel2.SuspendLayout();
            this.slatePanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // slatePanel2
            // 
            this.slatePanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.slatePanel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slatePanel2.BorderThickness = 3;
            this.slatePanel2.Controls.Add(this.crownLabel9);
            this.slatePanel2.Location = new System.Drawing.Point(87, 19);
            this.slatePanel2.Name = "slatePanel2";
            this.slatePanel2.Size = new System.Drawing.Size(145, 88);
            this.slatePanel2.TabIndex = 201;
            // 
            // crownLabel9
            // 
            this.crownLabel9.AutoSize = true;
            this.crownLabel9.Font = new System.Drawing.Font("Alexandria", 15.85714F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.crownLabel9.Location = new System.Drawing.Point(12, 14);
            this.crownLabel9.Name = "crownLabel9";
            this.crownLabel9.Size = new System.Drawing.Size(127, 64);
            this.crownLabel9.TabIndex = 201;
            this.crownLabel9.Text = "Filter";
            // 
            // slatePanel1
            // 
            this.slatePanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.slatePanel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.slatePanel1.BorderThickness = 2;
            this.slatePanel1.Controls.Add(this.btnSearchUser);
            this.slatePanel1.Controls.Add(this.label2);
            this.slatePanel1.Controls.Add(this.btnAddUser);
            this.slatePanel1.Controls.Add(this.txtFilter);
            this.slatePanel1.Controls.Add(this.cbFilter);
            this.slatePanel1.Location = new System.Drawing.Point(30, 44);
            this.slatePanel1.Name = "slatePanel1";
            this.slatePanel1.Size = new System.Drawing.Size(1582, 130);
            this.slatePanel1.TabIndex = 1;
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSearchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchUser.FlatAppearance.BorderSize = 0;
            this.btnSearchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchUser.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnSearchUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnSearchUser.Image = global::DVLD.Properties.Resources.member_search__1_;
            this.btnSearchUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchUser.Location = new System.Drawing.Point(1333, 40);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(94, 63);
            this.btnSearchUser.TabIndex = 203;
            this.btnSearchUser.UseVisualStyleBackColor = false;
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Alexandria", 15.85714F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.label2.Location = new System.Drawing.Point(238, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 64);
            this.label2.TabIndex = 204;
            this.label2.Text = "Filter By:";
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnAddUser.Image = global::DVLD.Properties.Resources.user_add1;
            this.btnAddUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddUser.Location = new System.Drawing.Point(1445, 40);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(94, 63);
            this.btnAddUser.TabIndex = 202;
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // txtFilter
            // 
            this.txtFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilter.Font = new System.Drawing.Font("Alexandria", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtFilter.Location = new System.Drawing.Point(846, 53);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(360, 48);
            this.txtFilter.TabIndex = 203;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFilter.Font = new System.Drawing.Font("Alexandria ExtraBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Location = new System.Drawing.Point(452, 47);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(369, 57);
            this.cbFilter.TabIndex = 202;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // uctrlPersonDetails1
            // 
            this.uctrlPersonDetails1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlPersonDetails1.Location = new System.Drawing.Point(-26, 137);
            this.uctrlPersonDetails1.Name = "uctrlPersonDetails1";
            this.uctrlPersonDetails1.Size = new System.Drawing.Size(1673, 734);
            this.uctrlPersonDetails1.TabIndex = 0;
            // 
            // uctrlPersonDetailsWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.Controls.Add(this.slatePanel2);
            this.Controls.Add(this.slatePanel1);
            this.Controls.Add(this.uctrlPersonDetails1);
            this.Name = "uctrlPersonDetailsWithFilter";
            this.Size = new System.Drawing.Size(1872, 909);
            this.Load += new System.EventHandler(this.uctrlPersonDetailsWithFilter_Load);
            this.slatePanel2.ResumeLayout(false);
            this.slatePanel2.PerformLayout();
            this.slatePanel1.ResumeLayout(false);
            this.slatePanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private People.uctrlPersonDetails uctrlPersonDetails1;
        private SlatePanel slatePanel1;
        private SlatePanel slatePanel2;
        private ReaLTaiizor.Controls.CrownLabel crownLabel9;
        private SlateTextBox txtFilter;
        private SlateComboBox cbFilter;
        private System.Windows.Forms.Label label2;
        private SlateDarkButton btnSearchUser;
        private SlateDarkButton btnAddUser;
    }
}
