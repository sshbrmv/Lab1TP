using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Form2 resForm;
        private void Form1_Load(object sender, EventArgs e)
        {
            //this.Text = uint
            buttonCalc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            panel1.Width = 500;

            resForm = new Form2();
            resForm.Show();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            uint a = 0;//System.UInt32.Parse(textBoxOperand1.Text.TrimEnd().TrinStart());
            decimal b = System.Decimal.Parse(textBoxOperand2.Text.TrimEnd().TrimStart());
            string oper = textBoxSign.Text.TrimEnd().TrimStart();
            string res = "";

            if (oper == "+")
            {
                a = System.UInt32.Parse(textBoxOperand1.Text.TrimEnd().TrimStart());
                var sum = a + b;
                res = sum.ToString();
                labelRes.Text = "Результат = " + res;
            }
            else if (oper == "-")
            {
                a = System.UInt32.Parse(textBoxOperand1.Text.TrimEnd().TrimStart());
                var sum = a - b;
                res = sum.ToString();
                labelRes.Text = "Результат = " + res;
            }
            else if (oper == "*")
            {
                a = System.UInt32.Parse(textBoxOperand1.Text.TrimEnd().TrimStart());
                var sum = a * b;
                res = sum.ToString();
                labelRes.Text = "Результат = " + res;
            }
            else if (oper == "/")
            {
                a = System.UInt32.Parse(textBoxOperand1.Text.TrimEnd().TrimStart());
                var sum = a / b;
                res = sum.ToString();
                labelRes.Text = "Результат = " + res;
            }

            //d0 

            if (oper == "d0")
            {
                var sum = textBoxOperand1.Text.Split(new char[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
                res = sum[0].ToString();
                labelRes.Text = "P = " + res;
            }

            if (resForm != null && !string.IsNullOrEmpty(res))
            {
                resForm.ViewResult(res);
            }
        }
    }
}
