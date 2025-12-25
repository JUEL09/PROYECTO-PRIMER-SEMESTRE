using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class FUNCIONALIDADES : Form
    {
        public FUNCIONALIDADES()
        {
            InitializeComponent();
        }

        private void bntbutton1_Click(object sender, EventArgs e)
        {
            LOGIN F2 = new LOGIN();
            this.Hide();
            F2.ShowDialog();
        }

        private void bntbutton2_Click(object sender, EventArgs e)
        {
            Sanidad_y_Cultivo f3 = new Sanidad_y_Cultivo();
            this.Hide();
            f3.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            product pr = new product();
            this.Hide();
            pr.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PRODUCCION Produ = new PRODUCCION();
            this.Hide();
            Produ.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Transpor t2 = new Transpor();
            this.Hide();
            t2.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
