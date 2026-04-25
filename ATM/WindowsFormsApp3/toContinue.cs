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
    public partial class toContinue : Form
    {
        public toContinue()
        {
            InitializeComponent();
        }

        private void toContinue_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.MidnightBlue;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            transactions f2 = new transactions();
            f2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thanks for using the Atm");
            Welcome f1 = new Welcome();
            f1.Show();
            this.Hide();
        }
    }
}
