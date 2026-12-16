using System;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class ExportPrompt : Form
    {
        public string UserChoice = "";

        public ExportPrompt(string message, bool hasSelection = true)
        {
            InitializeComponent();
            messagelbl.Text = message;

            selectedbtn.Enabled = hasSelection;
            batchbtn.Enabled = hasSelection;

            exportallbtn.Click -= exportallbtn_Click;
            exportallbtn.Click += exportallbtn_Click;
        }

        private void selectedbtn_Click(object sender, EventArgs e)
        {
            UserChoice = "Selected";
            this.Close();
        }

        private void batchbtn_Click(object sender, EventArgs e)
        {
            UserChoice = "Batch";
            this.Close();
        }

        private void exportallbtn_Click(object sender, EventArgs e)
        {
            UserChoice = "All";
            this.Close();
        }

        private void ExportPrompt_Load(object sender, EventArgs e)
        {

        }
    }
}