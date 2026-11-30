using DVLD_BusinessLayers;
using System;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmAddNewPerson : Form
    {
        private clsPerson person;

        public frmAddNewPerson()
        {
            InitializeComponent();
            this.Size = AppTheme.UserFormsSize;
            uctrlAddNewPerson1.onCloseCliked += () => this.Close();
        }

        private void frmAddNewPerson_Load(object sender, EventArgs e)
        {
            this.BackColor = AppTheme.FormBackColor;
        }
    }
}