using DVLD.GlobalClass;
using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        private int _SelectedLicenseID = -1;

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicenseApplication(int licenseID)
        {
            InitializeComponent();

            _SelectedLicenseID = licenseID;

            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            if (_SelectedLicenseID == -1)
            {
                return;
            }

            if(clsDetainedLicense.IsLicenseDetained(_SelectedLicenseID) == false)
            {
                MessageBox.Show("Selected License is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLicenseID.Text = _SelectedLicenseID.ToString();
            lblDetainID.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DetainedLicenseInfo.DetainID.ToString();
            lblDetainDate.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DetainedLicenseInfo.DetainDate.ToString("dd/MM/yyyy");
            lblFineFees.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DetainedLicenseInfo.FineFees.ToString("N2");
            lblTotalFees.Text = 
                (ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DetainedLicenseInfo.FineFees + clsApplicationType.Find((int)clsApplications.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees).ToString("N2");

            llShowLicenseHistory.Enabled = true;
            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int releaseApplicationID = -1;

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicense.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref releaseApplicationID))
            {
                MessageBox.Show("Failed to release detained license, try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblApplicationID.Text = releaseApplicationID.ToString();

            btnRelease.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplications.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees.ToString("N2");
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void frmReleaseDetainedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtLicenseIDFocus();
        }
    }
}