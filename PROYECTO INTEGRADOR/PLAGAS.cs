using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class PLAGAS : Form
    {
        public PLAGAS()
        {
            InitializeComponent();
        }

        private void bntbutton4_Click(object sender, EventArgs e)
        {
            Sanidad_y_Cultivo f4 = new Sanidad_y_Cultivo();
            this.Hide();
            f4.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void PLAGAS_Load(object sender, EventArgs e)
        {

        }
    }
}
