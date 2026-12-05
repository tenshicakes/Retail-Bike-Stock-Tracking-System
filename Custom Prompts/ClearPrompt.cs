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
    public partial class ClearPrompt : Form
    {
        public string UserChoice = "Cancel";
        public ClearPrompt(string message)
        {
            InitializeComponent();
            messagelbl.Text = message;
        }

        private void selectedbtn_Click(object sender, EventArgs e) 
        { UserChoice = "Selected"; 
          this.Close();
            
        
        }
        private void batchbtn_Click(object sender, EventArgs e) 
        { UserChoice = "Batch"; this.Close(); }
        private void allbtn_Click(object sender, EventArgs e) 
        { UserChoice = "All"; this.Close(); }




        private void ClearPrompt_Load(object sender, EventArgs e)
        {

        }
    }
}
