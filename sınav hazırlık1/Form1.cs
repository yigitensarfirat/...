using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sınav_hazırlık1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double sayı1, sayı2;

        private void button2_Click(object sender, EventArgs e)
        {
            sayı1=Convert.ToDouble(textBox1.Text);
            sayı2 = Convert.ToDouble(textBox2.Text);
            label3.Text = (sayı1 - sayı2) + "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sayı1 = Convert.ToDouble(textBox1.Text);
            sayı2= Convert.ToDouble(textBox2.Text);
            label3.Text = (sayı1 * sayı2) + "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sayı1 = Convert.ToDouble(textBox1.Text);
            sayı2 = Convert.ToDouble(textBox2.Text);
            label3.Text = (sayı1 / sayı2) + "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sayı1=Convert.ToDouble(textBox1.Text);
            sayı2=Convert.ToDouble(textBox2.Text);
            label3.Text = (sayı1 + sayı2) + "";
        }
    }
}
