using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OffsetAlignmentDemo
{
    public partial class OffsetDialog : Form
    {
        public enum status { OK, CANCEL };
        public status Status = status.CANCEL;
        public double[] offsets = new double[5];
        public OffsetDialog()
        {
            InitializeComponent();
        }

        public status Display()
        {
            this.ShowDialog();
            return Status;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (chkETW.Checked)
                offsets[0] = Double.Parse(txtETW.Text);
            else
                offsets[0] = 0;
            if (chkBoC.Checked)
                offsets[1] = Double.Parse(txtBoC.Text);
            else
                offsets[1] = 0;
            if (chkSidewalkIn.Checked)
                offsets[2] = Double.Parse(txtSidewalkIn.Text);
            else
                offsets[2] = 0;
            if (chkSidewalkOut.Checked)
                offsets[3] = Double.Parse(txtSidewalkOut.Text);
            else
                offsets[3] = 0;
            if (chkROW.Checked)
                offsets[4] = Double.Parse(txtROW.Text);
            else
                offsets[4] = 0;

            Status = status.OK;
            this.Hide();

        }
    }
}
