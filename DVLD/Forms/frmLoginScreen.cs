using DVLD_BusinessLayers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;

namespace DVLD.Forms
{
    public partial class frmLoginScreen : Form
    {
        clsUser User;

        public frmLoginScreen()
        {
            InitializeComponent();
            this.Size = AppTheme.LoginScreenSize;
            this.BackColor = AppTheme.FormBackColor;
            pictureBox1.Controls.Add(lblTtile);
            pictureBox1.Controls.Add(lblVersion);
            btnLogin.Enabled = true;
            progbarLogin.Visible = false;
            lblProgress.Visible = false;

             clsUser.ReadRememberMeUserFromFile();
            if (clsAppSettings.RememberMeUser != null && (!string.IsNullOrEmpty(clsAppSettings.RememberMeUser.Username) 
                || !string.IsNullOrEmpty(clsAppSettings.RememberMeUser.Password)))
            {
                txtUsername.Text = clsAppSettings.RememberMeUser.Username;
                txtPassword.Text = clsAppSettings.RememberMeUser.Password;
                chkRememberMe.Checked = true;
            }
        }

        private  void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
   
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            progbarLogin.Value = 0;
            progbarLogin.Visible = true;
            lblProgress.Visible = true;
            lblProgress.ForeColor = Color.FromArgb(226, 232, 240);

            await Task.Delay(300);

            bool failed = false;

            for (int step = 1; step <= 10; step++)
            {
                if (step <= 3) lblProgress.Text = "Checking Username...";
                else if (step <= 6) lblProgress.Text = "Verifying Password...";
                else if (step <= 9) lblProgress.Text = "Checking User Activity...";
                else lblProgress.Text = "Access Granted!";

                progbarLogin.Value = step * 10;
                await Task.Delay(200);

                if (step == 3 && !clsUser.IsUsernameExist(txtUsername.Text))
                {
                    MessageBox.Show("Username Is Not Exist!", "Access Denied!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    failed = true;
                    break;
                }

                if (step == 6 && !clsUser.IsPasswordCorrect(txtUsername.Text, txtPassword.Text))
                {
                    MessageBox.Show("Password Is Not Correct!", "Access Denied!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    failed = true;
                    break;
                }

                if (step == 9 && !clsUser.IsUserActive(txtUsername.Text))
                {
                    MessageBox.Show("User Is Not Active! Please Contact Your Administrator.",
                        "Access Denied!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    failed = true;
                    break;
                }
            }

            if (failed)
            {
                progbarLogin.Value = 0;
                progbarLogin.Visible = false;
                lblProgress.Visible = false;
                btnLogin.Enabled = true;
                return;
            }
            if(chkRememberMe.Checked)
            {
                clsAppSettings.RememberMeUser.Username = txtUsername.Text;
                clsAppSettings.RememberMeUser.Password= txtPassword.Text;
                clsUser.SaveRememberMeUserInFile();
            }
            else
            {
                clsAppSettings.RememberMeUser.Username ="";
                clsAppSettings.RememberMeUser.Password = "";
            }
            clsAppSettings.CurrentUserID = clsUser.GetUserIDbyUsername(txtUsername.Text);
            clsAppSettings.GetCurrentUser();
            lblProgress.Text = "Access Granted!";
            lblProgress.ForeColor = Color.Green;

            await Task.Delay(400);
            btnLogin.Enabled = true;
            Hide();
            using (Form app = new App())
            {
                app.ShowDialog();
            }

            progbarLogin.Value = 0;
            progbarLogin.Visible= false;
            lblProgress.Text = "";
            Show();
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.PasswordChar = txtPassword.PasswordChar == '\0' ? '●' : '\0';
        }

       
    }
}
