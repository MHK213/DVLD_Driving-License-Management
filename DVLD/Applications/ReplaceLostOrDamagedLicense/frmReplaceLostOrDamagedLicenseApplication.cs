using DVLD.GlobalClass;
using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD_Business;
using System;
using System.Windows.Forms;
using static DVLD_Business.clsLicense;

namespace DVLD.Applications.ReplaceLostOrDamagedLicense
{
    public partial class frmReplaceLostOrDamagedLicenseApplication : Form
    {
        private int _NewLicenseID = -1;

        public frmReplaceLostOrDamagedLicenseApplication()
        {
            InitializeComponent();
        }

        private int _GetApplicationTypeID()
        {
            return (rbDamagedLicense.Checked) ? (int)clsLicense.enIssueReason.ReplacementForDamaged : (int)clsLicense.enIssueReason.ReplacementForLost;
        }

        private enIssueReason _GetIssueReason()
        {
            return (rbDamagedLicense.Checked) ? clsLicense.enIssueReason.ReplacementForDamaged : clsLicense.enIssueReason.ReplacementForLost;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int oldLicenseID = obj;

            lblOldLicenseID.Text = oldLicenseID.ToString();
            llShowLicenseHistory.Enabled = (oldLicenseID != -1);

            if (oldLicenseID == -1) return;

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected License is not Active, choose an active license", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnIssueReplacement.Enabled = false;
                return;
            }
            
            btnIssueReplacement.Enabled = true;
        }

        private void frmReplaceLostOrDamagedLicenseApplication_Load(object sender, EventArgs e)
        {

            ctrlDriverLicenseInfoWithFilter1.TxtLicenseIDFocus();
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMMM/yyyy");
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            rbDamagedLicense.Checked = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Issue a Replacement for the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense newLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicense.ReplaceLicense(_GetIssueReason(), clsGlobal.CurrentUser.UserID);

            if(newLicense != null)
            {
                MessageBox.Show($"License Replaced Successfully With ID : {newLicense.LicenseID}", "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
                gbReplacementFor.Enabled = false;
                btnIssueReplacement.Enabled = false;
                llShowLicenseInfo.Enabled = true;

                lblApplicationID.Text = newLicense.ApplicationID.ToString();
                lblRreplacedLicenseID.Text = newLicense.LicenseID.ToString();

                _NewLicenseID = newLicense.LicenseID;
            }
            else
            {
                MessageBox.Show("Faild to Replace the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void frmReplaceLostOrDamagedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtLicenseIDFocus();
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString("C2");
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString("C2");
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}