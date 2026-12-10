using System;
using System.Globalization;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private double lastOperand = 0;
        private string operation = "";
        private string lastOperation = "";
        private bool newNumber = true;
        private bool hasLastOperation = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void Number_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (newNumber || txtDisplay.Text == "0" || txtDisplay.Text == "Error")
            {
                txtDisplay.Text = btn.Text;
                newNumber = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }

            hasLastOperation = false;
        }

        private void Decimal_Click(object sender, EventArgs e)
        {
            string sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            if (newNumber || txtDisplay.Text == "0" || txtDisplay.Text == "Error")
            {
                txtDisplay.Text = "0" + sep;
                newNumber = false;
                hasLastOperation = false;
                return;
            }

            if (!txtDisplay.Text.Contains(sep) && !txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += sep;
            }
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (!double.TryParse(txtDisplay.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double currentValue))
                return;

            // Хэрэв өмнөх үйлдэл идэвхтэй бөгөөд шинэ тоо аль хэдийн оруулсан бол эхлээд бодно
            if (!string.IsNullOrEmpty(operation) && !newNumber)
            {
                if (!TryCalculate(firstNumber, currentValue, operation, out double chainResult))
                    return;

                firstNumber = chainResult;
                txtDisplay.Text = FormatResult(firstNumber);
            }
            else
            {
                firstNumber = currentValue;
            }

            operation = btn.Text;
            newNumber = true;
            hasLastOperation = false;
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double currentValue))
                return;

            if (!string.IsNullOrEmpty(operation))
            {
                double secondNumber = newNumber ? firstNumber : currentValue;
                if (!TryCalculate(firstNumber, secondNumber, operation, out double result))
                    return;

                firstNumber = result;
                lastOperand = secondNumber;
                lastOperation = operation;
                hasLastOperation = true;
                operation = "";
                newNumber = true;

                txtDisplay.Text = FormatResult(result);
            }
            else if (hasLastOperation && !string.IsNullOrEmpty(lastOperation))
            {
                // '=' товчийг дахин дарахад сүүлийн үйлдлийг давтах
                if (!TryCalculate(currentValue, lastOperand, lastOperation, out double repeatedResult))
                    return;

                firstNumber = repeatedResult;
                newNumber = true;
                txtDisplay.Text = FormatResult(repeatedResult);
            }
        }

        private bool TryCalculate(double left, double right, string op, out double result)
        {
            result = 0;

            switch (op)
            {
                case "+":
                    result = left + right;
                    return true;

                case "-":
                    result = left - right;
                    return true;

                case "*":
                case "×":
                    result = left * right;
                    return true;

                case "/":
                case "÷":
                    if (right == 0)
                    {
                        MessageBox.Show("0-д хувааж болохгүй!", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDisplay.Text = "Error";
                        newNumber = true;
                        operation = "";
                        hasLastOperation = false;
                        return false;
                    }
                    result = left / right;
                    return true;

                default:
                    return false;
            }
        }

        private static string FormatResult(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "Error";

            return Math.Round(value, 10).ToString(CultureInfo.CurrentCulture);
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            lastOperand = 0;
            operation = "";
            lastOperation = "";
            newNumber = true;
            hasLastOperation = false;
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (newNumber || txtDisplay.Text == "Error")
            {
                txtDisplay.Text = "0";
                newNumber = true;
                return;
            }

            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text[..^1];
                if (txtDisplay.Text == "-")
                {
                    txtDisplay.Text = "0";
                    newNumber = true;
                }
            }
            else
            {
                txtDisplay.Text = "0";
                newNumber = true;
            }
        }

        private void ToggleSign_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || txtDisplay.Text == "Error") return;

            if (txtDisplay.Text.StartsWith("-"))
                txtDisplay.Text = txtDisplay.Text[1..];
            else
                txtDisplay.Text = "-" + txtDisplay.Text;
        }

        private void btn0_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn1_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn2_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn3_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn4_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn5_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn5_Click_1(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn6_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn6_Click_1(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn7_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn8_Click(object sender, EventArgs e) => Number_Click(sender, e);
        private void btn9_Click(object sender, EventArgs e) => Number_Click(sender, e);

        private void btnDot_Click(object sender, EventArgs e) => Decimal_Click(sender, e);
        private void btnBackspace_Click(object sender, EventArgs e) => Backspace_Click(sender, e);
        private void btnSign_Click(object sender, EventArgs e) => ToggleSign_Click(sender, e);

        private void btnPlus_Click(object sender, EventArgs e) => Operator_Click(sender, e);
        private void btnMinus_Click(object sender, EventArgs e) => Operator_Click(sender, e);
        private void btnMultiply_Click(object sender, EventArgs e) => Operator_Click(sender, e);
        private void btnDivide_Click(object sender, EventArgs e) => Operator_Click(sender, e);

        private void btnEqual_Click(object sender, EventArgs e) => Equal_Click(sender, e);
        private void btnClear_Click(object sender, EventArgs e) => Clear_Click(sender, e);
    }
}