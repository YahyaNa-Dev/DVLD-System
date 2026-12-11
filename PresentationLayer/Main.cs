using PresentationLayer.Applications.Application_Types;
using PresentationLayer.Applications.International_License;
using PresentationLayer.Applications.Renew_Local_License;
using PresentationLayer.Applications.ReplaceLostOrDamagedLicense;
using PresentationLayer.Applications.Rlease_Detained_License;
using PresentationLayer.Detain_License;
using PresentationLayer.Drivers;
using PresentationLayer.Global_Classes;
using PresentationLayer.Local_Driving_License;
using PresentationLayer.Login;
using PresentationLayer.People.Controls;
using PresentationLayer.Tests.Test_Types;
using PresentationLayer.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class Main : Form
    {
        private frmLogin _frmLogin;
        int _CurrentUser = -1;
        public Main(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople people = new frmListPeople();
            people.ShowDialog();
        }

        private void employeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUser frmList = new frmListUser();
            frmList.ShowDialog();
        }

        private void currentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo info = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            info.Show();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword info = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            info.Show();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes applicationTypes = new frmListApplicationTypes();
            applicationTypes.ShowDialog();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            frmListTestTypes testTypes = new frmListTestTypes();
            testTypes.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication addUpdateLocalDrivingLicesnseApplication = new frmAddUpdateLocalDrivingLicesnseApplication();
            addUpdateLocalDrivingLicesnseApplication.ShowDialog();

        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication renewLocalDrivingLicenseApplication = new frmRenewLocalDrivingLicenseApplication();
            renewLocalDrivingLicenseApplication.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication replaceLostOrDamagedLicenseApplication = new frmReplaceLostOrDamagedLicenseApplication();
            replaceLostOrDamagedLicenseApplication.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers drivers = new frmListDrivers();
            drivers.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication detainLicenseApplication = new frmDetainLicenseApplication();
            detainLicenseApplication.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication releaseDetainedLicenseApplication = new frmReleaseDetainedLicenseApplication();
            releaseDetainedLicenseApplication.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses listDetainedLicenses = new frmListDetainedLicenses();
            listDetainedLicenses.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicesnseApplications frm = new frmListInternationalLicesnseApplications();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication releaseDetainedLicenseApplication = new frmReleaseDetainedLicenseApplication();
            releaseDetainedLicenseApplication.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }
    }
}
