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
    public partial class LogoutConfirm : Form
    {
        public LogoutConfirm()
        {
            InitializeComponent();
        }

        private void yesbtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void nobtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void LogoutConfirm_Load(object sender, EventArgs e)
        {

        }
    }
}
