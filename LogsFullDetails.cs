using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class LogsFullDetails : Form
    {
        public LogsFullDetails(string batchRef, string productname, string logId, string username, string prod, string action, string qty, string price, string total, string date, string desc)
        {
            InitializeComponent();
            // Assigning to your FoxBigLabels
            // Replace 'FoxBigLabel1' with your actual label names
            lblBatchid.Text = batchRef;
            lblProductname.Text = productname;
            lblLogID.Text = logId;
            lblusername.Text = username;
            lblAction.Text = prod;
            lblAction.Text = action;
            lblQty.Text = qty;
            lblPrice.Text = price;
            lblTotal.Text = total;
            lblDate.Text = date;
            lblDesc.Text = desc;
            
        }

       
        private void DetailsForm_Click(object sender, EventArgs e)
        {

        }

        private void lblProductname_Click(object sender, EventArgs e)
        {

        }
    }
}
