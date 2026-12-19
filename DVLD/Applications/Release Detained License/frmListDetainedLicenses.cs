using DVLD.Licenses;
using DVLD.Licenses.Detain_Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.People;
using DVLD_Business;
using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Applications.Release_Detained_License
{
    public partial class frmListDetainedLicenses : Form
    {
        private DataTable _dtAllDetainedLicenses;

        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _RefreshTotalRecords()
        {
            lblTotalRecords.Text = dgvDetainedLicenses.Rows.Count.ToString();
        }

        private void _RefreshDetainedLicensesList()
        {
            _dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtAllDetainedLicenses;
            _RefreshTotalRecords();

            cbFilterBy.SelectedIndex = 0;
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            _RefreshDetainedLicensesList();

            if (dgvDetainedLicenses.Rows.Count > 0)
            {
                dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";
                dgvDetainedLicenses.Columns[0].Width = 70;

                dgvDetainedLicenses.Columns[1].HeaderText = "L.ID";
                dgvDetainedLicenses.Columns[1].Width = 70;

                dgvDetainedLicenses.Columns[2].HeaderText = "D.Date";
                dgvDetainedLicenses.Columns[2].Width = 150;

                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicenses.Columns[3].Width = 120;

                dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicenses.Columns[4].Width = 100;

                dgvDetainedLicenses.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicenses.Columns[5].Width = 150;

                dgvDetainedLicenses.Columns[6].HeaderText = "N.No";
                dgvDetainedLicenses.Columns[6].Width = 70;

                dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicenses.Columns[7].Width = 260;

                dgvDetainedLicenses.Columns[8].HeaderText = "Release App.ID";
                dgvDetainedLicenses.Columns[8].Width = 130;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text == "None") {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = false;

                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
            }

            if(cbFilterBy.Text == "Release Application ID" || cbFilterBy.Text == "National No." || cbFilterBy.Text == "Full Name" 
                || cbFilterBy.Text == "Detain ID")
            {
                txtFilterValue.Visible = true;
                cbIsReleased.Visible = false;
                txtFilterValue.Focus();
                txtFilterValue.Text = "";
            }

            if(cbFilterBy.Text == "Is Released")
            {
                cbIsReleased.Visible = true;
                txtFilterValue.Visible = false;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (cbFilterBy.Text == "Release Application ID" || cbFilterBy.Text == "Detain ID") && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "D.ID":
                    filterColumn = "DetainID";
                    break;

                case "L.ID":
                    filterColumn = "LicenseID";
                    break;

                case "N.No":
                    filterColumn = "NationalNo";
                    break;

                case "Full Name":
                    filterColumn = "FullName";
                    break;

                case "Release App.ID":
                    filterColumn = "ReleaseApplicationID";
                    break;

                default:
                    filterColumn = "None";
                    break;
            }

            if (filterColumn == "None" || txtFilterValue.Text == "")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                _RefreshTotalRecords();

                return;
            }

            if(filterColumn == "DetainID" || filterColumn == "LicenseID" || filterColumn == "ReleaseApplicationID")
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format($"{filterColumn} = {txtFilterValue.Text.Trim()}");
            else
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format($"{filterColumn} LIKE '{txtFilterValue.Text.Trim()}%'");

            _RefreshTotalRecords();
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbIsReleased.Text == "Yes")
                _dtAllDetainedLicenses.DefaultView.RowFilter = "IsReleased = 1";
            else if(cbIsReleased.Text == "No")
                _dtAllDetainedLicenses.DefaultView.RowFilter = "IsReleased = 0";
            else
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frmReleaseDetainedLicenseApplication = new frmReleaseDetainedLicenseApplication();
            frmReleaseDetainedLicenseApplication.ShowDialog();

            _RefreshDetainedLicensesList();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frmDetainLicenseApplication = new frmDetainLicenseApplication();
            frmDetainLicenseApplication.ShowDialog();

            _RefreshDetainedLicensesList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personID = clsLicense.FindLicenseByID((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;

            frmShowPersonInfo frm = new frmShowPersonInfo(personID);
            frm.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personID = clsLicense.FindLicenseByID((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(personID);
            frm.ShowDialog();
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value;
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frmReleaseDetainedLicenseApplication = new frmReleaseDetainedLicenseApplication((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            frmReleaseDetainedLicenseApplication.ShowDialog();

            _RefreshDetainedLicensesList();
        }
    }
}