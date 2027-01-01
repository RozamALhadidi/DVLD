namespace DVLD.People
{
    partial class frmShowPersonDetails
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
            this.uctrlPersonDetails1 = new DVLD.People.uctrlPersonDetails();
            this.panel1 = new System.Windows.Forms.Panel();
            this.crownLabel10 = new ReaLTaiizor.Controls.CrownLabel();
            this.btnClose = new DVLD.SlateDarkButton();
            this.SuspendLayout();
            // 
            // uctrlPersonDetails1
            // 
            this.uctrlPersonDetails1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.uctrlPersonDetails1.Location = new System.Drawing.Point(63, 179);
            this.uctrlPersonDetails1.Name = "uctrlPersonDetails1";
            this.uctrlPersonDetails1.Size = new System.Drawing.Size(1678, 786);
            this.uctrlPersonDetails1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.panel1.Font = new System.Drawing.Font("Tahoma", 2.142857F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(768, 166);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(356, 10);
            this.panel1.TabIndex = 245;
            // 
            // crownLabel10
            // 
            this.crownLabel10.AutoSize = true;
            this.crownLabel10.Font = new System.Drawing.Font("Alexandria", 27.85714F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.crownLabel10.Location = new System.Drawing.Point(672, 63);
            this.crownLabel10.Name = "crownLabel10";
            this.crownLabel10.Size = new System.Drawing.Size(543, 113);
            this.crownLabel10.TabIndex = 244;
            this.crownLabel10.Text = "Person Details:";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Alexandria", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnClose.Image = global::DVLD.Properties.Resources.cross_circle__4_;
            this.btnClose.Location = new System.Drawing.Point(1390, 922);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(225, 73);
            this.btnClose.TabIndex = 246;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowPersonDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1880, 1204);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.crownLabel10);
            this.Controls.Add(this.uctrlPersonDetails1);
            this.Name = "frmShowPersonDetails";
            this.Text = "frmShowPersonDetails";
            this.Load += new System.EventHandler(this.frmShowPersonDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private SlateDarkButton darkButton1;
        private uctrlPersonDetails uctrlPersonDetails1;
        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.CrownLabel crownLabel10;
        private SlateDarkButton btnClose;
    }
}