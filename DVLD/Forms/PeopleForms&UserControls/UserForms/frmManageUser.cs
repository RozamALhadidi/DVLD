using DVLD.People;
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

namespace DVLD.PeopleForms_UserControls
{
    public partial class frmManageUser : Form
    {
        public frmManageUser()
        {
            InitializeComponent();
            this.BackColor = AppTheme.FormBackColor;
            this.Size = AppTheme.MainFormsSize;
        }

        private void frmManageUser_Load(object sender, EventArgs e)
        {
            RefreshData();
            EditDataGridViewShape();
        }
        private void ChangeDataGridViewHeadersName()
        {
            dgvUsers.Columns["PersonID"].HeaderText = "Person ID";
            dgvUsers.Columns["UserID"].HeaderText = "User ID";
            dgvUsers.Columns["FullName"].HeaderText = "Full Name";
            dgvUsers.Columns["UserName"].HeaderText = "User Name";
            dgvUsers.Columns["IsActive"].HeaderText = "Is Active";
        }
        private void EditDataGridViewShape()
        {
            if (dgvUsers.Columns.Contains("PersonID"))
            {
                dgvUsers.Columns["PersonID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvUsers.Columns["PersonID"].Width = 100;
            }
            if (dgvUsers.Columns.Contains("UserID"))
            {
                dgvUsers.Columns["UserID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvUsers.Columns["UserID"].Width = 100;
            }
            if (dgvUsers.Columns.Contains("IsActive"))
            {
                dgvUsers.Columns["IsActive"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvUsers.Columns["IsActive"].Width = 100;
            }
            if (dgvUsers.Columns.Contains("UserName"))
            {
                dgvUsers.Columns["UserName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvUsers.Columns["UserName"].Width = 200;
            }
        }
        private void PreparFilter()
        {
            cbFilter.Items.Clear();
            cbFilter.Items.Add("None");
            foreach (DataGridViewColumn col in dgvUsers.Columns)
            {
                cbFilter.Items.Add(col.HeaderText);
            }
            cbFilter.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cbIsActivePrepare()
        {
            txtFilter.Visible = false;
            cbIsActive.Items.Clear();
            cbIsActive.Items.Add("All");
            cbIsActive.Items.Add("Active");
            cbIsActive.Items.Add("Not Active");
            cbIsActive.SelectedItem = "All";
            cbIsActive.Visible = true;
            cbIsActive.Focus();
        }
        

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Clear();

            DataView dvUsers = ((DataTable)dgvUsers.DataSource).DefaultView;
            dvUsers.RowFilter = "";
            lblTotalRecords.Text = dvUsers.Count.ToString();

            if (cbFilter.Text == "None")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;
              
            }
            else if (cbFilter.Text == "Is Active")
            {
                cbIsActivePrepare();
            }
            else
            {
                cbIsActive.Visible = false;
                txtFilter.Visible = true;
                txtFilter.Focus();
            }

            DataGridViewColumn columnToSort = null;
            foreach (DataGridViewColumn col in dgvUsers.Columns)
                {
                    if(col.HeaderText== cbFilter.Text)
                    {
                        columnToSort = col;
                        break;
                    }          
                }
             if (columnToSort != null && columnToSort.HeaderText=="Is Active")
                {
                    dgvUsers.Sort(columnToSort, ListSortDirection.Descending);
                }
             else if(columnToSort!=null)
                { 
                   dgvUsers.Sort(columnToSort, ListSortDirection.Ascending);

                }


        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            DataView dvUsers = ((DataTable)dgvUsers.DataSource).DefaultView;
            string filterValue = txtFilter.Text.Trim();


            if(string.IsNullOrEmpty(filterValue) || cbFilter.Text=="None")
            {
                dvUsers.RowFilter = "";
                lblTotalRecords.Text = dvUsers.Count.ToString();
                return;
            }

            string selectedHeader = cbFilter.Text;
            string realColumnName = "";

            foreach(DataGridViewColumn col in dgvUsers.Columns)
            {
                if(col.HeaderText==selectedHeader)
                {
                    realColumnName = col.Name;
                    break;
                }

            }

            if (selectedHeader == "Person ID"||selectedHeader=="User ID")
            {
                if (int.TryParse(filterValue, out _))
                    dvUsers.RowFilter = $"[{realColumnName}] = {filterValue}";
                else
                    dvUsers.RowFilter = "1 = 0";
            }
         
            else
            {
                dvUsers.RowFilter = $"[{realColumnName}] LIKE '{filterValue}%'";
            }
            lblTotalRecords.Text = dvUsers.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilter.Text=="Person ID" || cbFilter.Text=="User ID")
            {
                if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView dvUsers = ((DataTable)dgvUsers.DataSource).DefaultView;

            if(cbFilter.Text=="None")
            {
                dvUsers.RowFilter = "";
                lblTotalRecords.Text = dvUsers.Count.ToString();
            }

            string columntosort = "";
            string filterIsActive = cbIsActive.Text;

            foreach(DataGridViewColumn col in dgvUsers.Columns)
            {
                if (col.HeaderText==cbFilter.Text)
                {
                    columntosort = col.Name;
                }
            }

            switch (filterIsActive)
            {
                case "Active":
                    dvUsers.RowFilter = $"{columntosort}={true}";
                    break;
                case "Not Active":
                    dvUsers.RowFilter = $"{columntosort}={false}";
                    break;
                default:
                    dvUsers.RowFilter = $"";
                    break;
            }
            lblTotalRecords.Text = dvUsers.Count.ToString();
            
        }
        private short GetSelectedID()
        {
            if (dgvUsers.CurrentRow == null)
                return -1;
            object obj = dgvUsers.CurrentRow.Cells["UserID"].Value;
            return short.TryParse(obj?.ToString(), out short reult) ? reult : (short)-1;
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUser();
            frm.ShowDialog();
            RefreshData();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUser();
            frm.ShowDialog();
            RefreshData();
        }

        private void DeleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            short selectedID = GetSelectedID();
            if (selectedID == -1)
            {
                MessageBox.Show("Please select a valid user first!", "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete User with ID [{selectedID}]?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm == DialogResult.Yes)
            {
                if (clsUser.DeleteUser(selectedID))
                {
                    MessageBox.Show("User has been deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData(); 
                }
                else
                {
                    MessageBox.Show("User could not be deleted because they have data linked to them in the system.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void EditUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GetSelectedID() == -1) return;
            Form frm = new frmEditUser(GetSelectedID());
            frm.ShowDialog();
            RefreshData();
        }
        private void RefreshData()
        {
            DataTable dtUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = dtUsers;
            lblTotalRecords.Text = dtUsers.DefaultView.Count.ToString();
            ChangeDataGridViewHeadersName();
            PreparFilter();
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GetSelectedID() == -1)
                return;
            Form frm = new frmEditUser(GetSelectedID(),true);
            frm.ShowDialog();
            RefreshData();
        }

        private void dgvUsers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvUsers.ClearSelection();
                dgvUsers.Rows[e.RowIndex].Selected = true;
                dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }

      

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GetSelectedID() == -1) return;
            Form frm = new frmShowUserDetails(GetSelectedID());
            frm.ShowDialog();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || GetSelectedID() == -1)
                return;
            using (Form frm = new frmShowUserDetails(GetSelectedID()))
            {
                frm.ShowDialog();
            }
            RefreshData();
        }
    }
}
