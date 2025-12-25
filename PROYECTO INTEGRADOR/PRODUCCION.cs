using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class PRODUCCION : Form
    {
        public PRODUCCION()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
          FORACION floracion = new FORACION();
            this.Hide();
            floracion.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SIEMBRA_Y_CONDICIONES Siembra = new SIEMBRA_Y_CONDICIONES();
            this.Hide();
            Siembra.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FUNCIONALIDADES Reg1 = new FUNCIONALIDADES();
            this.Hide();
            Reg1.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            COSECHA_Y_PRODUCCION Cosecha = new COSECHA_Y_PRODUCCION();
            this.Hide();
            Cosecha.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SOPA_DE_LETRAS SOPA = new SOPA_DE_LETRAS();
            this.Hide();
            SOPA.Show();
        }
    }
}
