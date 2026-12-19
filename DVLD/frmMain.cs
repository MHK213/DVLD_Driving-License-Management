using DVLD.Applications.Applications_Types;
using DVLD.Applications.Local_Driving_License;
using DVLD.Applications.Release_Detained_License;
using DVLD.Applications.Renew_Local_License;
using DVLD.Applications.ReplaceLostOrDamagedLicense;
using DVLD.Drivers;
using DVLD.GlobalClass;
using DVLD.Licenses.Detain_Licenses;
using DVLD.Login;
using DVLD.Test.TestTypes;
using DVLD.User;
using System;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmMain : Form
    {
        private frmLogin _LoginForm;
        public frmMain(frmLogin loginForm)
        {
            InitializeComponent();

            _LoginForm = loginForm;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmPeople)
                {
                    child.Activate();
                    return;
                }
            }

            frmPeople people = new frmPeople();

            people.MdiParent = this;

            people.Show();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmUserInfo)
                {
                    child.Activate();
                    return;
                }
            }

            frmUserInfo userInfo = new frmUserInfo(clsGlobal.CurrentUser.UserID);

            userInfo.MdiParent = this;
            userInfo.Show();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmChangePassword)
                {
                    child.Activate();
                    return;
                }
            }

            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);

            frm.MdiParent = this;
            frm.Show();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
            _LoginForm.Show();
        }

        private void UsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmManageUsers)
                {
                    child.Activate();
                    return;
                }
            }

            frmManageUsers users = new frmManageUsers();

            users.MdiParent = this;
            users.Show();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Applications.Applications_Types.frmApplicationsTypesList)
                {
                    child.Activate();
                    return;
                }
            }

            frmApplicationsTypesList frm = new frmApplicationsTypesList();
            frm.MdiParent = this;

            frm.Show();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Test.TestTypes.frmTestTypesList)
                {
                    child.Activate();
                    return;
                }
            }

            frmTestTypesList frm = new frmTestTypesList();
            frm.MdiParent = this;

            frm.Show();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmAddUpdateLocalDrivingLicesnseApplication)
                {
                    child.Activate();
                    return;
                }
            }

            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.MdiParent = this;

            frm.Show();
        }

        private void manageLocalDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmListLocalDrivingLicesnseApplications)
                {
                    child.Activate();
                    return;
                }
            }

            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.MdiParent = this;

            frm.Show();
        }

        private void retakeTestToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmListLocalDrivingLicesnseApplications)
                {
                    child.Activate();
                    return;
                }
            }

            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications(); 
            frm.MdiParent = this;

            frm.Show();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmRenewLocalDrivingLicenseApplication)
                {
                    child.Activate();
                    return;
                }
            }

            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.MdiParent = this;

            frm.Show();
        }

        private void ReplacementLostOrDamagedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmReplaceLostOrDamagedLicenseApplication)
                {
                    child.Activate();
                    return;
                }
            }

            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.MdiParent = this;

            frm.Show();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmListDrivers)
                {
                    child.Activate();
                    return;
                }
            }

            frmListDrivers frm = new frmListDrivers();
            frm.MdiParent = this;

            frm.Show();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmDetainLicenseApplication)
                {
                    child.Activate();
                    return;
                }
            }

            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.MdiParent = this;

            frm.Show();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmReleaseDetainedLicenseApplication)
                {
                    child.Activate();
                    return;
                }
            }

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.MdiParent = this;

            frm.Show();
        }

        private void ManageDetainedLicensestoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is frmListDetainedLicenses)
                {
                    child.Activate();
                    return;
                }
            }

            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.MdiParent = this;

            frm.Show();
        }
    }
}