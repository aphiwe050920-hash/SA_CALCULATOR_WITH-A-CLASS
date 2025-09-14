using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SA_CALCULATOR_WITH_A_CLASS
{
    public partial class frmCalculator : Form
    {
        public frmCalculator()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //declaring variables
            int Num1, Num2, total ;
            string sign;

            //input
            Num1 = int.Parse(txtnum1.Text);
            Num2 = int.Parse(txtnum2.Text);

            //processing
            calculator calc=new calculator(Num1,Num2);
            sign = "+";
            total = calc.ADD();
            lblsign.Text = sign;
            txtAnswer.Text=total.ToString();

        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            //declaring variables
            int Num1, Num2, total;
            string sign;

            //input
            Num1 = int.Parse(txtnum1.Text);
            Num2 = int.Parse(txtnum2.Text);

            //processing
            calculator calc = new calculator(Num1, Num2);
            sign = "-";
            total = calc.SUB();
            lblsign.Text = sign;
            txtAnswer.Text = total.ToString();






        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            //declaring variables
            int Num1, Num2, total;
            string sign;

            //input
            Num1 = int.Parse(txtnum1.Text);
            Num2 = int.Parse(txtnum2.Text);

            //processing
            calculator calc = new calculator(Num1, Num2);
            sign = "*";
            total = calc.MULTI();
            lblsign.Text = sign;
            txtAnswer.Text = total.ToString();

        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            //declaring variables
            int Num1, Num2;
            string sign;
            double total;

            //input
            Num1 = int.Parse(txtnum1.Text);
            Num2 = int.Parse(txtnum2.Text);

            //processing
            calculator calc = new calculator(Num1, Num2);
            sign = "/";
            total = calc.DIV();
            lblsign.Text = sign;
            txtAnswer.Text = total.ToString();

        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            //declaring variables
            int Num1, Num2, total;
            string sign;

            //input
            Num1 = int.Parse(txtnum1.Text);
            Num2 = int.Parse(txtnum2.Text);

            //processing
            calculator calc = new calculator(Num1, Num2);
            sign = "%";
            total = calc.MOD();
            lblsign.Text = sign;
            txtAnswer.Text = total.ToString();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            empty();
        }

        public void empty()
        {
            txtnum1.Text = " ";
            txtnum2.Text = " ";
            txtAnswer.Text = " ";
            lblsign.Text = " ";
        }


        //This code was never easy and it needed a lot of logic and understanding of OOP and how to go about with classes

        //WITHOUT COMMITMENT YOU WILL NEVER START, AND WITHOUT CONSISTENCY YOU WILL NEVER FINISH!!!!(DENZEL WASHINGTON) 

    }
}
