using DVLD_BusinessLayers;
using DVLD;
using DVLD.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.PeopleForms_UserControls;

namespace DVLD
{
    public partial class App : Form
    {
        public App()
        {
            InitializeComponent();
            this.Size = AppTheme.MainFormsSize;
            this.BackColor = AppTheme.FormBackColor;

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManagePeople();
            frm.Show();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageUser();
            frm.Show();
        }
    }
}
