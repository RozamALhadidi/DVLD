using DVLD.PeopleForms_UserControls.PersonForms;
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
            this.Size = AppTheme.MedFormsSize;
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

            if (!uctrlLoginInfo1.CheckBeforeSave())
                return false; 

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
            if (!CheckBeforeSave())
            {
                return;
            }

            User.Username = uctrlLoginInfo1.UserName;
            User.Password = uctrlLoginInfo1.Password;
            User.PersonInfo = clsPerson.GetPersonByID(User.PersonID);
            User.IsActive = uctrlLoginInfo1.IsActive;

            if (User.Save())
            {
                MessageBox.Show(
        $"User added successfully.\nUser ID: {User.UserID}\nPerson ID: {User.PersonID}",
        "Add User",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
                AfterSuccessfullSave();
            }
            else
            {
                MessageBox.Show("Error: Data IS NOT Saved!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void GetUserID(short ID)
        {
            if (ID > 0)
            {
                User.PersonID = ID;
            }
        }
        private void AfterSuccessfullSave()
        {
            uctrlLoginInfo1.ID= User.UserID;
            uctrlLoginInfo1.AfterSuccessfullSave();
            btnSave.Enabled = false;
            uctrlPersonDetailsWithFilter1.DisableControls();
            btnClose.Focus();
        }   

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (stcPersonInfo.SelectedIndex > 0)
                stcPersonInfo.SelectedIndex--;
        }
    }
}