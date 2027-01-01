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

namespace DVLD.PeopleForms_UserControls
{
    public partial class frmEditUser : Form
    {
        clsUser User;

        public frmEditUser(short UserID,bool PasswordChangePage=false)
        {
            InitializeComponent();
            this.Size = AppTheme.MedFormsSize;

            //uctrlPersonDetailsWithFilter1.GetID += GetUserID;
            if (UserID >= 0)
            {
            User = clsUser.GetUserByID(UserID);
                short PersonID = User.PersonID;
                uctrlPersonDetailsWithFilter1.ApplyUpdateMode(uctrlPersonDetailsWithFilter.enMode.Update, PersonID);
                uctrlLoginInfo1.ShowUserDetails(UserID);
            }
            else
            {
                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
                Close();
                return;
            }

            if(PasswordChangePage)
            {
                stcPersonInfo.SelectedIndex++;
                uctrlLoginInfo1.DisableIsActive();
            }
        }
       

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(stcPersonInfo.SelectedIndex<stcPersonInfo.TabCount-1)
            stcPersonInfo.SelectedIndex++;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (stcPersonInfo.SelectedIndex > 0)
                stcPersonInfo.SelectedIndex--;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool CheckBeforeSave()
        {

            if (!uctrlLoginInfo1.CheckBeforeSave(false))
                return false;
            
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!CheckBeforeSave())
            {
                return;
            }
            User.Username = uctrlLoginInfo1.UserName;
            User.Password = uctrlLoginInfo1.Password;
            User.IsActive = uctrlLoginInfo1.IsActive;

            if(User.Save())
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
        private void AfterSuccessfullSave()
        {
            uctrlLoginInfo1.AfterSuccessfullSave();
            btnSave.Enabled = false;
            uctrlPersonDetailsWithFilter1.DisableControls();
            btnClose.Focus();
        }
    }
}
