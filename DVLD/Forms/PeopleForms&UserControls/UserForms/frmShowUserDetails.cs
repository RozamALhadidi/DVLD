using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.PeopleForms_UserControls
{
    public partial class frmShowUserDetails : Form
    {
        public frmShowUserDetails(short id)
        {
            InitializeComponent();
            this.BackColor = AppTheme.FormBackColor;
            this.Size = AppTheme.MedFormsSize;
            uctrlUserDetails1.ShowUserData(id);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
