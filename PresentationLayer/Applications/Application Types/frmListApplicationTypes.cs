using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Applications.Application_Types
{
    public partial class frmListApplicationTypes : Form
    {
        private DataTable _dtApplicationType;
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _dtApplicationType = clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtApplicationType;
            lblRecordsCount.Text = dgvApplicationTypes.Rows.Count.ToString();

            dgvApplicationTypes.Columns["ApplicationTypeID"].HeaderText = "ID";
            dgvApplicationTypes.Columns["ApplicationTypeID"].Width = 110;


            dgvApplicationTypes.Columns["ApplicationTypeTitle"].HeaderText = "Title";
            dgvApplicationTypes.Columns["ApplicationTypeTitle"].Width = 400;

            dgvApplicationTypes.Columns["ApplicationFees"].HeaderText = "Fees";
            dgvApplicationTypes.Columns["ApplicationFees"].Width = 100;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frmEdit = new frmEditApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frmEdit.ShowDialog();
            frmListApplicationTypes_Load(null, null);
        }
    }
}
