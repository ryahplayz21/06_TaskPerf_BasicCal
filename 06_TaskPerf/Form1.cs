using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary1;

namespace _06_TaskPerf
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cb1.Items.Add("+");
            cb1.Items.Add("-");
            cb1.Items.Add("*");
            cb1.Items.Add("/");
            cb1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                float num1 = float.Parse(textNum1.Text);
                float num2 = float.Parse(textNum2.Text);
                string op = cb1.Text;
                float result = 0;

                switch (op)
                {
                    case "+":
                        result = BasicCalculator.Addition(num1, num2);
                        break;
                    case "-":
                        result = BasicCalculator.Subtraction(num1, num2);
                        break;
                    case "*":
                        result = BasicCalculator.Multiplication(num1, num2);
                        break;
                    case "/":
                        result = BasicCalculator.Division(num1, num2);
                        break;
                }

                lblDisplay.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    
            

   

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
