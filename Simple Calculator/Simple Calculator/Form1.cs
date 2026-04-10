using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Data;
namespace Simple_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void AppendToCalculatorString(object sender, EventArgs e)
        {
            Button invokedbtn =  (Button)sender;
            if(invokedbtn!=null)
            {
                txtResult.Text += invokedbtn.Text;
            }
        }

        private void ClearEntry(object sender, EventArgs e)
        {
            txtResult.Text = string.Empty;
        }

        private void EvaluateCalculator(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtResult.Text))
                return;
            string expression = txtResult.Text;
            var result =  new DataTable();
            try
            {
                double evaluationresult = Convert.ToDouble(result.Compute(expression,null));
                if(double.IsInfinity(evaluationresult)||double.IsNaN(evaluationresult))
                {
                    MessageBox.Show("Expression was evaluated to be undefind.", "Evaluation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtResult.Text = string.Empty;
                    return;
                }
                txtResult.Text = evaluationresult.ToString();
            }
            
            catch(System.Data.SyntaxErrorException)
            {
                MessageBox.Show("Expression was not valid.", "Syntax Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtResult.Text = string.Empty;

            }
        }

        private void Btndel_Click(object sender, EventArgs e)
        {
            if (txtResult.TextLength != 0)
                txtResult.Text = txtResult.Text.Substring(0, txtResult.Text.Length - 1);
            else
                MessageBox.Show("There is not number to delete", "Syntax Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
}
