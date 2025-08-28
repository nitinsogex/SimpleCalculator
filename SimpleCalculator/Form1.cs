using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SimpleCalculator
{
    public partial class Calculator : Form
    {
        float fstNum = 0, secNum = 0;
        string op = "", op2 = "";
        bool isopDone = false;

        public Calculator()
        {
            InitializeComponent();
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }

        private void OperatorClick(object sender, EventArgs e)
        {
            System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;
            if (!isopDone)
            {
                if (op != "")
                {
                    secNum = (float.TryParse(resulttext.Text, out secNum)) ? secNum : 0;
                    Equal.PerformClick();
                }
                else
                {
                    fstNum = (float.TryParse(resulttext.Text, out fstNum)) ? fstNum : 0;
                    secNum = fstNum;
                }
            }
            op = button.Text;
            op2 = button.Text;
            isopDone = true;
            if (resulttext.Text != "")
            {
                textBox1.Text = fstNum + " " + op + " ";
            }
        }

        private void NumClick(object sender, EventArgs e)
        {
            if (op2 == "" && isopDone)
            {
                Clear.PerformClick();
            }

            if ((isopDone) || (resulttext.Text == string.Empty) || (resulttext.Text == "0"))
            {
                resulttext.Clear();
            }

            isopDone = false;
            System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;
            resulttext.Text += button.Text;
            secNum = (float.TryParse(resulttext.Text, out secNum)) ? secNum : 0;
            ClearEntry.Enabled = true;
        }

        private void Point_Click(object sender, EventArgs e)
        {
            isopDone = false;
            if (!resulttext.Text.Contains("."))
            {
                if (resulttext.Text == string.Empty)
                {
                    resulttext.Text = "0.";
                }
                else
                {
                    resulttext.Text += ".";
                }
            }
        }

        private void ClearEntry_Click(object sender, EventArgs e)
        {
            resulttext.Clear();
            ClearEntry.Enabled = false;
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            resulttext.Clear();
            fstNum = 0;
            secNum = 0;
            op = "";
            isopDone = false;
            textBox1.Clear();
            Div.Enabled = true;
            Add.Enabled = true;
            Sub.Enabled = true;
            Mul.Enabled = true;
            Equal.Enabled = true;
            resulttext.Font = new Font("Segoe UI", 40, FontStyle.Bold);
        }

        private void Sign_Click(object sender, EventArgs e)
        {
            if (!(resulttext.Text == string.Empty) && !(resulttext.Text == "0") && !isopDone)
            {
                if (!resulttext.Text.Contains("-"))
                {
                    resulttext.Text = "-" + resulttext.Text;
                    secNum = float.Parse(resulttext.Text);
                }
                else
                {
                    resulttext.Text = resulttext.Text.Replace("-", "");
                    secNum = float.Parse(resulttext.Text);
                }
            }
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            if ((fstNum != 0 || secNum !=0) && op != "")
            {
                if (!isopDone)
                    textBox1.Text = textBox1.Text + resulttext.Text + " = ";
                else
                    textBox1.Text = fstNum.ToString() + " " + op + " " + secNum.ToString() + " = ";
            }
            switch (op)
            {
                case "+":
                    resulttext.Text = (fstNum + secNum).ToString();
                    break;
                case "-":
                    resulttext.Text = (fstNum - secNum).ToString();
                    break;
                case "x":
                    resulttext.Text = (fstNum * secNum).ToString();
                    break;
                case "/":
                    if (float.Parse(resulttext.Text) != 0)
                    {
                        resulttext.Text = (fstNum / secNum).ToString();
                    }
                    else
                    {
                        resulttext.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                        resulttext.Text = "Can't divide by zero";
                        Div.Enabled = false;
                        Add.Enabled = false;
                        Sub.Enabled = false;
                        Mul.Enabled = false;
                        Equal.Enabled = false;
                    }
                    break;
                default:
                    break;
            }
            fstNum = (float.TryParse(resulttext.Text, out fstNum)) ? fstNum : 0;
            isopDone = true;
            ClearEntry.Enabled = false;
            op2 = "";
        }
    }
}