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
    public partial class ExportNoSelect : Form
    {
        public ExportNoSelect(string message)
        {
            InitializeComponent();
            messagelbl.Text = message;
        }

        private void ExportNoSelect_Load(object sender, EventArgs e)
        {

        }

        private void foxButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
