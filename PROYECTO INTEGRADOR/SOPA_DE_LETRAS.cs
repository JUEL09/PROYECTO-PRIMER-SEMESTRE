using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class SOPA_DE_LETRAS : Form
    {
        public SOPA_DE_LETRAS()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           PRODUCCION prod = new PRODUCCION();
            prod.Show();
            this.Hide();
        }
    }
}
