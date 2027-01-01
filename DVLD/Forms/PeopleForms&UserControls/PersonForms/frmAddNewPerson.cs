using DVLD_BusinessLayers;
using System;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmAddNewPerson : Form
    {
        private clsPerson person;
        public event Action<short> GetID;
       
        public frmAddNewPerson()
        {
            InitializeComponent();
            this.Size = AppTheme.UserFormsSize;
            uctrlAddNewPerson1.onCloseCliked += () => this.Close();
            uctrlAddNewPerson1.GetID += HandlePersonAddedFromUserControl;
        }
        private void HandlePersonAddedFromUserControl(short personID)
        {
            GetID?.Invoke(personID);

            this.Close();
        }
        private void frmAddNewPerson_Load(object sender, EventArgs e)
        {
            this.BackColor = AppTheme.FormBackColor;
        }
    }
}