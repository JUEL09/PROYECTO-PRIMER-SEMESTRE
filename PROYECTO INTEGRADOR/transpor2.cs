using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class transpor2 : Form
    {
        public transpor2()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Transpor t1 = new Transpor();
            this.Hide();
            t1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
