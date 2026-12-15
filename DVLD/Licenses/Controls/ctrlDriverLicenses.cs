using DVLD.Licenses.Local_Licenses;
using DVLD_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private DataTable _dtDriverLocalLicensesHistory;
        private DataTable _dtDriverInternationalLicensesHistory;
        private int _DriverID;
        private clsDriver _Driver;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        private void _RefreshLicensesHistory()
        {
            if (tcDriverLicenses.SelectedTab == tpLocalLicenses)
            {
                _dtDriverLocalLicensesHistory = clsDriver.GetLicenses(_DriverID);
                dgvLocalLicensesHistory.DataSource = _dtDriverLocalLicensesHistory;
            }

            _RefreshTotalRecords();
        }

        private void _LoadLocalLicenseHistory()
        {
            _RefreshLicensesHistory();

            if (dgvLocalLicensesHistory.Rows.Count > 0)
            {
                dgvLocalLicensesHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicensesHistory.Columns[0].Width = 120;

                dgvLocalLicensesHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicensesHistory.Columns[1].Width = 120;

                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistory.Columns[2].Width = 290;

                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistory.Columns[3].Width = 190;

                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistory.Columns[4].Width = 190;

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistory.Columns[5].Width = 80;
            }
        }

        //private void _LoadInternationalLicenseHistory()
        //{
        //    _dtDriverInternationalLicensesHistory = clsDriver.GetInternationalLicenses(_DriverID);
        //    dgvInternationalLicensesHistory.DataSource = _dtDriverInternationalLicensesHistory;
        //    if (dgvInternationalLicensesHistory.Rows.Count > 0)
        //    {
        //        dgvInternationalLicensesHistory.Columns[0].HeaderText = "Lic.ID";
        //        dgvInternationalLicensesHistory.Columns[0].Width = 120;
        //        dgvInternationalLicensesHistory.Columns[1].HeaderText = "App.ID";
        //        dgvInternationalLicensesHistory.Columns[1].Width = 120;
        //        dgvInternationalLicensesHistory.Columns[2].HeaderText = "Class Name";
        //        dgvInternationalLicensesHistory.Columns[2].Width = 290;
        //        dgvInternationalLicensesHistory.Columns[3].HeaderText = "Issue Date";
        //        dgvInternationalLicensesHistory.Columns[3].Width = 190;
        //        dgvInternationalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
        //        dgvInternationalLicensesHistory.Columns[4].Width = 190;
        //        dgvInternationalLicensesHistory.Columns[5].HeaderText = "Is Active";
        //        dgvInternationalLicensesHistory.Columns[5].Width = 80;
        //    }
        //}

        public void LoadInfoByDriverID(int driverID)
        {
            _DriverID = driverID;
            _Driver = clsDriver.FindByDriverID(driverID);

            if(_Driver == null)
            {
                MessageBox.Show($"There is no driver with ID: {driverID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _DriverID = -1;
                _Driver = null;

                return;
            }

            _LoadLocalLicenseHistory();
            //_LoadInternationalLicenseHistory();
        }

        public void LoadInfoByPersonID(int personID)
        {
            _Driver = clsDriver.FindByPersonID(personID);

            if (_Driver == null)
            {
                MessageBox.Show($"There is no driver linked with Person ID: {personID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _Driver = null;

                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenseHistory();
            //_LoadInternationalLicenseHistory();
        }

        private void _RefreshTotalRecords()
        {
            if(tcDriverLicenses.SelectedTab == tpLocalLicenses) lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();
            else lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.Rows.Count.ToString();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(Convert.ToInt32(dgvLocalLicensesHistory.CurrentRow.Cells[0].Value));
            frm.ShowDialog();

            _RefreshLicensesHistory();
        }

        public void Clear()
        {
            _dtDriverLocalLicensesHistory?.Clear();
            _dtDriverInternationalLicensesHistory?.Clear();
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}