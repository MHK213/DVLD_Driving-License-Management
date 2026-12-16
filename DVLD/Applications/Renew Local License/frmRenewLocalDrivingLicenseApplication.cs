using DVLD.GlobalClass;
using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Applications.Renew_Local_License
{
    public partial class frmRenewLocalDrivingLicenseApplication : Form
    {
        private int _NewLicenseID = -1;

        public frmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmRenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtLicenseIDFocus();

            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");

            lblExpirationDate.Text = "[???]";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplications.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int oldLicenseSelected = obj;

            lblOldLicenseID.Text = oldLicenseSelected.ToString();
            llShowLicenseHistory.Enabled = (oldLicenseSelected !=-1);

            if (oldLicenseSelected == -1) return;

            int defaultValidityLength = clsLicense.FindLicenseByID(oldLicenseSelected).LicenseClass.DefaultValidityLength;
            lblExpirationDate.Text = DateTime.Now.AddYears(defaultValidityLength).ToString("dd/MMM/yyyy");

            lblLicenseFees.Text = clsLicense.FindLicenseByID(oldLicenseSelected).LicenseClass.ClassFees.ToString();
            lblTotalFees.Text = (clsApplicationType.Find((int)clsApplications.enApplicationType.RenewDrivingLicense).ApplicationFees + 
                clsLicense.FindLicenseByID(oldLicenseSelected).LicenseClass.ClassFees).ToString();

            txtNotes.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.Notes;

            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicense.IsLicenseExpired())
            {
                MessageBox.Show($"Selected License is not yet expired, it will expire on: {ctrlDriverLicenseInfoWithFilter1.SelectedLicense.ExpirationDate.ToString("dd/MMM/yyyy")}", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnRenewLicense.Enabled = false;
                return;
            }

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected License is not Active, choose an active license", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnRenewLicense.Enabled = false;
                return;
            }

            btnRenewLicense.Enabled = true;
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to renew this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense newLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.RenewLicense(txtNotes.Text, clsGlobal.CurrentUser.UserID);

            if(newLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _NewLicenseID = newLicense.LicenseID;
            lblApplicationID.Text = newLicense.ApplicationID.ToString();
            lblRenewedLicenseID.Text = _NewLicenseID.ToString();

            MessageBox.Show($"License Renewed Successfully With ID : {newLicense.LicenseID}", "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenewLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);

            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmRenewLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtLicenseIDFocus();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}