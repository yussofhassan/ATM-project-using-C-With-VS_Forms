using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class transactions : Form
    {
        public transactions()
        {
            InitializeComponent();
        }

        private void transactions_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.MidnightBlue;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Welcome f1 = new Welcome();
            f1.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            deposite f3 = new deposite();
            f3.Show();
            this.Hide();
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {

            Withdrawal f4 = new Withdrawal();
            f4.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            change_pass f5 = new change_pass();
            f5.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            balance f6 = new balance();
            f6.Show();
            this.Hide();
        }
    }
}
