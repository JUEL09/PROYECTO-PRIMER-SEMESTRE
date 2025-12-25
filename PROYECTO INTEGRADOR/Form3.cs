using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class Fort3 : Form
    {
        public Fort3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Transpor t1 = new Transpor();
            this.Hide();
            t1.ShowDialog();
        }
    }
}
