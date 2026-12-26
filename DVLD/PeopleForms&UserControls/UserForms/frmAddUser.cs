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
            string username = tbUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a user name.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (username.Length < 8)
            {
                MessageBox.Show("User name must be at least 8 characters long.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (clsUser.IsUserNameTaken(username))
            {
                MessageBox.Show("This user name is already taken. Please choose another one.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(tbPassword.Text) || string.IsNullOrEmpty(tbConfirmPassword.Text))
            {
                MessageBox.Show("Please enter and confirm the password.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsPasswordValid(tbPassword.Text))
            {
                MessageBox.Show("Password must be at least 8 characters and include a number and a symbol.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsPasswordConfirmed())
            {
                MessageBox.Show("Password and confirmation password do not match.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (User.PersonID <= 0)
            {
                MessageBox.Show("Please select a person first.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (clsUser.IsPersonHasUser(User.PersonID))
            {
                MessageBox.Show("This person already has a user account.", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private bool IsPasswordValid(string password)
        {
            return password.Length >= 8
                && password.Any(char.IsDigit)
                && password.Any(c => !char.IsLetterOrDigit(c));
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

          
            lblPasswordRules.ForeColor = IsPasswordValid(password) ? Color.LightGreen : Color.Orange;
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

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (stcPersonInfo.SelectedIndex > 0)
                stcPersonInfo.SelectedIndex--;
        }
    }
}