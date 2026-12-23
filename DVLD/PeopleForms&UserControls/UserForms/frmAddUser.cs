using DVLD_BusinessLayers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.PeopleForms_UserControls
{

    public partial class frmAddUser : Form
    {
        clsUser User;
        public frmAddUser()
        {
            InitializeComponent();
            this.Size = AppTheme.MedForms;
            User = new clsUser();

            uctrlPersonDetailsWithFilter1.GetID += GetUserID;

        }

        private void btnNext_Click(object sender, System.EventArgs e)
        {
            if (stcPersonInfo.SelectedIndex < stcPersonInfo.TabPages.Count - 1)
                stcPersonInfo.SelectedIndex++;
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
        private bool CheckBeforeSave()
        {
            if (string.IsNullOrEmpty(tbUsername.Text))
            {
                MessageBox.Show("Please enter a user name.");
                return false;
            }

            string username = tbUsername.Text;

            if (8 > username.Length)
            {
                MessageBox.Show("User name must be at least 8 characters long.");
                return false;

            }

            if (string.IsNullOrEmpty(tbPassword.Text) ||
              string.IsNullOrEmpty(tbConfirmPassword.Text))
            {
                MessageBox.Show("Please enter and confirm the password.");
                return false;

            }
            if (!IsPasswordConfirmed())
            {
                MessageBox.Show("Password and confirmation password do not match.");
                return false;

            }

            if (User.PersonID < 0)
            {
                MessageBox.Show("Please select a person first.");
                return false;

            }
            return true;
        }
        private void btnSave_Click(object sender, System.EventArgs e)
        {
           if( !CheckBeforeSave())
            {
                return;   
            }

            User.Username = tbUsername.Text;
            User.Password = tbPassword.Text;
            User.PersonInfo = clsPerson.GetPersonByID(User.PersonID);
            User.IsActive = chkbIsActive.Checked ? true : false;
            MessageBox.Show($"PersonID being saved: {User.PersonID}");
            if (User.Save())
            {

                AfterSuccessfullSave();
            }
            else
            {
                MessageBox.Show("Error: Data IS NOT Saved!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void GetUserID(short ID)
        {
            if(ID>0)
            {
            User.PersonID =ID ;
            }
        }
        private void AfterSuccessfullSave()
        {
            lblID.Text = User.UserID.ToString();
            chkbIsActive.Enable = false;
            tbUsername.Enabled = false;
            tbPassword.Enabled = false;
            tbConfirmPassword.Enabled = false;
            btnSave.Enabled = false;
            uctrlPersonDetailsWithFilter1.DisableControls();
            btnClose.Focus();
        }
        private void tbUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void tbPassword_TextChanged(object sender, System.EventArgs e)
        {
            string password = tbPassword.Text;

            bool isLongEnough = password.Length >= 8;
            bool HasANumber = password.Any(char.IsDigit);
            bool HasASymbol = password.Any(c => !char.IsLetterOrDigit(c));

            lblPasswordRules.Text =
       $"{(isLongEnough ? "✓" : "○")} Must Have 8 Letters At Least\n" +
       $"{(HasANumber ? "✓" : "○")} Must Have One Number At Least\n" +
       $"{(HasASymbol ? "✓" : "○")} Must Have One Symbol or Space At Least";

            lblPasswordRules.ForeColor =
                isLongEnough && HasANumber && HasASymbol
                    ? Color.LightGreen
                    : Color.Orange;
        }
        private bool IsPasswordConfirmed()
        {
            return( tbConfirmPassword.Text == tbPassword.Text);

        }

        private void tbConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            errorConfirmPasswordProvider.SetError(
                tbConfirmPassword,
                IsPasswordConfirmed() ? "" : "Confirm Password Is Not Match!");

            
        }

        private void tbUsername_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string username = tbUsername.Text;
            bool islongenough = username.Length >= 8;

            errorUserNameProvider.SetError(tbUsername, islongenough ? "" : "Username Must Be 8 Letters At Least!");
        }

        private void btnPrevoius_Click(object sender, EventArgs e)
        {
            if (stcPersonInfo.SelectedIndex == stcPersonInfo.TabPages.Count -1)
                stcPersonInfo.SelectedIndex--;
        }

        
    }
}