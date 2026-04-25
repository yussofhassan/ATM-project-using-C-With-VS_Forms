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
    public partial class change_pass : Form
    {
        public change_pass()
        {
            InitializeComponent();
        }

        private void change_pass_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.MidnightBlue;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            transactions f2 = new transactions();
            f2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            toContinue f7 = new toContinue();
            f7.Show(); this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
