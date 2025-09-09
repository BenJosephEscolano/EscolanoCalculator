using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/** 
  Calculator App [Escolano, Ben Joseph]:
  I followed the YouTube tutorial that was given, but I made some minor improvements
  because the original calculator felt too clunky to use. Here are the changes:
  
  - Chained operations: The calculator app from the tutorial would cause an error
    if you tried to chain operations together. You had to press the Enter button
    before continuing with another operation, which I found frustrating.
 
  - Repeat last operation: In the tutorial’s calculator, pressing Enter would not
    repeat the last operation. Personally, I often use sequences like 1*2*2*2 to
    calculate powers (e.g., 2^3). The old calculator couldn’t do this, and that
    bothered me.
  
  - Minor UI improvement: In the tutorial, the textbox responsible for displaying
    results had a blinking cursor. This was distracting, so I looked into the 
    properties and disabled it.
 */

namespace EscolanoCalculator
{
    public partial class Form1 : Form
    {
        string currentInput = string.Empty;
        double result = 0;
        string operation = string.Empty;
        bool operationPending = false;
        double? lastSecondNumber = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (operationPending)
            {
                evaluate();
            }
            if (!string.IsNullOrEmpty(currentInput))
            {
                result = double.Parse(currentInput);
            }
            Button button = (Button)sender;
            operation = button.Text;
            currentInput = "";
            operationPending = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                evaluate();
            }
            if (!string.IsNullOrEmpty(currentInput))
            {
                result = double.Parse(currentInput);
            }
            Button button = (Button)sender;
            operation = button.Text;
            currentInput = "";
            operationPending = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                evaluate();
            }
            if (!string.IsNullOrEmpty(currentInput))
            {
                result = double.Parse(currentInput);
            }
            Button button = (Button)sender;
            operation = button.Text;
            currentInput = "";
            operationPending = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (lastSecondNumber != null)
            {
                operationPending = true;
            }
     
            evaluate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn7_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            tbResult.Text = currentInput;
        }

        private void btnClr_Click(object sender, EventArgs e)
        {
            currentInput = string.Empty;
            result = 0;
            operation = string.Empty;
            operationPending = false;
            tbResult.Text = string.Empty;
            lastSecondNumber = null;
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                evaluate();
            }
            if (!string.IsNullOrEmpty(currentInput))
            {
                result = double.Parse(currentInput);
            }
            Button button = (Button)sender;
            operation = button.Text;
            currentInput = "";
            operationPending = true;
        }

        private void evaluate()
        {
            if (operationPending)
            {
                double secondNumber;
                if (!string.IsNullOrEmpty(currentInput))
                {
                    secondNumber = double.Parse(currentInput);
                    lastSecondNumber = secondNumber;  
                }
                else
                {
           
                    secondNumber = lastSecondNumber.Value;
                }
                switch (operation)
                {
                    case "+":
                        result += secondNumber;
                        break;
                    case "-":
                        result -= secondNumber;
                        break;
                    case "*":
                        result *= secondNumber;
                        break;
                    case "/":
                        if (secondNumber != 0)
                        {
                            result /= secondNumber;
                        }
                        else
                        {
                            tbResult.Text = "Error";
                            return;
                        }
                        break;
                }
                tbResult.Text = result.ToString();
                currentInput = string.Empty;
                operationPending = false;
            }
        }
    }
}
