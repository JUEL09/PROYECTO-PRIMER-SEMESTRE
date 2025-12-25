using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class COSECHA_Y_PRODUCCION : Form
    {
        public COSECHA_Y_PRODUCCION()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PRODUCCION Cosecha = new PRODUCCION();
            this.Hide();
            Cosecha.Show();
        }
    }
}
