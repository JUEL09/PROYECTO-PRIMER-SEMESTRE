using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class FORACION : Form
    {
        public FORACION()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PRODUCCION HH = new PRODUCCION();
            this.Hide();
            HH.ShowDialog();
        }
    }
}
