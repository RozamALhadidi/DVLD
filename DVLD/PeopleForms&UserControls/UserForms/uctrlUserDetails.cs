using DVLD_BusinessLayers;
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
    public partial class uctrlUserDetails : UserControl
    {
        public uctrlUserDetails()
        {
            InitializeComponent();
            this.BackColor = AppTheme.FormBackColor;
        }
        public void ShowUserData(short ID)
        {
            clsUser User = clsUser.GetUserByID(ID);
            uctrlPersonDetails1.ShowDetails(User.PersonID);
            lblID.Text = User.UserID.ToString();
            lblUserName.Text = User.Username;
            lblIsActive.Text = User.IsActive ? "YES" : "NO";
        }
    }
}
