using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.User
{
    public partial class CtrlUserCard : UserControl
    {

        private clsUser _user;

        private int _UserID = -1;
        private int UserID
        {
            get
            {
                return _UserID;
            }
        }
        public CtrlUserCard()
        {
            InitializeComponent();
        }

        private void _ResetPersonInfo()
        {
            ctrlPersonCard1.ResetPersonInfo();
            lblUserName.Text = "[???]";
            lblUserID.Text = "[???]";
            lblIsActive.Text = "[???]";
        }
        private void _FillUserInfo()
        {
            ctrlPersonCard1.LoadPersonInfo(_user.PersonID);
            lblUserName.Text = _user.UserName;
            lblUserID.Text = _user.UserID.ToString();
            lblIsActive.Text = _user.IsActive ? "Yes" : "No";
        }
        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            _user = clsUser.FindByUserID(UserID);

            if(_user == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No User with UserID = " + UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillUserInfo();
        }

    
    }
}
