using DVLD.PeopleForms_UserControls.PersonForms;
using DVLD_BusinessLayers;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.PeopleForms_UserControls.UserForms
{
    public partial class uctrlLoginInfo : UserControl
    {
        clsUser User;
        public uctrlLoginInfo()
        {
            InitializeComponent();
        }


        [DefaultValue((short)-1)]
        public short ID
        {
            get {
                return (short.TryParse(lblID.Text, out short id)) ? id : (short)-1;
            }
            set { lblID.Text = value ==-1? "New": value.ToString() ; }

        }

        public string UserName
        {
            get { return tbUsername.Text.Trim(); }
            set { tbUsername.Text = value; }
        }

        public string Password
        {
            get { return tbPassword.Text; }
            set { tbPassword.Text = value; }
        }
        public string ConfirmPassword
        {
            get { return tbConfirmPassword.Text; }
            set { tbConfirmPassword.Text = value; }

        }

        public bool IsActive
        {
            get { return chkbIsActive.Checked; }
            set { chkbIsActive.Checked = value; }
        }
        public void ShowUserDetails(short UserID)
        {
            User = clsUser.GetUserByID(UserID);
            ID = User.UserID;
            UserName = User.Username;
            tbUsername.Enabled = false;
            Password = User.Password;
            ConfirmPassword = User.Password;
            IsActive = User.IsActive;


        }

        public void AfterSuccessfullSave()
        {
            chkbIsActive.Enable = false;
            tbUsername.Enabled = false;
            tbPassword.Enabled = false;
            tbConfirmPassword.Enabled = false;

        }
        private void tbUsername_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string username = tbUsername.Text;
            bool islongenough = username.Length >= 8;

            errorUserNameProvider.SetError(tbUsername, islongenough ? "" : "Username Must Be 8 Letters At Least!");
        }
        private void tbUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
            }
        }
        public bool IsPasswordValid(string password)
        {
            return password.Length >= 8
                && password.Any(char.IsDigit)
                && password.Any(c => !char.IsLetterOrDigit(c));
        }
        private bool IsPasswordConfirmed()
        {
            return (tbConfirmPassword.Text == tbPassword.Text);

        }
        private void tbConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            errorConfirmPasswordProvider.SetError(
              tbConfirmPassword,
          IsPasswordConfirmed() ? "" : "Confirm Password Is Not Match!");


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
    
    public bool CheckBeforeSave(bool AddNewUserMode=true)
        {
            string username = UserName;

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

            if (clsUser.IsUserNameTaken(username) && AddNewUserMode)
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


            return true;
            }

        public void DisableIsActive()
        {
            chkbIsActive.Enable = false;
        }
        }

    }
