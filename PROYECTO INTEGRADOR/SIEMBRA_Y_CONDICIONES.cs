using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class SIEMBRA_Y_CONDICIONES : Form
    {
        public SIEMBRA_Y_CONDICIONES()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PRODUCCION Siembra = new PRODUCCION();
            this.Hide();
            Siembra.Show();
        }
    }
}
