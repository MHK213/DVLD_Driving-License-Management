using DVLD.Properties;
using DVLD_Business;
using System.Windows.Forms;
using System.IO;

namespace DVLD.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        public int LicenseID
        {
            get { return _LicenseID; }
        }

        private clsLicense _License = null;
        public clsLicense SelectedLicense
        {
            get { return _License; }
        }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            _LicenseID = -1;
            _License = null;

            lblClass.Text = string.Empty;
            lblFullName.Text = string.Empty;
            lblLicenseID.Text = string.Empty;
            lblNationalNo.Text = string.Empty;
            lblGendor.Text = string.Empty;
            lblIssueDate.Text = string.Empty;
            lblIssueReason.Text = string.Empty;
            lblNotes.Text = string.Empty;
            lblIsActive.Text = string.Empty;
            lblDateOfBirth.Text = string.Empty;
            lblDriverID.Text = string.Empty;
            lblExpirationDate.Text = string.Empty;
            lblIsDetained.Text = string.Empty;

            pbPersonImage.Image = Properties.Resources.Male_512;
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        public void LoadInfo(int licenseID)
        {
            _ResetDefaultValues();

            _LicenseID = licenseID;

            _License = clsLicense.FindLicenseByID(licenseID);

            if(_License == null) 
            {
                MessageBox.Show("No License Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                
                return;
            }

            lblClass.Text = _License.LicenseClass.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = (_License.DriverInfo.PersonInfo.Gender == 0) ? "Male" : "Female";
            lblIssueDate.Text = _License.IssueDate.ToString("yyyy-MM-dd");
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = (_License.Notes == "") ? "No Notes" : _License.Notes;
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString("yyyy-MM-dd");
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToString("yyyy-MM-dd");
            lblIsDetained.Text = (_License.IsDetained) ? "Yes" : "No";

            _LoadPersonImage();
        }
    }
}