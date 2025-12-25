using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class ENFERMEDADES : Form
    {
        public ENFERMEDADES()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Sanidad_y_Cultivo f4 = new Sanidad_y_Cultivo();
            this.Hide();
            f4.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
