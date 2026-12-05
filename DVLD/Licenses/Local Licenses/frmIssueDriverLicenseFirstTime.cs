using DVLD.GlobalClass;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Licenses.Local_Licenses
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        private int _LocalDrivingLicenseApplicationID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplicationInfo;

        public frmIssueDriverLicenseFirstTime(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();

            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();

            if (_LocalDrivingLicenseApplicationID != -1)
            {
                _LocalDrivingLicenseApplicationInfo = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);

                if (_LocalDrivingLicenseApplicationInfo == null)
                {
                    MessageBox.Show($"No Applicaiton with ID : {_LocalDrivingLicenseApplicationID}", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                if (!_LocalDrivingLicenseApplicationInfo.PassedAllTests())
                {
                    MessageBox.Show("Person Should Pass All Tests First.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                int LicenseID = _LocalDrivingLicenseApplicationInfo.GetActiveLicenseID();

                if (LicenseID != -1)
                {
                    MessageBox.Show($"Person already has License before with License ID : { LicenseID}", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;

                }

                ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
            }
            else
            {
                txtNotes.Text = "";

                MessageBox.Show($"There is no L.D.L.A with this ID: {_LocalDrivingLicenseApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            int licenseID = _LocalDrivingLicenseApplicationInfo.IssueLicenseForTheFirstTime(clsGlobal.CurrentUser.UserID, txtNotes.Text);

            if (licenseID != -1)
            {
                MessageBox.Show($"License Issued Successfully with License ID : {licenseID}",
                    "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("License Was not Issued ! ",
                 "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}