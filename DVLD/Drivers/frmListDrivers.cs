using DVLD.Licenses;
using DVLD.People;
using DVLD_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Drivers
{
    public partial class frmListDrivers : Form
    {
        static private DataTable _dtAllDrivers;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void _RefreshTotalRecords()
        {
            lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
        }

        private void _RefreshDriversList()
        {
            _dtAllDrivers = clsDriver.GetAllDriversList();
            dgvDrivers.DataSource = _dtAllDrivers;
            cbFilterBy.SelectedIndex = 0;

            _RefreshTotalRecords();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            _RefreshDriversList();

            if(dgvDrivers.Rows.Count > 0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 120;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 120;

                dgvDrivers.Columns[2].HeaderText = "National No.";
                dgvDrivers.Columns[2].Width = 150;
                
                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 310;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 220;

                dgvDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvDrivers.Columns[5].Width = 175;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "None")
            {
                txtFilterValue.Visible = false;
                _dtAllDrivers.DefaultView.RowFilter = "";
                _RefreshTotalRecords();
            }
            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Focus();
                txtFilterValue.Text = "";
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "Driver ID") && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterColumn = "";

            switch(cbFilterBy.Text)
            {
                case "Driver ID":
                    filterColumn = "DriverID";
                    break;
                case "Person ID":
                    filterColumn = "PersonID";
                    break;
                case "National No.":
                    filterColumn = "NationalNo";
                    break;
                case "Full Name":
                    filterColumn = "FullName";
                    break;
                case "Date":
                    filterColumn = "CreatedDate";
                    break;
                case "NumberOfActiveLicenses":
                    filterColumn = "ActiveLicenses";
                    break;
                default:
                    filterColumn = "";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || filterColumn == "None") 
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                _RefreshTotalRecords();

                return;
            }
                 
            if(filterColumn == "PersonID" || filterColumn == "DriverID")
                _dtAllDrivers.DefaultView.RowFilter = string.Format("{0} = {1}", filterColumn, txtFilterValue.Text);
            else
                _dtAllDrivers.DefaultView.RowFilter = string.Format("{0} LIKE '%{1}%'", filterColumn, txtFilterValue.Text);

            _RefreshTotalRecords();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvDrivers.SelectedRows[0].Cells["PersonID"].Value);
            frm.ShowDialog();

            _RefreshDriversList();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not implemented yet.");
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvDrivers.SelectedRows[0].Cells["PersonID"].Value);
            frm.ShowDialog();

            _RefreshDriversList();
        }
    }
}