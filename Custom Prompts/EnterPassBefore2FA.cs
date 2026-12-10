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
    public partial class EnterPassBefore2FA : Form
    {
        public EnterPassBefore2FA()
        {
            InitializeComponent();
        }

        private void okbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void messagelbl_Click(object sender, EventArgs e)
        {

        }
    }
}
