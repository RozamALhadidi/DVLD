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
    public partial class frmEditUser : Form
    {
        public frmEditUser(short id)
        {
            InitializeComponent();
            this.Size = AppTheme.MedForms;

        }
    }
}
