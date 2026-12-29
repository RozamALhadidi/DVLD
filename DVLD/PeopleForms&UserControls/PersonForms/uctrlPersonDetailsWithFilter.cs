using DVLD.People;
using DVLD_BusinessLayers;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.PeopleForms_UserControls.PersonForms
{
    public partial class uctrlPersonDetailsWithFilter : UserControl
    {

        short _PersonID = -1;
        string _NationalNo = "";
        public event Action<short> GetID;
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public uctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
        }
        public void ApplyUpdateMode(enMode Mode,short id)
        {
            _Mode = Mode;
            _PersonID = id;

        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddNewPerson frm = new frmAddNewPerson();
            frm.GetID += OnPersonAdded_GetID;
            frm.ShowDialog();
            GetID?.Invoke(_PersonID);
            frm.GetID -= OnPersonAdded_GetID;
        }

       
        private void OnPersonAdded_GetID(short personID)
        {
            _PersonID = personID;
            cbFilter.SelectedIndex = cbFilter.FindStringExact("Person ID");
            txtFilter.Text = personID.ToString();

            uctrlPersonDetails1.ShowDetails(personID);

        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            if (cbFilter.SelectedItem?.ToString() == "Person ID")
            {
                _PersonID = short.TryParse(txtFilter.Text.Trim(), out short id) ? id : (short)-1;
                GetID?.Invoke(_PersonID);
            }
            else if (cbFilter.SelectedItem?.ToString() == "Nationality NO")
            {
                _NationalNo = txtFilter.Text.Trim();
                clsPerson person = clsPerson.GetPersonByNationalNO(_NationalNo);
                _PersonID = (person != null) ? person.PersonID : (short)-1;

                if (_PersonID == -1)
                {
                    MessageBox.Show($"No person found with national number {_NationalNo}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    GetID?.Invoke(-1);
                    return;
                }

                GetID?.Invoke(_PersonID);
            }

            if (_PersonID != -1)
            {
                uctrlPersonDetails1.ShowDetails(_PersonID);
            }
        }

        private void uctrlPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            cbFilter.Items.Clear();
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("Nationality NO");
            cbFilter.SelectedIndex = 0;

            if(_Mode==enMode.Update)
            {

                 cbFilter.SelectedItem = 0;
                txtFilter.Text = _PersonID.ToString();

                txtFilter.Enabled = false;
                btnAddUser.Enabled = false;
                btnSearchUser.Enabled = false;
                cbFilter.Enabled = false;

                uctrlPersonDetails1.ShowDetails(_PersonID);
            }

        }

  
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.SelectedItem?.ToString() == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Clear();
        }
        public void DisableControls()
        {
            btnSearchUser.Enabled = false;
            btnAddUser.Enabled = false;
            cbFilter.Enabled = false;
            txtFilter.Enabled = false;
            uctrlPersonDetails1.DisableEditing();
        }

        
    }
}