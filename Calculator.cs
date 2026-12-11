using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class Calculator : Form
    {
        private bool _isNewCalculation = false;
        private static readonly char[] Operators = { '+', '-', '×', '÷', '*', '/' };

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
                if (_isNewCalculation)
                {
                    resultlabel.Text = "";
                    _isNewCalculation = false;
                }
            }
            else
            {
                displaylabel.Text += btn.Text;
            }

            displaylabel.Refresh();
            resultlabel.Refresh();
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Control btn = sender as Control;
            if (btn == null || string.IsNullOrEmpty(btn.Text)) return;


            string op = btn.Text.Replace("−", "-").Replace("–", "-");


            if (_isNewCalculation)
            {
                if (!string.IsNullOrEmpty(resultlabel.Text) &&
                    resultlabel.Text != "Error" &&
                    resultlabel.Text != "Cannot divide by zero")
                {
                    displaylabel.Text = resultlabel.Text;
                }
                else
                {
                    displaylabel.Text = "0";
                }

                resultlabel.Text = "";
                _isNewCalculation = false;
            }

            string text = displaylabel.Text;

 
            if (text.EndsWith("."))
            {
                text = text.Substring(0, text.Length - 1);
            }


            if (text == "0" && op == "-")
            {
                displaylabel.Text = "-";
            }
            else if (text == "-")
            {
                displaylabel.Text = (op == "-") ? "-" : "0" + op;
            }
            else if (text.Length > 0 && IsOperator(text[text.Length - 1]))
            {
 
                displaylabel.Text = text.Substring(0, text.Length - 1) + op;
            }
            else
            {
                displaylabel.Text = text + op;
            }

            displaylabel.Refresh();
            resultlabel.Refresh();
        }

        private void DecimalButton_Click(object sender, EventArgs e)
        {
            if (_isNewCalculation)
            {
                displaylabel.Text = "0.";
                resultlabel.Text = "";
                _isNewCalculation = false;
                displaylabel.Refresh();
                resultlabel.Refresh();
                return;
            }

            string text = displaylabel.Text;

 
            if (text.Length > 0 && IsOperator(text[text.Length - 1]))
            {
                displaylabel.Text += "0.";
                displaylabel.Refresh();
                return;
            }


            int lastOpIndex = text.LastIndexOfAny(Operators);
            string currentNumber = lastOpIndex >= 0 ? text.Substring(lastOpIndex + 1) : text;

            if (!currentNumber.Contains("."))
            {
                displaylabel.Text += ".";
                displaylabel.Refresh();
            }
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
            if (_isNewCalculation)
            {
                _isNewCalculation = false;
                if (resultlabel.Text == "Error" || resultlabel.Text == "Cannot divide by zero")
                {
                    displaylabel.Text = "0";
                    resultlabel.Text = "";
                    displaylabel.Refresh();
                    resultlabel.Refresh();
                    return;
                }
            }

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

            if (_isNewCalculation &&
                decimal.TryParse(resultlabel.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal resVal))
            {
                decimal pct = resVal / 100m;
                displaylabel.Text = pct.ToString("0.##########", CultureInfo.InvariantCulture);
                resultlabel.Text = "";
                _isNewCalculation = false;
                displaylabel.Refresh();
                resultlabel.Refresh();
                return;
            }

            string text = displaylabel.Text;
            int lastOpIndex = text.LastIndexOfAny(Operators);

            if (lastOpIndex == 0 && text[0] == '-')
            {
                lastOpIndex = -1;
            }

            string prefix = lastOpIndex >= 0 ? text.Substring(0, lastOpIndex + 1) : "";
            string targetToken = lastOpIndex >= 0 ? text.Substring(lastOpIndex + 1) : text;

            if (decimal.TryParse(targetToken, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                decimal pct = val / 100m;
                displaylabel.Text = prefix + pct.ToString("0.##########", CultureInfo.InvariantCulture);
                displaylabel.Refresh();
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResultButton_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = displaylabel.Text.Trim();
              
                while (expression.Length > 0 && (IsOperator(expression[expression.Length - 1]) || expression.EndsWith(".")))
                {
                    expression = expression.Substring(0, expression.Length - 1);
                }

                if (string.IsNullOrEmpty(expression))
                {
                    displaylabel.Text = "0";
                    resultlabel.Text = "0";
                    _isNewCalculation = true;
                    displaylabel.Refresh();
                    resultlabel.Refresh();
                    return;
                }

                displaylabel.Text = expression;

                string evalExpression = expression
                    .Replace("×", "*")
                    .Replace("x", "*")
                    .Replace("X", "*")
                    .Replace("÷", "/")
                    .Replace("−", "-")
                    .Replace("–", "-");

                DataTable dt = new DataTable();
                object rawResult = dt.Compute(evalExpression, string.Empty);

                if (rawResult == null || rawResult == DBNull.Value)
                {
                    resultlabel.Text = "Error";
                }
                else
                {
                    double numericCheck = Convert.ToDouble(rawResult, CultureInfo.InvariantCulture);
                    if (double.IsInfinity(numericCheck) || double.IsNaN(numericCheck))
                    {
                        resultlabel.Text = "Cannot divide by zero";
                    }
                    else
                    {
                        decimal cleanDecimal = Convert.ToDecimal(rawResult, CultureInfo.InvariantCulture);
                        resultlabel.Text = cleanDecimal.ToString("0.##########", CultureInfo.InvariantCulture);
                    }
                }

                _isNewCalculation = true;
            }
            catch (DivideByZeroException)
            {
                resultlabel.Text = "Cannot divide by zero";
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

        private bool IsOperator(char c)
        {
            return Array.IndexOf(Operators, c) >= 0;
        }

private void Calculator_Load(object sender, EventArgs e)
        {

        }

        
    }
}
