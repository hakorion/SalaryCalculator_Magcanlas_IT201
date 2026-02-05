using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Magcanlas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblHours_Click(object sender, EventArgs e)
        {

        }

        private void txtHours_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblRate_Click(object sender, EventArgs e)
        {

        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSalary_Click(object sender, EventArgs e)
        {

        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
            txtHours.Focus();
        
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
          
            {
                double hours = Convert.ToDouble(txtHours.Text);
                double rate = Convert.ToDouble(txtRate.Text);
                double grossSalary = hours * rate;

                txtSalary.Text = grossSalary.ToString(); 
            }
          
        

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSalary.ReadOnly = true;
        }
    }
}
