using System;
using System.Windows.Forms;

namespace Assignment4_1_2
{
    public partial class Form1 : Form
    {
        private readonly ICalculator calculator = new Math();

        public Form1()
        {
            InitializeComponent();
        }

        private void Calculate(string operation)
        {
            if (!double.TryParse(txtFirstNumber.Text, out double a) ||
                !double.TryParse(txtSecondNumber.Text, out double b))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            try
            {
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = calculator.Add(a, b);
                        break;

                    case "-":
                        result = calculator.Subtract(a, b);
                        break;

                    case "*":
                        result = calculator.Multiply(a, b);
                        break;

                    case "/":
                        result = calculator.Divide(a, b);
                        break;
                }

                txtResult.Text = result.ToString();
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculate("+");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            Calculate("-");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            Calculate("*");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            Calculate("/");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Clear();
            txtSecondNumber.Clear();
            txtResult.Clear();

            txtFirstNumber.Focus();
        }
    }
}