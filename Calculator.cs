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
    public partial class Calculator : Form
    {
        private bool _isNewCalculation = false;

        public Calculator()
        {
            InitializeComponent();
            displaylabel.Text = "0";
            resultlabel.Text = "";

          
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Control btn = sender as Control;
            if (btn == null) return;

            if (displaylabel.Text == "0" || _isNewCalculation)
            {
                displaylabel.Text = btn.Text;
                _isNewCalculation = false;
            }
            else
            {
                displaylabel.Text += btn.Text;
            }

            displaylabel.Refresh();
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Control btn = sender as Control;
            if (btn == null) return;

            _isNewCalculation = false;
            string text = displaylabel.Text;

            // Append whatever operator symbol is on the button
            displaylabel.Text += btn.Text;
        }

        private void DecimalButton_Click(object sender, EventArgs e)
        {
            if (_isNewCalculation)
            {
                displaylabel.Text = "0.";
                _isNewCalculation = false;
                return;
            }

            displaylabel.Text += ".";
            displaylabel.Refresh();
           
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            displaylabel.Text = "0";
            resultlabel.Text = "";
            _isNewCalculation = false;
            displaylabel.Refresh();
            resultlabel.Refresh();
        }

        private void BackspaceButton_Click(object sender, EventArgs e)
        {
            if (displaylabel.Text.Length > 1)
            {
                displaylabel.Text = displaylabel.Text.Substring(0, displaylabel.Text.Length - 1);
            }
            else
            {
                displaylabel.Text = "0";
                resultlabel.Text = "";
            }
            displaylabel.Refresh();
            resultlabel.Refresh();
        }

        private void PercentageButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(displaylabel.Text, out double val))
            {
                val = val / 100.0;
                displaylabel.Text = val.ToString();
            }
            displaylabel.Refresh();
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResultButton_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = displaylabel.Text;

                expression = expression.Replace("×", "*").Replace("x", "*").Replace("÷", "/");

                DataTable dt = new DataTable();
                var result = dt.Compute(expression, " " + " ");

                resultlabel.Text = result.ToString();
                _isNewCalculation = true;

                
            }
            catch (Exception)
            {
                resultlabel.Text = "Error";
                _isNewCalculation = true;
            }
            displaylabel.Refresh();
            resultlabel.Refresh();

            
        }
    




















        private void Calculator_Load(object sender, EventArgs e)
        {

        }

        
    }
}
