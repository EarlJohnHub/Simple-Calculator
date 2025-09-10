using System;
using System.Windows.Forms;

namespace Simple_Calculator
{
    public partial class Form1 : Form
    {
        private string input = "";      // stores the current input
        private string operation = "";  // stores the selected operation (+, -, *, /, %)
        private double num1 = 0;        // first number
        private double num2 = 0;        // second number

        public Form1()
        {
            InitializeComponent();

            //// Number buttons
            //btn_zero.Click += btn_zero_Click;
            //btn_one.Click += btn_one_Click;
            //btn_two.Click += btn_two_Click;
            //btn_three.Click += btn_three_Click;
            //btn_four.Click += btn_four_Click;
            //btn_five.Click += btn_five_Click;
            //btn_six.Click += btn_six_Click;
            //btn_seven.Click += btn_seven_Click;
            //btn_eight.Click += btn_eight_Click;
            //btn_nine.Click += btn_nine_Click;

            //// Operator buttons
            //btn_plus.Click += btn_plus_Click;
            //btn_min.Click += btn_min_Click;
            //btn_mul.Click += btn_mul_Click;
            //btn_divide.Click += btn_divide_Click;
            //btn_percent.Click += btn_percent_Click;

            //// Special buttons
            //btn_equal.Click += btn_equal_Click;
            //btn_clear.Click += btn_clear_Click;
            //btn_delete.Click += btn_delete_Click;
        }

        // ------------------ NUMBER BUTTONS ------------------
        private void btn_zero_Click(object sender, EventArgs e) { AddNumber("0"); }
        private void btn_one_Click(object sender, EventArgs e) { AddNumber("1"); }
        private void btn_two_Click(object sender, EventArgs e) { AddNumber("2"); }
        private void btn_three_Click(object sender, EventArgs e) { AddNumber("3"); }
        private void btn_four_Click(object sender, EventArgs e) { AddNumber("4"); }
        private void btn_five_Click(object sender, EventArgs e) { AddNumber("5"); }
        private void btn_six_Click(object sender, EventArgs e) { AddNumber("6"); }
        private void btn_seven_Click(object sender, EventArgs e) { AddNumber("7"); }
        private void btn_eight_Click(object sender, EventArgs e) { AddNumber("8"); }
        private void btn_nine_Click(object sender, EventArgs e) { AddNumber("9"); }

        private void AddNumber(string num)
        {
            input += num;
            textBox1.Text = input;
        }

        // Decimal
        private void btn_dot_Click(object sender, EventArgs e)
        {
            if(!input.Contains("."))
            {
                if (string.IsNullOrEmpty(input))
                    input = "0.";
                else
                    input += ".";

                textBox1.Text = input;
            }
        }

        // ------------------ OPERATOR BUTTONS ------------------
        private void btn_plus_Click(object sender, EventArgs e) { SetOperator("+"); }
        private void btn_min_Click(object sender, EventArgs e) { SetOperator("-"); }
        private void btn_mul_Click(object sender, EventArgs e) { SetOperator("*"); }
        private void btn_divide_Click(object sender, EventArgs e) { SetOperator("/"); }
        // private void btn_percent_Click(object sender, EventArgs e) { SetOperator("%"); }

        private void SetOperator(string op)
        {
            // If there's an input, store it as num1 and prepare for next operand
            if (!string.IsNullOrEmpty(input))
            {
                if (!double.TryParse(input, out num1)) return;
                input = "";
                operation = op;
                textBox1.Text = num1 + " " + operation;
            }
            else
            {
                // If user presses operator repeatedly, allow replacing the operator
                operation = op;
                textBox1.Text = num1 + " " + operation;
            }
        }

        // ------------------ EQUAL BUTTON ------------------
        // ---------- Equals button ----------
        private void btn_equal_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation) || string.IsNullOrEmpty(input)) return;
            if (!double.TryParse(input, out num2)) return;

            double result = 0;
            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        return;
                    }
                    result = num1 / num2;
                    break;
                default:
                    // unknown operator
                    return;
            }

            // Show and allow chaining with the result
            textBox1.Text = result.ToString();
            input = result.ToString();
            operation = ""; // reset operator so user can continue
            num1 = result;  // keep result in num1 for possible further operations
        }
        // ---------- Percent button (fixed behavior) ----------
        private void btn_percent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input)) return;

            if (!double.TryParse(input, out double value)) return;

            if (!string.IsNullOrEmpty(operation))
            {
                // When there's a pending binary operator:
                // - for + or - : percent means "percent of num1"  => num1 * (value/100)
                // - for * or / : percent means "value as fraction" => value/100
                if (operation == "+" || operation == "-")
                {
                    value = num1 * value / 100.0;
                }
                else // "*" or "/"
                {
                    value = value / 100.0;
                }
            }
            else
            {
                // No operator: percent just converts the current input to value/100
                value = value / 100.0;
            }

            // Replace the current input with the computed percent value
            input = value.ToString();
            textBox1.Text = input;
        }

        // ------------------ CLEAR BUTTON ------------------
        private void btn_clear_Click(object sender, EventArgs e)
        {
            input = "";
            num1 = 0;
            num2 = 0;
            operation = "";
            textBox1.Clear();
        }

        // ------------------ DELETE BUTTON ------------------
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input)) return;
            input = input.Substring(0, input.Length - 1);
            textBox1.Text = input;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

    }
}
