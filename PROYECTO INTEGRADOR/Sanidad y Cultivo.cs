using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class Sanidad_y_Cultivo : Form
    {
        public Sanidad_y_Cultivo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FUNCIONALIDADES f4 = new FUNCIONALIDADES();
            this.Hide();
            f4.ShowDialog();

        }

        private void bntbutton3_Click(object sender, EventArgs e)
        {
            PLAGAS f5 = new PLAGAS();
            this.Hide();
            f5.ShowDialog();
        }

        private void bntbutton5_Click_1(object sender, EventArgs e)
        {
            ENFERMEDADES f6 = new ENFERMEDADES();
            this.Hide();
            f6.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            this.Hide();
            f1.ShowDialog();
        }

        private void Sanidad_y_Cultivo_Load(object sender, EventArgs e)
        {

        }
    }
}
